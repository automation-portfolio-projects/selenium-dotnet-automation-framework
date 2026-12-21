[CmdletBinding()]
param([Parameter(Mandatory)][string] $ReportPath)

$ErrorActionPreference = 'Stop'
$invariant = [Globalization.CultureInfo]::InvariantCulture
'## Selenium test results'
''

if (-not (Test-Path -LiteralPath $ReportPath -PathType Leaf)) {
    'No TRX report was generated. Check the preceding build and test steps.'
    return
}

try {
    [xml] $report = Get-Content -LiteralPath $ReportPath -Raw
    $results = @($report.SelectNodes("/*[local-name()='TestRun']/*[local-name()='Results']/*[local-name()='UnitTestResult']"))
} catch {
    'Could not read the TRX report. Check the test logs and artifacts.'
    return
}

if ($results.Count -eq 0) {
    'The TRX report contains no individual test results.'
    return
}

$passed = @($results | Where-Object outcome -eq 'Passed').Count
$failed = @($results | Where-Object outcome -eq 'Failed').Count
$other = $results.Count - $passed - $failed
"**$($results.Count) total** · ✅ $passed passed · ❌ $failed failed · ⏭️ $other skipped or other"
''
'| Test | Result | Duration |'
'| --- | --- | ---: |'
foreach ($result in ($results | Sort-Object testName)) {
    $name = [Net.WebUtility]::HtmlEncode(($result.testName -replace '[\r\n]+', ' ')).Replace('|', '&#124;')
    $status = switch ($result.outcome) {
        'Passed' { '✅ Passed' }
        'Failed' { '❌ Failed' }
        'NotExecuted' { '⏭️ Skipped' }
        default { '⚠️ ' + [Net.WebUtility]::HtmlEncode($result.outcome) }
    }
    $duration = '—'
    $elapsed = [TimeSpan]::Zero
    if ([TimeSpan]::TryParse($result.duration, $invariant, [ref] $elapsed)) {
        $duration = $elapsed.TotalSeconds.ToString('F2', $invariant) + ' s'
    }
    "| <code>$name</code> | $status | $duration |"
}
