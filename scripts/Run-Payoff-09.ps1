<#
  Nightly Payoff sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\payoff\cycle09"

& "D:\Apps\PayoffLoad\PayoffLoad.exe" /daily
& "D:\Apps\CollateralImport\CollateralImport.exe" /daily
& "D:\Apps\WatchlistImport\WatchlistImport.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\payoff\cycle09" /MOV /NJH /NJS
