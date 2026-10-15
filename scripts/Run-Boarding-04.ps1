<#
  Nightly Boarding sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\boarding\cycle04"

& "D:\Apps\BoardingPublish\BoardingPublish.exe" /daily
& "D:\Apps\WatchlistImport\WatchlistImport.exe" /daily
& "D:\Apps\WatchlistLoad\WatchlistLoad.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\boarding\cycle04" /MOV /NJH /NJS
# rev 125
