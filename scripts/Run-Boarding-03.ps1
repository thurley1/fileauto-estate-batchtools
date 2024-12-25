<#
  Nightly Boarding sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\boarding\cycle03"

& "D:\Apps\BoardingImport\BoardingImport.exe" /daily
& "D:\Apps\ServicingImport\ServicingImport.exe" /daily
& "D:\Apps\BoardingPublish\BoardingPublish.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\boarding\cycle03" /MOV /NJH /NJS
# rev 14
