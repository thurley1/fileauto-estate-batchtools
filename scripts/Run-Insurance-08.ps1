<#
  Nightly Insurance sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\insurance\cycle08"

& "D:\Apps\InsurancePublish\InsurancePublish.exe" /daily
& "D:\Apps\DisbursementPublish\DisbursementPublish.exe" /daily
& "D:\Apps\TaxBillPublish\TaxBillPublish.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\insurance\cycle08" /MOV /NJH /NJS
