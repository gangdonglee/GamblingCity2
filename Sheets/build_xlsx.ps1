$ErrorActionPreference = 'Stop'
$root = 'E:\GamblingCity2'
$xlsxPath = Join-Path $root 'Sheets\Design.xlsx'
$temp = Join-Path $env:TEMP 'xlsx_build_full'
if (Test-Path $temp) { Remove-Item -Recurse -Force $temp }
New-Item -ItemType Directory -Path (Join-Path $temp '_rels') -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $temp 'xl\_rels') -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $temp 'xl\worksheets') -Force | Out-Null

$utf8 = New-Object System.Text.UTF8Encoding $false
$invariant = [System.Globalization.CultureInfo]::InvariantCulture
$stringPool = New-Object System.Collections.Generic.List[string]

function Add-String([string]$s) {
    $idx = $stringPool.IndexOf($s)
    if ($idx -lt 0) {
        $null = $stringPool.Add($s)
        $idx = $stringPool.Count - 1
    }
    return $idx
}

function Get-ColumnLetter([int]$index) {
    $result = ''
    $i = $index
    do {
        $result = [char]([int][char]'A' + ($i % 26)) + $result
        $i = [int]([Math]::Floor($i / 26)) - 1
    } while ($i -ge 0)
    return $result
}

function Get-CellXml($value, [int]$colIdx, [int]$rowIdx) {
    $col = Get-ColumnLetter $colIdx
    $ref = "$col$rowIdx"
    if ($null -eq $value -or $value -eq '') { return '' }
    $strVal = [string]$value
    $d = 0.0
    $isNum = [double]::TryParse($strVal, [System.Globalization.NumberStyles]::Any, $invariant, [ref]$d)
    if ($isNum) {
        return "<c r=""$ref""><v>$strVal</v></c>"
    }
    $idx = Add-String $strVal
    return "<c r=""$ref"" t=""s""><v>$idx</v></c>"
}

# 시트 정의 (Headers + Rows)
$sheets = @(
    @{
        Name = 'Item'
        Headers = @('ItemId','Name','IconKey','Type','Price','MaxUses','EffectDescription')
        Rows = @(
            @('10001','반짝거리는 은반지','','Equipment','200','0','딜러로 카드 확인 +10%, 들킬 확률 +10%'),
            @('10002','거울 같은 금반지','','Equipment','300','0','딜러로 카드 확인 +20%, 들킬 확률 +10%'),
            @('10003','반짝거리는 라이터','','Consumable','200','2','딜러로 카드 확인 +30%, 들킬 확률 +10%, 사용 2회'),
            @('10004','카드 주머니','','Equipment','2000','0','마술사 사용 횟수 +1'),
            @('10005','수상한 장갑','','Equipment','2000','0','관전자 카드 +1, 설계자 성공 -10%'),
            @('10006','관심 인형','','Consumable','5000','2','들킬 확률 -10%, 사용 2회'),
            @('10007','독신주의자의 반지','','Equipment','20000','5','팀 결성 불가, 들킬 확률 0%, 사용 5회')
        )
    },
    @{
        Name = 'Food'
        Headers = @('FoodId','Name','Type','Price','EffectDescription')
        Rows = @(
            @('1','핫도그','HotDog','5','들킬 확률 1.2배 감소'),
            @('2','햄버거','Hamburger','10','들킬 확률 1.3배 감소'),
            @('3','스테이크','Steak','50','친밀도 상승 1.5배'),
            @('4','칠면조 구이','TurkeyRoast','1000','친밀도 상승 2.5배')
        )
    },
    @{
        Name = 'Gambler'
        Headers = @('GamblerId','Name','PortraitKey','Personality','Level','SkillPoints')
        Rows = @(
            @('1001','김도박','','Pitiful','1','3'),
            @('1002','이배짱','','Bold','1','3'),
            @('1003','박매력','','Charming','2','6'),
            @('1004','최정직','','Trusting','2','6'),
            @('1005','강사기','','Trickster','3','9')
        )
    },
    @{
        Name = 'Mission'
        Headers = @('MissionId','Type','SenderName','ContentText','RequiredEvaluation','RewardMin','RewardMax','ProfitMinRate','ProfitMaxRate','TargetVenue')
        Rows = @(
            @('2001','Sub','와투','쉬운 호구를 잡았어 작업하려면 이쪽으로 와 줘','0','10000','15000','0.05','0.10','Gambling'),
            @('2002','Sub','와투','당신의 힘이 조금 필요한데 힘 좀 빌려줄 수 있어?','100','30000','50000','0.10','0.15','Gambling'),
            @('2003','Sub','와투','배당금이 엄청나!! 너가 필요해 이쪽으로 와 줘','200','100000','500000','0.15','0.20','FreeGambling'),
            @('2004','Sub','와투','자네의 힘이 필요해 수수료 좀 많이 줄 테니 작업 하자','300','1000000','1500000','0.15','0.20','FreeGambling')
        )
    },
    @{
        Name = 'Vehicle'
        Headers = @('VehicleId','Name','ModelKey','Price','Durability')
        Rows = @(
            @('3001','소형차','','10000','300'),
            @('3002','중형차','','100000','300'),
            @('3003','슈퍼카','','1000000','300')
        )
    },
    @{
        Name = 'House'
        Headers = @('HouseId','Name','Grade','Price','GarageMaxSlots','SafeMaxMoney','Zone')
        Rows = @(
            @('4001','콜 구역 빈부집','Poor','3000','1','3000','Call'),
            @('4002','하프 구역 중상집','Mid','50000','3','50000','Half'),
            @('4003','올인 구역 부유집','Rich','1000000','5','1000000','AllIn')
        )
    },
    @{
        Name = 'Skill'
        Headers = @('SkillId','Skill','Level','Name','Description','DetectChance','MaxUses','DurationTurn','CooldownTurn')
        Rows = @(
            @('5001','Designer','1','설계자','원 페어, 투 페어 / 1명에게 분배','0.20','0','0','0'),
            @('5002','Designer','2','미숙한 기술','트리플, 스트레이트 / 2명에게 분배','0.20','0','0','0'),
            @('5003','Designer','3','익숙한 기술','백 스트레이트, 마운틴 / 3명에게 분배','0.20','0','0','0'),
            @('5004','Designer','4','고 난이도 기술','플러쉬, 풀 하우스 / 4명에게 분배','0.20','0','0','0'),
            @('5005','Designer','5','전설적인 기술','포 카드, 스트레이트 플러쉬','0.20','0','0','0'),
            @('5006','Observer','1','관전자','카드 1장 숨김, 1턴 지속','0.10','0','1','2'),
            @('5007','Observer','2','미미한 힘','2턴 지속','0.10','0','2','2'),
            @('5008','Observer','3','부족한 힘','3턴 지속','0.10','0','3','1'),
            @('5009','Observer','4','충분한 힘','5턴 지속','0.10','0','5','1'),
            @('5010','Observer','5','달인의 힘','무한 지속','0.10','0','-1','-1'),
            @('5011','Magician','1','마술사','2판 / 1번 사용','0.30','1','2','0'),
            @('5012','Magician','2','조잡한 문양의 카드','3판 지속','0.30','0','3','0'),
            @('5013','Magician','3','익숙한 문양의 카드','4판 지속','0.30','0','4','0'),
            @('5014','Magician','4','같은 문양의 카드','5판 지속','0.30','0','5','0'),
            @('5015','Magician','5','주머니 옷','5판 지속, 4번 사용','0.30','4','5','0')
        )
    },
    @{
        Name = 'Venue'
        Headers = @('VenueId','Name','VenueType','Difficulty','Zone','MinEntryMoney')
        Rows = @(
            @('6001','콜 구역 도박장 1','Gambling','Easy','Call','1000'),
            @('6002','콜 구역 프리 도박장','FreeGambling','Free','Call','1000'),
            @('6003','하프 구역 도박장','Gambling','Normal','Half','10000'),
            @('6004','하프 구역 카지노','Casino','Normal','Half','10000'),
            @('6005','올인 구역 도박장','Gambling','Hard','AllIn','100000'),
            @('6006','올인 구역 프리 도박장','FreeGambling','Free','AllIn','100000')
        )
    }
)

# 시트별 sheet*.xml 작성
$sheetXmlList = New-Object System.Collections.Generic.List[string]
for ($si = 0; $si -lt $sheets.Count; $si++) {
    $sheet = $sheets[$si]
    $sb = New-Object System.Text.StringBuilder
    $null = $sb.Append('<?xml version="1.0" encoding="UTF-8" standalone="yes"?>')
    $null = $sb.Append('<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><sheetData>')

    # 헤더 row
    $null = $sb.Append('<row r="1">')
    for ($ci = 0; $ci -lt $sheet.Headers.Count; $ci++) {
        $null = $sb.Append((Get-CellXml $sheet.Headers[$ci] $ci 1))
    }
    $null = $sb.Append('</row>')

    # 데이터 rows
    for ($ri = 0; $ri -lt $sheet.Rows.Count; $ri++) {
        $rowNum = $ri + 2
        $null = $sb.AppendFormat('<row r="{0}">', $rowNum)
        for ($ci = 0; $ci -lt $sheet.Rows[$ri].Count; $ci++) {
            $null = $sb.Append((Get-CellXml $sheet.Rows[$ri][$ci] $ci $rowNum))
        }
        $null = $sb.Append('</row>')
    }
    $null = $sb.Append('</sheetData></worksheet>')

    $sheetIdx = $si + 1
    $sheetPath = Join-Path $temp "xl\worksheets\sheet$sheetIdx.xml"
    [System.IO.File]::WriteAllText($sheetPath, $sb.ToString(), $utf8)
    $sheetXmlList.Add($sheet.Name)
}

# sharedStrings.xml
$ssBuilder = New-Object System.Text.StringBuilder
$null = $ssBuilder.Append('<?xml version="1.0" encoding="UTF-8" standalone="yes"?>')
$null = $ssBuilder.AppendFormat('<sst xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" count="{0}" uniqueCount="{0}">', $stringPool.Count)
foreach ($s in $stringPool) {
    $esc = $s.Replace('&','&amp;').Replace('<','&lt;').Replace('>','&gt;')
    $null = $ssBuilder.AppendFormat('<si><t xml:space="preserve">{0}</t></si>', $esc)
}
$null = $ssBuilder.Append('</sst>')
[System.IO.File]::WriteAllText((Join-Path $temp 'xl\sharedStrings.xml'), $ssBuilder.ToString(), $utf8)

# workbook.xml (sheets 등록)
$wbSb = New-Object System.Text.StringBuilder
$null = $wbSb.Append('<?xml version="1.0" encoding="UTF-8" standalone="yes"?>')
$null = $wbSb.Append('<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">')
$null = $wbSb.Append('<sheets>')
for ($si = 0; $si -lt $sheets.Count; $si++) {
    $sheetIdx = $si + 1
    $null = $wbSb.AppendFormat('<sheet name="{0}" sheetId="{1}" r:id="rId{1}"/>', $sheets[$si].Name, $sheetIdx)
}
$null = $wbSb.Append('</sheets></workbook>')
[System.IO.File]::WriteAllText((Join-Path $temp 'xl\workbook.xml'), $wbSb.ToString(), $utf8)

# xl/_rels/workbook.xml.rels (각 시트 + sharedStrings)
$wbRelsSb = New-Object System.Text.StringBuilder
$null = $wbRelsSb.Append('<?xml version="1.0" encoding="UTF-8" standalone="yes"?>')
$null = $wbRelsSb.Append('<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">')
for ($si = 0; $si -lt $sheets.Count; $si++) {
    $sheetIdx = $si + 1
    $null = $wbRelsSb.AppendFormat('<Relationship Id="rId{0}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet{0}.xml"/>', $sheetIdx)
}
$ssRid = $sheets.Count + 1
$null = $wbRelsSb.AppendFormat('<Relationship Id="rId{0}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings" Target="sharedStrings.xml"/>', $ssRid)
$null = $wbRelsSb.Append('</Relationships>')
[System.IO.File]::WriteAllText((Join-Path $temp 'xl\_rels\workbook.xml.rels'), $wbRelsSb.ToString(), $utf8)

# _rels/.rels
$relsXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
</Relationships>
'@
[System.IO.File]::WriteAllText((Join-Path $temp '_rels\.rels'), $relsXml, $utf8)

# [Content_Types].xml
$ctSb = New-Object System.Text.StringBuilder
$null = $ctSb.Append('<?xml version="1.0" encoding="UTF-8" standalone="yes"?>')
$null = $ctSb.Append('<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">')
$null = $ctSb.Append('<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>')
$null = $ctSb.Append('<Default Extension="xml" ContentType="application/xml"/>')
$null = $ctSb.Append('<Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>')
for ($si = 0; $si -lt $sheets.Count; $si++) {
    $sheetIdx = $si + 1
    $null = $ctSb.AppendFormat('<Override PartName="/xl/worksheets/sheet{0}.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>', $sheetIdx)
}
$null = $ctSb.Append('<Override PartName="/xl/sharedStrings.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml"/>')
$null = $ctSb.Append('</Types>')
[System.IO.File]::WriteAllText((Join-Path $temp '[Content_Types].xml'), $ctSb.ToString(), $utf8)

# ZIP으로 묶기
Add-Type -AssemblyName System.IO.Compression.FileSystem
if (Test-Path $xlsxPath) { Remove-Item $xlsxPath -Force }
[System.IO.Compression.ZipFile]::CreateFromDirectory($temp, $xlsxPath, [System.IO.Compression.CompressionLevel]::Optimal, $false)

$size = (Get-Item $xlsxPath).Length
Write-Output "Created: $xlsxPath ($size bytes, $($sheets.Count) sheets, $($stringPool.Count) unique strings)"
foreach ($sheet in $sheets) {
    Write-Output ("  - {0,-10} : {1} rows" -f $sheet.Name, $sheet.Rows.Count)
}
