<#
  Nightly TaxBill sequence. Run from the scheduler, not by hand.
#>

$ErrorActionPreference = "Stop"
$inbound = "\\fileshare01\inbound\taxbill\cycle06"

& "D:\Apps\TaxBillImport\TaxBillImport.exe" /daily
& "D:\Apps\ValuationLoad\ValuationLoad.exe" /daily
& "D:\Apps\PropertyImport\PropertyImport.exe" /daily

robocopy $inbound "$env:ARCHIVE_ROOT\taxbill\cycle06" /MOV /NJH /NJS
