$serviceWorkerPath = 'WinchHunter\WinchHunter\Client\wwwroot\service-worker.published.js'

$clientBuildPath = 'WinchHunter\WinchHunter\Client\Properties\ClientBuild.cs'
$serverBuildPath = 'WinchHunter\WinchHunter\Server\Properties\ServerBuild.cs'

$DevBuildPlaceholder = 'DEV000000000#'

Write-Host "Setting build number constants to: $args"

((Get-Content -path $serviceWorkerPath -Raw) -replace "$DevBuildPlaceholder",$args) | Set-Content -Path $serviceWorkerPath

((Get-Content -path $clientBuildPath -Raw) -replace "$DevBuildPlaceholder", $args) | Set-Content -Path $clientBuildPath
((Get-Content -path $serverBuildPath -Raw) -replace "$DevBuildPlaceholder", $args) | Set-Content -Path $serverBuildPath
