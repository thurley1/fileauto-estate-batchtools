<#
  Nightly Watchlist sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\watchlist\cycle00"

& "D:\Apps\WatchlistLoad\WatchlistLoad.exe" /daily
& "D:\Apps\PropertyImport\PropertyImport.exe" /daily
& "D:\Apps\BoardingPublish\BoardingPublish.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\watchlist\cycle00" /MOV /NJH /NJS
