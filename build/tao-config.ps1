# Sinh ConfigSystem.xml cho thu muc chay HIS tu hkpro.endpoints.json (dia chi API do HKPRO cap).
# Cach dung (trong frontend\hisnguonmo): powershell -ExecutionPolicy Bypass -File build\tao-config.ps1
#   -Json  file dia chi (mac dinh build\hkpro.endpoints.json)
#   -Run   thu muc chay (mac dinh <Code>\test\histest\x64, voi <Code> la thu muc chua frontend\hisnguonmo)
param(
  [string]$Json = (Join-Path $PSScriptRoot 'hkpro.endpoints.json'),
  [string]$Run = (Join-Path (Split-Path (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent) -Parent) 'test\histest\x64')
)

$ErrorActionPreference = 'Stop'
$cfg = Get-Content -Raw -Encoding UTF8 $Json | ConvertFrom-Json
if (-not (Test-Path $Run)) { throw "Khong thay thu muc chay $Run" }
$out = Join-Path $Run 'ConfigSystem.xml'
$now = Get-Date -Format 'yyyyMMddHHmmss'

$titles = @{
  MOS='Dia chi API nghiep vu HIS (MOS)'; ACS='Dia chi API xac thuc/phan quyen (ACS)'; SDA='Dia chi API cau hinh he thong (SDA)'
  SAR='Dia chi API mau in/bao cao (SAR)'; FSS='Dia chi API luu tru file (FSS)'; EMR='Dia chi API benh an dien tu (EMR)'
  LIS='Dia chi API xet nghiem (LIS)'; MRS='Dia chi API bao cao (MRS)'; MCH='Dia chi API MCH'; TYT='Dia chi API tram y te (TYT)'
  SCN='Dia chi API SCN'; PACS='Dia chi API PACS'; FSS_FOR_PACS='Dia chi FSS cho PACS'; HID='Dia chi API dinh danh (HID)'
  HTC='Dia chi API HTC'; RDCACHE='Dia chi API cache (RDCACHE)'; QCS='Dia chi API QCS'; HSSK='Dia chi API ho so suc khoe (HSSK)'
  VVA='Dia chi API VVA'; CRM='Dia chi API CRM'; FSS_FOR_CRM='Dia chi FSS cho CRM'; HPS='Dia chi API HPS'; FOLDER_FONT='Thu muc font'
}

$xml = New-Object System.Text.StringBuilder
[void]$xml.AppendLine('<?xml version="1.0" encoding="utf-8"?>')
[void]$xml.AppendLine('<Keys>')
foreach ($p in $cfg.PSObject.Properties) {
  if ($p.Name -like '_*') { continue }
  $code = 'KEY__' + $p.Name
  $short = $p.Name -replace '_BASE_URI$','' -replace '_BASE$',''
  $title = if ($titles.ContainsKey($short)) { $titles[$short] } else { $p.Name }
  $val = [System.Security.SecurityElement]::Escape([string]$p.Value)
  $type = 'string'
  [void]$xml.AppendLine("  <Key KeyCode=`"$code`" CreateTime=`"$now`" ModifyTime=`"$now`" Creator=`"linksoft`" Modifier=`"`">")
  [void]$xml.AppendLine("    <Title En=`"`" Vi=`"$title`"></Title>")
  [void]$xml.AppendLine("    <Value>$val</Value>")
  [void]$xml.AppendLine("    <DefaultValue></DefaultValue>")
  [void]$xml.AppendLine("    <ValueType Description=`"Xau`">$type</ValueType>")
  [void]$xml.AppendLine("    <ValueAllow><Min></Min><Max></Max><In></In></ValueAllow>")
  [void]$xml.AppendLine("    <Tutorial En=`"`" Vi=`"$title`"></Tutorial>")
  [void]$xml.AppendLine("  </Key>")
}
[void]$xml.AppendLine('</Keys>')
[System.IO.File]::WriteAllText($out, $xml.ToString(), (New-Object System.Text.UTF8Encoding($true)))

$empty = $cfg.PSObject.Properties | Where-Object { $_.Name -notlike '_*' -and -not $_.Value } | ForEach-Object Name
Write-Host "Da ghi $out"

# appSettings in HIS.exe.config and ConnectToEMR.exe.config: replace the value of existing keys only
function Set-AppSettings($file, $map) {
  if (-not (Test-Path $file)) { Write-Host "Bo qua (khong co file): $file" -ForegroundColor Yellow; return }
  $text = [System.IO.File]::ReadAllText($file)
  foreach ($k in $map.Keys) {
    if (-not $map[$k]) { continue }
    $pattern = '(<add\s+key="' + [regex]::Escape($k) + '"\s+value=")[^"]*(")'
    $val = [System.Security.SecurityElement]::Escape([string]$map[$k])
    $text = [regex]::Replace($text, $pattern, { param($m) $m.Groups[1].Value + $val + $m.Groups[2].Value })
  }
  [System.IO.File]::WriteAllText($file, $text, (New-Object System.Text.UTF8Encoding($true)))
  Write-Host "Da ghi $file"
}
Set-AppSettings (Join-Path $Run 'HIS.exe.config') @{
  'Inventec.Token.ClientSystem.Acs.Base.Uri' = $cfg.ACS_BASE_URI
  'fss.uri.base' = $cfg.FSS_BASE_URI
}
Set-AppSettings (Join-Path $Run 'Integrate\EMR\ConnectToEMR.exe.config') @{
  'EMR.DiaChiServer' = $cfg._EMR_DB_HOST
  'EMR.PortKetNoi' = $cfg._EMR_DB_PORT
  'EMR.ServiceName' = $cfg._EMR_DB_SERVICE
  'EMR.ERMDatabase.WebServiceEMR' = $cfg._EMR_WS_URI
}
if ($empty) { Write-Host ("Chua co dia chi: " + ($empty -join ', ')) -ForegroundColor Yellow }
