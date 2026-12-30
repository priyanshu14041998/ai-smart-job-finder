# Puts a separate copy of the site online through a free Cloudflare quick tunnel, for as long as this window is open.
# It has its own database (JobFinder_Live) and upload folder, so nothing from development becomes public.
$ErrorActionPreference = 'Stop'
$port = 5095
$local = "http://localhost:$port"
$package = Join-Path $PSScriptRoot 'package'
$live = Join-Path $PSScriptRoot 'live'
$tunnel = Join-Path $PSScriptRoot 'tools\cloudflared.exe'
$log = Join-Path $live 'tunnel.log'
if (-not (Test-Path "$package\JobFinder.API.dll")) { & "$PSScriptRoot\deploy.ps1" -BuildOnly }
if (-not (Test-Path $tunnel)) { throw "Download cloudflared-windows-amd64.exe from https://github.com/cloudflare/cloudflared/releases and save it as $tunnel" }
if (Get-NetTCPConnection -State Listen -LocalPort $port -ErrorAction SilentlyContinue) { throw "Port $port is in use. Is the site already live in another window?" }
New-Item -ItemType Directory -Force $live | Out-Null

$env:ASPNETCORE_ENVIRONMENT = 'Production'
$env:ASPNETCORE_URLS = $local
$env:ASPNETCORE_FORWARDEDHEADERS_ENABLED = 'true' # Request limits then see each visitor's address, not the tunnel's.
$env:ConnectionStrings__Default = 'Server=localhost;Database=JobFinder_Live;Trusted_Connection=True;TrustServerCertificate=True'
$env:Storage__ResumePath = Join-Path $live 'resumes'

# Keeps the PC awake while this window is open; the screen may still turn off.
$power = Add-Type -PassThru -Name Power -Namespace Live -MemberDefinition '[DllImport("kernel32.dll")] public static extern uint SetThreadExecutionState(uint flags);'
[void]$power::SetThreadExecutionState([uint32]2147483649)

$api = $proxy = $null
try {
    'Starting the site...'
    $api = Start-Process dotnet 'JobFinder.API.dll' -WorkingDirectory $package -NoNewWindow -PassThru -RedirectStandardOutput "$live\api.log" -RedirectStandardError "$live\api-errors.log"
    $ready = $false
    for ($i = 0; $i -lt 120 -and -not $ready -and -not $api.HasExited; $i++) {
        Start-Sleep 1
        try { $ready = (Invoke-WebRequest "$local/health" -UseBasicParsing -TimeoutSec 3).StatusCode -eq 200 } catch { }
    }
    if (-not $ready) { throw "The site did not start. See $live\api.log" }

    # A tunnel that is still running keeps its address, so the site can be updated without changing the link.
    $urlFile = Join-Path $live 'url.txt'
    $proxy = Get-Process cloudflared -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $tunnel } | Select-Object -First 1
    if ($proxy -and (Test-Path $urlFile)) {
        $url = (Get-Content $urlFile -Raw).Trim()
    }
    else {
        Set-Content $log ''
        $proxy = Start-Process $tunnel "tunnel --no-autoupdate --url $local --logfile `"$log`"" -NoNewWindow -PassThru -RedirectStandardError "$live\tunnel-console.log"
        $url = $null
        for ($i = 0; $i -lt 60 -and -not $url -and -not $proxy.HasExited; $i++) {
            Start-Sleep 1
            $url = [regex]::Match((Get-Content $log -Raw), 'https://[a-z0-9]+(-[a-z0-9]+)+\.trycloudflare\.com').Value
        }
        if (-not $url) { throw "The tunnel did not start. See $live\tunnel-console.log" }
        # Cloudflare can take up to about 15 minutes to publish a new address. Asked over HTTPS, because Windows would remember a "not found".
        "Waiting for $url to start working (this can take up to 15 minutes)..."
        $name = ([uri]$url).Host
        $published = $false
        for ($i = 0; $i -lt 90 -and -not $published -and -not $proxy.HasExited; $i++) {
            Start-Sleep 10
            try { $published = (Invoke-RestMethod "https://dns.google/resolve?name=$name&type=A" -TimeoutSec 8).Status -eq 0 } catch { }
        }
        if (-not $published) { throw 'Cloudflare did not publish the address. Start this script again.' }
        Set-Content $urlFile $url
    }
    $host.UI.RawUI.WindowTitle = 'JobFinder is LIVE - closing this window takes it offline'
    ''
    "  Your site is live:  $url"
    '  Keep this window open. Closing it, or restarting the PC, takes the site offline.'
    '  The link changes every time you start this script.'
    while (-not $api.HasExited -and -not $proxy.HasExited) { Start-Sleep 5 }
    'The site stopped unexpectedly. Start this script again.'
}
finally {
    foreach ($p in $proxy, $api) { if ($p -and -not $p.HasExited) { Stop-Process -Id $p.Id -Force } }
}
