# MOD-0010-FU01 — canlı yayın aracı. Windows PowerShell 5.1.
Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
$script:ToolRoot = $PSScriptRoot

Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem, System.Security
if (-not ('Diten.Release.PathTools' -as [type])) {
    Add-Type -Path (Join-Path $PSScriptRoot 'lib\Native.cs'), (Join-Path $PSScriptRoot 'lib\Mongo.cs'), (Join-Path $PSScriptRoot 'lib\Seal.cs')
}

foreach ($part in @('Common', 'Catalog', 'Settings', 'Journal', 'Sites', 'Package', 'Notes', 'Secrets', 'Fetch', 'Services', 'Backup', 'Notify', 'Cleanup', 'Plan', 'Release', 'Recovery', 'Requests')) {
    . (Join-Path $PSScriptRoot "lib\$part.ps1")
}

Export-ModuleMember -Function *
