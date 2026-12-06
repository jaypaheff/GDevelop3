$file = "Assets\Scenes\TheWarCourier.unity"
if (-not (Test-Path $file)) {
    Write-Host "Could not find $file. Make sure you run this from your Unity project root folder." -ForegroundColor Red
    exit 1
}

Copy-Item $file "$file.bak" -Force

# 1. Read all lines and strip empty/whitespace-only lines (which break Unity YAML parser inside property blocks)
$lines = Get-Content $file | Where-Object { $_ -match '\S' }
$content = $lines -join "`n"

# 2. Fix any orphaned stripped Transform block between Cube and PrefabInstance 1443499924
$content = $content -replace '(?s)(  m_Father: \{fileID: 1135938471\}\s*m_LocalEulerAnglesHint: \{x: 0, y: -180, z: 0\})\s*--- !u!4 &1443236759 stripped.*?--- !u!1001 &1443499924', "`$1`n--- !u!1001 &1443499924"

# 3. Fix broken Mesh / PrefabInstance 2123094103 header if present
$content = $content -replace '(?s)--- !u!43 &2137297527\s*Mesh:\s*m_ObjectHideFlags: 0\s*serializedVersion: 2\s*m_Modification:', "--- !u!1001 &2123094103`nPrefabInstance:`n  m_ObjectHideFlags: 0`n  serializedVersion: 2`n  m_Modification:"

# 4. Replace SceneRoots with clean root hierarchy
$cleanRoots = @"
--- !u!1660057539 &9223372036854775807
SceneRoots:
  m_ObjectHideFlags: 0
  m_Roots:
  - {fileID: 2114283753834967213}
  - {fileID: 746329221}
  - {fileID: 5226203432431967431}
  - {fileID: 319584501}
  - {fileID: 387308797}
  - {fileID: 1135938471}
  - {fileID: 1850967117}
  - {fileID: 1795803024}
  - {fileID: 1337544185}
  - {fileID: 1324121480}
  - {fileID: 1374680763}
  - {fileID: 1529072089}
  - {fileID: 1761724339}
  - {fileID: 1265555377}
  - {fileID: 646535038}
  - {fileID: 325359337}
  - {fileID: 2125963049}
"@

$content = $content -replace '(?s)--- !u!1660057539 &9223372036854775807.*', $cleanRoots

# Write back with UTF-8 (no BOM) and LF line endings
[System.IO.File]::WriteAllText((Resolve-Path $file), $content + "`n", (New-Object System.Text.UTF8Encoding $false))
Write-Host "Successfully repaired Assets\Scenes\TheWarCourier.unity!" -ForegroundColor Green
