# PnP PowerShell Module Installation Script
# Updated for .NET 10 / PowerShell 7.4+

# Ensure TLS 1.2+ (default in PS 7.4, but set explicitly for compatibility)
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 -bor [Net.SecurityProtocolType]::Tls13

$policy = Get-ExecutionPolicy
If($policy -ne "RemoteSigned")
{
Set-ExecutionPolicy RemoteSigned -Force
}

$NuGet = Get-PackageProvider -Name NuGet -ErrorAction SilentlyContinue
IF($null -eq $NuGet)
{
Install-PackageProvider -Name NuGet -MinimumVersion 2.8.5.201 -Force
}

# Remove legacy SharePointPnPPowerShellOnline module (archived/deprecated)
$SharePointPnPPowerShellOnline = Get-InstalledModule -Name SharePointPnPPowerShellOnline -ErrorAction SilentlyContinue
IF($null -ne $SharePointPnPPowerShellOnline)
{
Uninstall-Module -Name SharePointPnPPowerShellOnline -AllVersions -Force
}

# Remove old PnP.PowerShell version before installing new
$PnPPowerShell = Get-InstalledModule -Name PnP.PowerShell -ErrorAction SilentlyContinue
IF($null -ne $PnPPowerShell)
{
Uninstall-Module -Name PnP.PowerShell -AllVersions -Force
}

# Install PnP.PowerShell 3.1.0 (.NET 8 based, requires PowerShell 7.4+)
Install-Module -Name PnP.PowerShell -RequiredVersion 3.1.0 -Force
