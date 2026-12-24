param([string]$Archive = "$PSScriptRoot/seed-data/eng-web_vpl.zip")
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$books = @{
  PSA='Psalms'; PRO='Proverbs'; ISA='Isaiah'; JOS='Joshua'; DEU='Deuteronomy'
  JER='Jeremiah'; LAM='Lamentations'; MIC='Micah'; HAB='Habakkuk'; ZEP='Zephaniah'
  JOE='Joel'; ECC='Ecclesiastes'; MAT='Matthew'; JOH='John'; ROM='Romans'
  PHI='Philippians'; '1CO'='1 Corinthians'; JAM='James'
}
$references = @'
PSA 23:1 23:4 27:1 27:14 34:4 34:8 34:18 37:4 37:5 46:1 46:10 51:10 55:22 56:3 62:1 73:26 91:1 118:24 119:105 121:1
PRO 1:7 3:5 3:6 3:13 4:23 10:12 12:18 14:23 15:1 16:3 16:9 17:17 18:10 27:17 31:25
ISA 26:3 40:31 41:10 43:2 55:8 55:9 58:11 61:1 65:24 66:2
JOS 1:9
DEU 31:6
JER 29:11
LAM 3:22 3:23
MIC 6:8
HAB 3:19
ZEP 3:17
JOE 2:13
ECC 3:1
MAT 5:9 5:16 6:6 6:21 6:33 7:7 11:28 11:29 19:26 22:37
JOH 1:5 3:16 8:12 10:10 13:34 14:6 14:27 15:5 15:12 16:33
ROM 5:3 5:4 5:5 8:1 8:28 8:38 8:39 12:2 12:12 15:13
PHI 1:6 2:3 3:13 3:14 4:6 4:7
1CO 13:4 13:7 13:13 15:58 16:14
JAM 1:5 1:12 1:19 2:17
'@
$wanted = [System.Collections.Generic.List[string]]::new()
foreach ($line in ($references -split "\r?\n")) {
  $parts = $line.Trim() -split '\s+'
  foreach ($verse in $parts[1..($parts.Length-1)]) { $wanted.Add("$($parts[0]) $verse") }
}
$lookup = @{}
$zip = [System.IO.Compression.ZipFile]::OpenRead($Archive)
try {
  $entry = $zip.GetEntry('eng-web_vpl.txt')
  if (!$entry) { throw 'Verse file missing from archive.' }
  $reader = [System.IO.StreamReader]::new($entry.Open(), [System.Text.Encoding]::UTF8)
  try {
    while ($null -ne ($line = $reader.ReadLine())) {
      if ($line -match '^([A-Z0-9]{3}) (\d+:\d+) (.+)$') {
        $lookup["$($Matches[1]) $($Matches[2])"] = $Matches[3].Trim()
      }
    }
  } finally { $reader.Dispose() }
} finally { $zip.Dispose() }
$result = foreach ($key in $wanted) {
  if (!$lookup.ContainsKey($key)) { throw "Missing verse $key" }
  $parts = $key.Split(' ')
  [ordered]@{ reference = "$($books[$parts[0]]) $($parts[1])"; text = $lookup[$key]; translation = 'World English Bible Classic' }
}
if (@($result).Count -ne 100 -or @($wanted | Select-Object -Unique).Count -ne 100) { throw 'Expected 100 unique verses.' }
$result | ConvertTo-Json -Depth 4 | Set-Content -Encoding utf8 "$PSScriptRoot/seed-data/verses.json"
Write-Output 'Prepared 100 verses.'



