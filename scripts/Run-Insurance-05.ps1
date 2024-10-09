<#
  Nightly Insurance sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\insurance\cycle05"

& "D:\Apps\InsuranceLoad\InsuranceLoad.exe" /daily
& "D:\Apps\TaxBillPublish\TaxBillPublish.exe" /daily
& "D:\Apps\ValuationPublish\ValuationPublish.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\insurance\cycle05" /MOV /NJH /NJS
