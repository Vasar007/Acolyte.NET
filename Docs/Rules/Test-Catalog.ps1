#Requires -Version 7.4
$ErrorActionPreference = 'Stop'
$root = "$PSScriptRoot/../.."
$catalog = Get-Content "$PSScriptRoot/README.md" -Raw
$releases = Get-Content "$root/Sources/Analyzers/Acolyte.CSharp.Analyzers/AnalyzerReleases.*.md"
$rules = @($releases | Where-Object { $_ -match '^ACO\d{4} ' })
$targets = Get-Content "$root/Sources/Analyzers/Acolyte.FSharp.Analyzers/build/Acolyte.FSharp.Analyzers.targets" -Raw
$shared = @([regex]::Matches($targets, 'AcolyteSeverity(ACO\d{4})') | ForEach-Object { $_.Groups[1].Value })
if (!$rules.Count -or !$shared.Count) { throw 'Both packages must declare rules.' }

function Test-GuideLinks([string] $File, [string] $Text) {
    $directory = Split-Path -Parent $File
    foreach ($match in [regex]::Matches($Text, '\]\(([^)#]+)')) {
        $path = $match.Groups[1].Value
        if ($path -notmatch '^https?://' -and !(Test-Path -LiteralPath "$directory/$path" -PathType Leaf)) {
            throw "$File links to a missing file $path."
        }
    }
}

function Test-Article([string] $Id, [string] $Folder, [string] $Columns, [string] $Setting) {
    $path = "$Folder/$Id.md"
    if (!$catalog.Contains("| [$Id]($path) | $Columns |")) { throw "Missing or incorrect catalog row for $path." }
    $article = Get-Content "$PSScriptRoot/$path" -Raw
    if (!$article.StartsWith("# $Id ")) { throw "Unexpected title in $path." }
    foreach ($section in 'Problem', 'Example', 'Correction', 'Configuration', 'Additional resources') {
        if (!$article.Contains("## $section")) { throw "$path needs a $section section." }
    }
    if (!$article.Contains($Setting)) { throw "Missing $Setting in $path." }
    $anchor = if ($Folder -eq 'CSharp') { 'c-rules' } else { 'f-rules' }
    if (!$article.Contains("(../README.md#$anchor)")) { throw "$path must link to the $Folder catalog section." }
    if ($Id -in $shared) {
        $other = if ($Folder -eq 'CSharp') { 'FSharp' } else { 'CSharp' }
        if (!$article.Contains("(../$other/$Id.md)")) { throw "$path needs a link to the $other guide." }
    }
    Test-GuideLinks "$PSScriptRoot/$path" $article
}

Test-GuideLinks "$PSScriptRoot/README.md" $catalog
foreach ($language in 'C', 'F') {
    $anchor = $language.ToLowerInvariant() + '-rules'
    if (!$catalog.Contains("## $language# rules") -or !$catalog.Contains("(#$anchor)")) {
        throw "The catalog needs a heading and a link for $language# rules."
    }
}
$expected = foreach ($rule in $rules) {
    $id, $category, $severity, $description = $rule.Split('|').Trim()
    $enabled = if ($severity -eq 'Disabled') { 'No' } else { 'Yes' }
    $fix = if ($id -eq 'ACO1001') { 'Yes' } else { 'No' }
    Test-Article $id CSharp "C# | $category | Info | $enabled | $fix" "dotnet_diagnostic.$id.severity"
    "CSharp/$id.md"
    if ($id -in $shared) {
        Test-Article $id FSharp "F# | $category | Warning | Yes | No" "AcolyteSeverity$id"
        "FSharp/$id.md"
    }
}

$articles = @(Get-ChildItem -LiteralPath $PSScriptRoot -Filter 'ACO*.md' -File -Recurse | ForEach-Object {
    [IO.Path]::GetRelativePath($PSScriptRoot, $_.FullName).Replace('\', '/')
})
if ($expected.Count -ne $rules.Count + $shared.Count -or (Compare-Object $expected $articles -CaseSensitive)) {
    throw 'The rule articles and diagnostic IDs differ.'
}
if ([regex]::Matches($catalog, '(?m)^\| \[ACO\d{4}\]').Count -ne $expected.Count) {
    throw 'Unexpected number of catalog rows.'
}
Write-Output "Checked $($rules.Count) C# and $($shared.Count) F# articles."
