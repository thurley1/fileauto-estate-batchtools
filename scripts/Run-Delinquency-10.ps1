<#
  Nightly Delinquency sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\delinquency\cycle10"

& "D:\Apps\DelinquencyPublish\DelinquencyPublish.exe" /daily
& "D:\Apps\BoardingLoad\BoardingLoadRunner.exe" /daily
& "D:\Apps\TaxBillPublish\TaxBillPublish.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\delinquency\cycle10" /MOV /NJH /NJS
