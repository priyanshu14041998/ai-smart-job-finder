# Builds the project and uploads it to an IIS host such as MonsterASP.NET with Web Deploy.
#   deploy\deploy.ps1 -BuildOnly
#   deploy\deploy.ps1 -PublishSettings "$HOME\Downloads\site.publishSettings"
# Settings and passwords for the live site come from deploy\appsettings.Production.json, which Git ignores.
param([string]$PublishSettings, [switch]$BuildOnly, [string]$PackageName = 'package')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$package = Join-Path $PSScriptRoot $PackageName
$settings = Join-Path $PSScriptRoot 'appsettings.Production.json'
function Assert-Success($step) { if ($LASTEXITCODE -ne 0) { throw "$step failed." } }

if (-not (Test-Path $settings)) { throw "Missing $settings. See docs/deploy-free.md." }
if (-not $BuildOnly -and (Get-Content $settings -Raw) -match 'PASTE_') { throw "Put the database connection string in $settings first." }

if (Test-Path $package) { Remove-Item -LiteralPath $package -Recurse -Force }
Push-Location (Join-Path $root 'frontend')
try { npm run build; Assert-Success 'Frontend build' } finally { Pop-Location }
dotnet publish (Join-Path $root 'backend/src/JobFinder.API') -c Release -r win-x64 --self-contained false -o $package -nodeReuse:false
Assert-Success 'Backend build'
Copy-Item (Join-Path $root 'frontend/dist') (Join-Path $package 'wwwroot') -Recurse
Copy-Item $settings $package

# Free plans allow about 256 MB, so prefer small memory use over speed.
$runtimeFile = Join-Path $package 'JobFinder.API.runtimeconfig.json'
$runtime = Get-Content $runtimeFile -Raw | ConvertFrom-Json
$limits = @{
    'System.GC.Server' = $false; 'System.GC.Concurrent' = $false
    'System.GC.ConserveMemory' = 7; 'System.GC.HeapHardLimit' = 130MB
}
foreach ($name in $limits.Keys) {
    $runtime.runtimeOptions.configProperties | Add-Member -NotePropertyName $name -NotePropertyValue $limits[$name] -Force
}
[IO.File]::WriteAllText($runtimeFile, ($runtime | ConvertTo-Json -Depth 10))
if ($BuildOnly) { "Package ready: $package"; return }

$target = ([xml](Get-Content $PublishSettings -Raw)).publishData.publishProfile |
    Where-Object { $_.publishMethod -eq 'MSDeploy' } | Select-Object -First 1
if (-not $target) { throw 'The publish settings file has no Web Deploy profile.' }
$server = $target.publishUrl
if ($server -notmatch '^https?://') { $server = "https://$server" }
if ($server -notmatch 'msdeploy\.axd') { $server = "$($server.TrimEnd('/'))/msdeploy.axd?site=$($target.msdeploySite)" }

# App_Data holds the visitors' resumes: never touch it.
$msdeploy = "$env:ProgramFiles\IIS\Microsoft Web Deploy V3\msdeploy.exe"
& $msdeploy -verb:sync "-source:contentPath=$package" `
    "-dest:contentPath=$($target.msdeploySite),computerName=$server,userName=$($target.userName),password=$($target.userPWD),authType=Basic" `
    -enableRule:AppOffline '-skip:objectName=dirPath,absolutePath=App_Data' '-skip:objectName=filePath,absolutePath=App_Data' -retryAttempts:3
Assert-Success 'Upload'
"Live: $($target.destinationAppUrl)"
