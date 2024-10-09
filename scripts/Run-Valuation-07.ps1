<#
  Nightly Valuation sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\valuation\cycle07"

& "D:\Apps\ValuationPublish\ValuationPublish.exe" /daily
& "D:\Apps\InvestorLoad\InvestorLoad.exe" /daily
& "D:\Apps\PayoffImport\PayoffImport.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\valuation\cycle07" /MOV /NJH /NJS
