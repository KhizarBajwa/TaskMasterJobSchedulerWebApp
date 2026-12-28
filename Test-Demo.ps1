$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot/Presentation"
$base='http://127.0.0.1:51783'
$server=Start-Process dotnet -ArgumentList "bin/demo/Debug/net11.0/Presentation.dll --urls $base" -WindowStyle Hidden -PassThru -RedirectStandardOutput ../bin-test.log -RedirectStandardError ../bin-error.log
try {
    $session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
    function Get-SchedulePage($route) {
        (Invoke-WebRequest "$base/$route" -WebSession $session -UseBasicParsing).Content
    }
    function Submit-Schedule($route,$fields,$expected) {
        $page=Get-SchedulePage 'JobSchedules'
        if ($page -notmatch 'name="__RequestVerificationToken"[^>]*value="([^"]+)"') { throw 'Missing form token' }
        $fields.__RequestVerificationToken=$Matches[1]
        $result=Invoke-WebRequest "$base/$route" -WebSession $session -UseBasicParsing -Method Post -Body $fields
        if ($result.Content -notmatch $expected) { throw "Unexpected response to $route" }
        Write-Output "Passed $route $expected"
    }
    for ($i = 0; $i -lt 60; $i++) {
        if ($server.HasExited -or (Select-String -Path ../bin-test.log -Pattern "Now listening" -Quiet)) { break }
        Start-Sleep -Milliseconds 250
    }
    if ($server.HasExited) { throw 'Demo server did not start' }
    if ((Get-SchedulePage 'JobSchedules/Create') -notmatch 'Save schedule') { throw 'Missing form' }
    $fields=@{JobName='Payroll review';JobGroup='Office';TriggerName='Morning';TriggerType='Daily';NumberOfThreads='1'}
    Submit-Schedule 'JobSchedules/Create' $fields 'Payroll review'
    $fields.JobName='Expense review'
    $fields.JobId='2'
    Submit-Schedule 'JobSchedules/Edit/2' $fields 'Expense review'
    Submit-Schedule 'JobSchedules/Change/2' @{command='pause'} 'Paused'
    Submit-Schedule 'JobSchedules/Change/2' @{command='resume'} '2 active'
    Submit-Schedule 'JobSchedules/Change/2' @{command='run'} 'Completed'
    Submit-Schedule 'JobSchedules/Change/2' @{command='stop'} 'Stopped'
    Submit-Schedule 'JobSchedules/Delete/2' @{} '1 total'
    if ((Get-SchedulePage 'JobRunLog') -notmatch 'No runs yet') {throw 'Linked run was left behind'}
} finally {
    if (!$server.HasExited) { Stop-Process -Id .Id }
    Pop-Location
}
