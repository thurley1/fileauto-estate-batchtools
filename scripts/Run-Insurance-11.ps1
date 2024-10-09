<#
  Nightly Insurance sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\insurance\cycle11"

& "D:\Apps\InsuranceImport\InsuranceImport.exe" /daily
& "D:\Apps\PropertyImport\PropertyImport.exe" /daily
& "D:\Apps\RemittanceImport\RemittanceImport.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\insurance\cycle11" /MOV /NJH /NJS
