<#
  Nightly Watchlist sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\watchlist\cycle01"

& "D:\Apps\WatchlistLoad\WatchlistLoad.exe" /daily
& "D:\Apps\WatchlistImport\WatchlistImport.exe" /daily
& "D:\Apps\RemittanceLoad\RemittanceLoad.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\watchlist\cycle01" /MOV /NJH /NJS
