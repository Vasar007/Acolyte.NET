#Requires -Version 7.4
$ErrorActionPreference = 'Stop'
$root = "$PSScriptRoot/../.."
$catalog = Get-Content "$PSScriptRoot/README.md" -Raw
$releases = Get-Content "$root/Sources/Analyzers/Acolyte.CSharp.Analyzers/AnalyzerReleases.*.md"
$rules = @($releases | Where-Object { $_ -match '^ACO\d{4} ' })
$ids = @($rules | ForEach-Object { $_.Split(' ')[0] })
$articles = @(Get-ChildItem "$PSScriptRoot/ACO*.md" | ForEach-Object BaseName)
if (!$ids.Count -or (Compare-Object $ids $articles)) { throw 'The rule articles and diagnostic IDs differ.' }

foreach ($rule in $rules) {
    $id, $category, $severity, $description = $rule.Split('|').Trim()
    $enabled = if ($severity -eq 'Disabled') { 'No' } else { 'Yes' }
    $fix = if ($id -eq 'ACO1001') { 'Yes' } else { 'No' }
    if (!$catalog.Contains("| [$id]($id.md) | C# | $category | Info | $enabled | $fix |")) {
        throw "$id has a missing or incorrect C# row."
    }
    $article = Get-Content "$PSScriptRoot/$id.md" -Raw
    foreach ($section in 'Problem', 'Example', 'Correction', 'Configuration', 'Additional resources') {
        if (!$article.Contains("## $section")) { throw "$id needs a $section section." }
    }
    if (!$article.Contains("dotnet_diagnostic.$id.severity")) { throw "Missing $id configuration." }
    foreach ($match in [regex]::Matches($article, '\]\(([^)#]+)')) {
        $path = $match.Groups[1].Value
        if ($path -notmatch '^https?://' -and !(Test-Path -LiteralPath "$PSScriptRoot/$path")) {
            throw "$id links to a missing file $path."
        }
    }
}

$targets = Get-Content "$root/Sources/Analyzers/Acolyte.FSharp.Analyzers/build/Acolyte.FSharp.Analyzers.targets" -Raw
$shared = [regex]::Matches($targets, 'AcolyteSeverity(ACO\d{4})')
if (!$shared.Count) { throw 'No F# rules found.' }
foreach ($match in $shared) {
    $id = $match.Groups[1].Value
    $article = Get-Content "$PSScriptRoot/$id.md" -Raw
    if (!$catalog.Contains("[$id]($id.md#f-example) | F# |") -or !$article.Contains('## F# example') -or
        !$article.Contains("AcolyteSeverity$id")) {
        throw "Missing F# documentation for $id."
    }
}
Write-Output "Checked $($ids.Count) articles and $($shared.Count) F# settings."
