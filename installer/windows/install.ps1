<#
.SYNOPSIS
Installs Tutti Bot from its release package for the current user, without elevation.
.DESCRIPTION
A scheduled task starts it at sign-in. Run it again or with -Upgrade to replace the program; the data folder stays.
Use -Uninstall to remove the task and program files while keeping data, or add -RemoveData to delete data as well.

  powershell -ExecutionPolicy Bypass -File installer\install.ps1 -DryRun

It runs in the PowerShell 5.1 of Windows, so nothing newer is used.
#>
param(
    [switch]$DryRun,
    [switch]$Upgrade,
    [switch]$Uninstall,
    [switch]$RemoveData,
    [string]$InstallDir,
    [string]$DataDir,
    [string]$TuttiPath,
    # A stand-in for schtasks.exe, for tests.
    [string]$Scheduler = 'schtasks.exe'
)
$ErrorActionPreference = 'Stop'
$task = 'Tutti Bot'
$tuttiTask = 'Tutti Node'

function Stop-Install([string]$Reason) {
    [Console]::Error.WriteLine("$Reason Nothing was changed.")
    exit 1
}

function Invoke-Scheduler([string[]]$Arguments) {
    # Windows PowerShell makes a native command's error text an error of its own; the exit code says enough.
    $ErrorActionPreference = 'Continue'
    & $Scheduler @Arguments 2>&1 | Out-Null
    $LASTEXITCODE -eq 0
}

function Get-UserId {
    try { [Security.Principal.WindowsIdentity]::GetCurrent().User.Value } catch { [Environment]::UserName }
}

function Get-FullPath([string]$Path) {
    [IO.Path]::GetFullPath([IO.Path]::Combine((Get-Location).ProviderPath, $Path)).TrimEnd('\', '/')
}

function Get-TaskXml([string]$Program, [string]$Data) {
    $escape = { param($text) [Security.SecurityElement]::Escape($text) }
    $user = & $escape (Get-UserId)
    @"
<?xml version="1.0" encoding="UTF-16"?>
<Task version="1.2" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
  <RegistrationInfo>
    <Description>Starts Tutti Bot when you sign in.</Description>
  </RegistrationInfo>
  <Triggers>
    <LogonTrigger>
      <Enabled>true</Enabled>
      <UserId>$user</UserId>
    </LogonTrigger>
  </Triggers>
  <Principals>
    <Principal id="Author">
      <UserId>$user</UserId>
      <LogonType>InteractiveToken</LogonType>
      <RunLevel>LeastPrivilege</RunLevel>
    </Principal>
  </Principals>
  <Settings>
    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>
    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>
    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>
    <AllowStartOnDemand>true</AllowStartOnDemand>
    <Enabled>true</Enabled>
    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>
    <RestartOnFailure>
      <Interval>PT1M</Interval>
      <Count>999</Count>
    </RestartOnFailure>
  </Settings>
  <Actions Context="Author">
    <Exec>
      <Command>$(& $escape (Join-Path $Program 'TuttiBot.Host.exe'))</Command>
      <Arguments>$(& $escape "run --hidden --data `"$Data`"")</Arguments>
      <WorkingDirectory>$(& $escape $Program)</WorkingDirectory>
    </Exec>
  </Actions>
</Task>
"@
}

# 1. Everything is checked before the first change.
if (-not $InstallDir) { $InstallDir = Join-Path $env:LOCALAPPDATA 'Programs\TuttiBot' }
if (-not $DataDir) { $DataDir = Join-Path $env:LOCALAPPDATA 'TuttiBot' }
$InstallDir = Get-FullPath $InstallDir
$DataDir = Get-FullPath $DataDir

if ($RemoveData -and -not $Uninstall) {
    Stop-Install '-RemoveData can only be used with -Uninstall.'
}
if ($Upgrade -and $Uninstall) {
    Stop-Install 'Cannot use -Upgrade and -Uninstall together.'
}

$separator = [IO.Path]::DirectorySeparatorChar
if ("$DataDir$separator".StartsWith("$InstallDir$separator", [StringComparison]::OrdinalIgnoreCase)) {
    Stop-Install 'The data folder cannot be inside the program folder, which an update replaces.'
}
if ((Test-Path -LiteralPath $InstallDir) -and -not (Test-Path -LiteralPath (Join-Path $InstallDir 'install.json'))) {
    Stop-Install "$InstallDir holds something else than Tutti Bot."
}

if ($Uninstall) {
    if ($DryRun) {
        Write-Output 'Dry run. Tutti Bot would be uninstalled for this user, without elevation:'
        Write-Output "  task     $task (stopped and deleted)"
        if (Test-Path -LiteralPath $InstallDir) { Write-Output "  folder   $InstallDir (removed)" }
        if ($RemoveData -and (Test-Path -LiteralPath $DataDir)) {
            Write-Output "  folder   $DataDir (removed)"
        } else {
            Write-Output "  folder   $DataDir (kept)"
        }
        Write-Output 'Nothing was changed.'
        exit 0
    }

    Invoke-Scheduler @('/End', '/TN', $task) | Out-Null
    Invoke-Scheduler @('/Delete', '/TN', $task, '/F') | Out-Null
    if (Test-Path -LiteralPath $InstallDir) {
        for ($try = 1; ; $try++) {
            try { Remove-Item -LiteralPath $InstallDir -Recurse -Force; break }
            catch { if ($try -ge 20) { throw }; Start-Sleep -Milliseconds 500 }
        }
    }
    if ($RemoveData -and (Test-Path -LiteralPath $DataDir)) {
        Remove-Item -LiteralPath $DataDir -Recurse -Force
        Write-Output 'Tutti Bot and its data have been removed.'
    } else {
        Write-Output "Tutti Bot has been removed. Your data remains in $DataDir."
    }
    exit 0
}

if ($Upgrade -and -not (Test-Path -LiteralPath (Join-Path $InstallDir 'install.json'))) {
    Stop-Install "Tutti Bot is not installed in $InstallDir."
}

$node = Get-Command node -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $node) { Stop-Install 'Node.js 22 or later is missing. Install it from https://nodejs.org.' }
$version = & $node.Source --version
if ([int]($version -replace '^v(\d+).*$', '$1') -lt 22) { Stop-Install "Node.js 22 or later is missing. This is $version." }
# The program itself, because a version manager puts a link in PATH that can change.
$nodePath = & $node.Source -p process.execPath

if ($TuttiPath) {
    if (-not (Test-Path -LiteralPath $TuttiPath)) { Stop-Install "Tutti is missing: there is no $TuttiPath." }
} elseif (-not (Invoke-Scheduler @('/Query', '/TN', $tuttiTask))) {
    Stop-Install "Tutti is missing: there is no task '$tuttiTask'. Install Tutti first, or name it with -TuttiPath."
}

$package = Split-Path -Parent $PSScriptRoot
if ($package -eq $InstallDir) { Stop-Install 'Run the installer of the unpacked release package, not the installed one.' }
$manifestPath = Join-Path $package 'manifest.json'
if (-not (Test-Path -LiteralPath $manifestPath)) { Stop-Install 'The release package has no manifest.json.' }
$manifest = Get-Content -LiteralPath $manifestPath -Raw -Encoding UTF8 | ConvertFrom-Json
if ($manifest.platform -notlike 'win-*') { Stop-Install "This package is for $($manifest.platform), not for Windows." }
$known = @{ 'manifest.json' = $true }
foreach ($file in $manifest.files) {
    $path = Join-Path $package $file.path
    $known[$file.path] = $true
    if (-not (Test-Path -LiteralPath $path)) { Stop-Install "$($file.path) is missing from the release package." }
    if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $file.sha256) { Stop-Install "$($file.path) is damaged. Get the release package again." }
}
foreach ($found in Get-ChildItem -LiteralPath $package -Recurse -File -Force) {
    $path = $found.FullName.Substring($package.Length + 1).Replace('\', '/')
    if (-not $known[$path]) { Stop-Install "$path is not part of the release package." }
}

if ($DryRun) {
    if ($Upgrade) {
        Write-Output 'Dry run. Tutti Bot would be upgraded for this user, without elevation (data and settings are kept):'
    } else {
        Write-Output 'Dry run. Tutti Bot would be installed for this user, without elevation:'
    }
    foreach ($file in $manifest.files) { Write-Output "  file     $(Join-Path $InstallDir $file.path)" }
    Write-Output "  file     $(Join-Path $InstallDir 'manifest.json')"
    Write-Output "  file     $(Join-Path $InstallDir 'install.json')"
    Write-Output "  folder   $DataDir"
    Write-Output "  setting  Node.js $nodePath"
    Write-Output "  task     $task, which starts $(Join-Path $InstallDir 'TuttiBot.Host.exe') when you sign in"
    Write-Output 'Nothing was changed.'
    exit 0
}

# 2. The new program is complete beside the old one before that one stops.
$work = "$InstallDir.$([Guid]::NewGuid().ToString('N').Substring(0, 8))"
$new = Join-Path $work 'new'
$old = Join-Path $work 'old'
$definition = Join-Path $work 'task.xml'
New-Item -ItemType Directory -Path $new, $DataDir -Force | Out-Null
try {
    Get-ChildItem -LiteralPath $package -Force | Copy-Item -Destination $new -Recurse -Force
    # Without a byte order mark, which Windows PowerShell's own cmdlets would add.
    [IO.File]::WriteAllText((Join-Path $new 'install.json'), (ConvertTo-Json @{ node = "$nodePath" }))
    [IO.File]::WriteAllText($definition, (Get-TaskXml $InstallDir $DataDir), [Text.Encoding]::Unicode)

    # 3. Stop the old one, change places and start the new one.
    Invoke-Scheduler @('/End', '/TN', $task) | Out-Null
    if (Test-Path -LiteralPath $InstallDir) {
        # Windows keeps the files of a program locked until it has ended.
        for ($try = 1; ; $try++) {
            try { Move-Item -LiteralPath $InstallDir -Destination $old; break }
            catch { if ($try -ge 20) { throw }; Start-Sleep -Milliseconds 500 }
        }
    }
    Move-Item -LiteralPath $new -Destination $InstallDir
    if (-not (Invoke-Scheduler @('/Create', '/TN', $task, '/XML', $definition, '/F'))) {
        throw "Tutti Bot is copied to $InstallDir, but its task could not be created. Run the installer again."
    }
} finally {
    if (-not (Test-Path -LiteralPath $InstallDir) -and (Test-Path -LiteralPath $old)) { Move-Item -LiteralPath $old -Destination $InstallDir }
    Remove-Item -LiteralPath $work -Recurse -Force
}

if (-not (Invoke-Scheduler @('/Run', '/TN', $task))) {
    [Console]::Error.WriteLine('Tutti Bot is installed but could not be started. It starts when you next sign in.')
    exit 1
}
Write-Output 'Tutti Bot is installed and runs. It starts each time you sign in to Windows.'
Write-Output "Open it with: & '$(Join-Path $InstallDir 'TuttiBot.Host.exe')' open"
