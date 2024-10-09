<#
  Nightly Payoff sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\payoff\cycle02"

& "D:\Apps\PayoffImport\PayoffImport.exe" /daily
& "D:\Apps\PortfolioPublish\PortfolioPublish.exe" /daily
& "D:\Apps\EscrowPublish\EscrowPublish.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\payoff\cycle02" /MOV /NJH /NJS
