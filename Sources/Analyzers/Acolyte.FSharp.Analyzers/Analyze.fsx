#r "FSharp.Compiler.Service.dll"
#r "Acolyte.Common.Analyzers.dll"

open System
open System.IO
open FSharp.Compiler.CodeAnalysis
open FSharp.Compiler.Symbols
open FSharp.Compiler.Symbols.FSharpExprPatterns
open FSharp.Compiler.Syntax
open FSharp.Compiler.SyntaxTrivia
open FSharp.Compiler.Text
open Acolyte.Common.Analyzers

module private Messages =
    let testAssemblyAccess (name: string) = $"Review internal access for test assembly '{name}'"
    let useUri (name: string) = $"Consider using Uri for '{name}'"
    let testVariable = "Give this test variable a descriptive name"
    let longComment = "Review this comment block and keep useful explanations"

let input = fsi.CommandLineArgs[1]

let settings =
    File.ReadAllLines(input + ".options")
    |> Array.map (fun line ->
        let pair = line.Split('=', 2)
        if pair.Length <> 2 then
            failwith "Invalid F# analyzer settings. Separate AcolyteTestAssemblies names with commas."
        pair[0], pair[1])
    |> Map.ofArray

let lists id name =
    settings[name].Split(',') |> Array.exists (fun item -> String.Equals(item, id, StringComparison.OrdinalIgnoreCase))

let severity id =
    match settings[id].Trim().ToLowerInvariant() with
    | "" when lists id "nowarn" -> "none"
    | "" when lists id "notaserror" -> "warning"
    | "" -> settings["default"]
    | ("error" | "warning" | "none") as value -> value
    | value -> failwith $"Invalid severity '{value}' for {id}. Use warning, error or none."

let report id (location: range) message =
    let level = severity id
    if level <> "none" then
        let guide = $"https://github.com/Vasar007/Acolyte.NET/blob/master/Docs/Rules/FSharp/{id}.md"
        printfn "%s(%d,%d): %s %s: %s (%s)" location.FileName location.StartLine (location.StartColumn + 1) level id message guide

let checker = FSharpChecker.Create(keepAssemblyContents = true)
let options = checker.GetProjectOptionsFromCommandLineArgs(settings["project"], File.ReadAllLines(input + ".args"))
let project = checker.ParseAndCheckProject(options) |> Async.RunSynchronously

// The compiler already ran. A second check with missing inputs must not report a clean project.
match project.Diagnostics |> Array.tryFind (fun d -> d.Severity = FSharp.Compiler.Diagnostics.FSharpDiagnosticSeverity.Error) with
| Some error -> failwith $"F# analysis failed: {error}"
| None -> ()

let checkFriends () =
    let names = match settings["assemblies"] with "" -> null | value -> value
    for attribute in project.AssemblySignature.Attributes do
        if attribute.AttributeType.TryFullName = Some "System.Runtime.CompilerServices.InternalsVisibleToAttribute" then
            match attribute.ConstructorArguments |> Seq.tryHead with
            | Some (_, (:? string as identity)) ->
                let name = (identity.Split(',')[0]).Trim()
                if RulePolicy.IsTestAssembly(name, names) then
                    report DiagnosticIds.TestAssemblyAccess attribute.Range (Messages.testAssemblyAccess name)
            | _ -> ()

let checkLink name (fieldType: FSharpType) location =
    if RulePolicy.IsLinkName name then
        let actual = fieldType.StripAbbreviations()
        if actual.HasTypeDefinition && actual.TypeDefinition.TryFullName = Some "System.String" then
            report DiagnosticIds.UseUri location (Messages.useUri name)

let checkVariable (value: FSharpMemberOrFunctionOrValue) =
    if RulePolicy.IsTestVariable value.DisplayName then
        report DiagnosticIds.TestVariable value.DeclarationLocation Messages.testVariable

// Build tools write their source files into the intermediate folder.
let isGenerated =
    // The project path can contain a link, but the process folder is physical.
    let fullPath path = Path.GetFullPath(path, Path.GetDirectoryName settings["project"])
    let intermediate = Path.GetDirectoryName(fullPath input) + string Path.DirectorySeparatorChar
    let comparison =
        if OperatingSystem.IsWindows() then StringComparison.OrdinalIgnoreCase else StringComparison.Ordinal
    fun (path: string) -> (fullPath path).StartsWith(intermediate, comparison)

let hasTimeProvider =
    project.ProjectContext.GetReferencedAssemblies()
    |> Seq.exists (fun assembly ->
        (assembly.SimpleName = "System.Runtime" || assembly.SimpleName = "Microsoft.Bcl.TimeProvider") &&
        assembly.Contents.FindEntityByPath(["System"; "TimeProvider"]).IsSome)

// Walk typed expressions so aliases resolve and nameof expressions do not look like clock reads.
let rec checkExpression inTest (expr: FSharpExpr) =
    match expr with
    | Call(_, memberInfo, _, _, _) when hasTimeProvider && memberInfo.CompiledName = "get_UtcNow" ->
        match memberInfo.DeclaringEntity |> Option.bind (fun entity -> entity.TryFullName) with
        | Some owner when RulePolicy.IsUtcClock(owner, memberInfo.CompiledName.Substring(4)) ->
            report DiagnosticIds.UseTimeProvider expr.Range DiagnosticText.UseTimeProvider
        | _ -> ()
    | Let((variable, _, _), _) when inTest -> checkVariable variable
    | _ -> ()
    for child in expr.ImmediateSubExpressions do
        checkExpression inTest child

// An ordinary F# getter takes unit. An indexer takes the index instead.
let isSimpleGetter (value: FSharpMemberOrFunctionOrValue) =
    value.IsPropertyGetterMethod && value.Accessibility.IsPublic &&
    not value.IsOverrideOrExplicitInterfaceImplementation &&
    (value.CurriedParameterGroups
     |> Seq.collect id
     |> Seq.forall (fun parameter ->
         let actual = parameter.Type.StripAbbreviations()
         actual.HasTypeDefinition && actual.TypeDefinition.TryFullName = Some "Microsoft.FSharp.Core.Unit"))

// The assembly signature leaves out everything that a signature file hides.
let rec checkExported (entity: FSharpEntity) =
    if entity.Accessibility.IsPublic then
        if entity.IsFSharpRecord then
            for field in entity.FSharpFields do
                if field.Accessibility.IsPublic then
                    checkLink field.Name field.FieldType field.DeclarationLocation
        for value in entity.MembersFunctionsAndValues do
            if isSimpleGetter value then
                checkLink value.DisplayName value.ReturnParameter.Type value.DeclarationLocation
        for nested in entity.NestedEntities do checkExported nested

let rec checkDeclaration declaration =
    match declaration with
    | FSharpImplementationFileDeclaration.Entity(_, declarations) ->
        for nested in declarations do checkDeclaration nested
    | FSharpImplementationFileDeclaration.MemberOrFunctionOrValue(value, args, body) when not value.IsCompilerGenerated ->
        let inTest =
            value.Attributes
            |> Seq.exists (fun attribute -> attribute.AttributeType.TryFullName |> Option.exists RulePolicy.IsTestAttribute)
        if inTest then
            for parameter in List.concat args do checkVariable parameter
        checkExpression inTest body
    | FSharpImplementationFileDeclaration.InitAction body -> checkExpression false body
    | _ -> ()

let parsing, _ = checker.GetParsingOptionsFromProjectOptions options

let checkComments path =
    let source = SourceText.ofString (File.ReadAllText path)
    let tree = checker.ParseFile(path, source, parsing) |> Async.RunSynchronously
    let comments, code =
        match tree.ParseTree with
        | ParsedInput.ImplFile file -> file.Trivia.CodeComments, file.Contents |> List.map (fun part -> part.Range)
        | ParsedInput.SigFile file -> file.Trivia.CodeComments, file.Contents |> List.map (fun part -> part.Range)
    let isBeforeCode line = code |> List.forall (fun part -> line < part.StartLine)
    let line number = source.GetLineString(number - 1).Trim()
    let blocks = ResizeArray<ResizeArray<range>>()
    for comment in comments do
        match comment with
        | CommentTrivia.LineComment location ->
            let text = line location.StartLine
            if text.StartsWith("//", StringComparison.Ordinal) && not (text.StartsWith("///", StringComparison.Ordinal)) then
                if blocks.Count = 0 || (Seq.last blocks[blocks.Count - 1]).StartLine + 1 <> location.StartLine then
                    blocks.Add(ResizeArray())
                blocks[blocks.Count - 1].Add location
        | _ -> ()

    for block in blocks do
        let isLicense =
            isBeforeCode block[0].StartLine &&
            block |> Seq.exists (fun location -> RulePolicy.IsLicenseLine(line location.StartLine))
        if RulePolicy.IsLongComment block.Count && not isLicense then
            let first = Seq.initInfinite id |> Seq.find (fun index -> RulePolicy.IsLongComment(index + 1))
            report DiagnosticIds.LongComment block[first] Messages.longComment

checkFriends ()
for entity in project.AssemblySignature.Entities do
    if not (isGenerated entity.DeclarationLocation.FileName) then checkExported entity
for file in project.AssemblyContents.ImplementationFiles do
    if not (isGenerated file.FileName) then
        for declaration in file.Declarations do checkDeclaration declaration
if severity DiagnosticIds.LongComment <> "none" then
    for path in parsing.SourceFiles do
        if not (isGenerated path) then checkComments path
