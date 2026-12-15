<#
.SYNOPSIS
  Build HIS from source (MPS + HIS.Desktop.sln) and lay out a runnable HIS folder (replaces the old prebuilt "histest").

.DESCRIPTION
  Folder layout (same as gitlab.hkpro.vn/linksoft), e.g. D:\linksoft\code:
      <Code>\frontend\hisnguonmo\     this repo
      <Code>\frontend\lib\            prebuilt libraries
      <Code>\test\histest\x64\        run folder (prebuilt runtime of the histest repo, updated by this script)

  Steps
    1. Check the run folder (test\histest\x64 already holds ReferencedAssemblies, Plugins, templates, Integrate...).
       Optional -BaseRuntime <x64 folder>: copy missing / newer files from another prebuilt runtime.
    2. Build in stages; after each stage the outputs are copied into histest\x64 so the next stage compiles
       against the freshly built assemblies (hkpro.build.targets prefers histest\x64\ReferencedAssemblies over old lib DLLs):
         MpsCore       MPS\MPS, MPS\MPS.ProcessorBase
         MpsPdo        MPS\MPS.Processor\*.PDO           (print data objects used by plugins)
         MpsProcessor  MPS\MPS.Processor\* (not .PDO)    (print processors, Plugins\MpsProcessor)
         His           HIS\HIS.Desktop.sln               (main app, plugins, UC, libraries)
         Ngoai         projects outside HIS.Desktop.sln (this repo and ..\common) whose DLL HIS ships
                       (already in the run folder), plus every desktop plugin of this repo
    3. Copy outputs over the run folder (Plugins\Module, Plugins\MpsProcessor, Plugins\FrdProcessor, ReferencedAssemblies, root).
       Projects that fail to compile keep the prebuilt DLL from the base runtime.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File build\build.ps1                       # full build
  powershell -ExecutionPolicy Bypass -File build\build.ps1 -Stage His            # only HIS.Desktop.sln
  powershell -ExecutionPolicy Bypass -File build\build.ps1 -Project *BedAssign*  # only matching projects
  powershell -ExecutionPolicy Bypass -File build\build.ps1 -RetryFailed          # only projects that failed last time
  powershell -ExecutionPolicy Bypass -File build\build.ps1 -SkipBuild            # only re-copy outputs
#>
param(
    [string]$Configuration = 'Debug',
    [string]$BaseRuntime = '',          # prebuilt runtime used to seed the run folder (needed only the first time)
    [string[]]$Stage = @('All'),        # All, MpsCore, MpsPdo, MpsProcessor, His, Ngoai (several: -Stage MpsPdo,His)
    [switch]$SkipBuild,
    [switch]$SkipLayout,
    [int]$MaxCpu = 0,
    [string[]]$Project = @(),           # build only these projects (csproj name, wildcards allowed), e.g. -Project HIS.Desktop.Plugins.Camera,*BedAssign*
    [switch]$RetryFailed                # build only the projects listed in build\logs\failed-projects.txt
)

$ErrorActionPreference = 'Stop'
# "powershell -File ... -Stage a,b" passes one string "a,b": split it here
$Stage = @($Stage | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim() } | Where-Object { $_ })
$bad = @($Stage | Where-Object { $_ -notin 'All', 'MpsCore', 'MpsPdo', 'MpsProcessor', 'His', 'Ngoai' })
if ($bad) { throw "-Stage khong hop le: $($bad -join ', ') (chon: All, MpsCore, MpsPdo, MpsProcessor, His, Ngoai)" }
$BuildDir = $PSScriptRoot
$Repo = Split-Path $BuildDir -Parent
$Root = Split-Path $Repo -Parent
$Lib = Join-Path $Root 'lib'
$Code = Split-Path $Root -Parent
$Run = Join-Path $Code 'test\histest\x64'
$RA = Join-Path $Run 'ReferencedAssemblies'
$Sln = Join-Path $Repo 'HIS\HIS.Desktop.sln'
$MpsDir = Join-Path $Repo 'MPS'
$LogDir = Join-Path $BuildDir 'logs'
$FailedList = Join-Path $LogDir 'failed-projects.txt'
New-Item -ItemType Directory -Force -Path $LogDir | Out-Null
if (-not (Test-Path $Run)) { throw "Khong thay thu muc chay $Run (clone repo test/histest vao $Code\test\histest)" }

function Step($t) { Write-Host "`n=== $t ===" -ForegroundColor Cyan }
function Name($p) { [IO.Path]::GetFileNameWithoutExtension($p) }

# ---------------------------------------------------------------- 1. seed run folder
Step "1. Chuan bi thu muc chay $Run"
if (-not (Test-Path $Lib)) { throw "Khong thay thu muc lib: $Lib" }
$raEmpty = -not (Test-Path $RA) -or -not (Get-ChildItem $RA -Filter *.dll -ErrorAction SilentlyContinue | Select-Object -First 1)
if ((Test-Path $RA) -and ((Get-Item $RA).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
    # junction left from a previous setup: replace by a real folder so build outputs never write into another tree
    cmd /c rmdir "$RA" | Out-Null
    $raEmpty = $true
}
if ($raEmpty -or $BaseRuntime) {
    if (-not $BaseRuntime) { throw "$RA trong: clone lai repo test/histest vao $Code\test\histest (hoac chi -BaseRuntime <thu muc x64 dung san>)" }
    if (-not (Test-Path $BaseRuntime)) { throw "Khong thay BaseRuntime: $BaseRuntime" }
    Write-Host "Seed tu $BaseRuntime (chi chep file chua co / moi hon)"
    # Integrate holds per-machine state (ControlState DB, EMR config) -> real copy, never a link to another tree
    $integ = Join-Path $Run 'Integrate'
    if ((Test-Path $integ) -and ((Get-Item $integ).Attributes -band [IO.FileAttributes]::ReparsePoint)) { cmd /c rmdir "$integ" | Out-Null }
    $cs = Join-Path $integ 'ControlState\DB\CSDB.db'
    if ((Test-Path $cs) -and (Get-Item $cs).Length -eq 0) { Remove-Item $cs -Force }   # empty DB auto-created when Integrate was missing
    robocopy "$BaseRuntime" "$Run" /E /XO /R:1 /W:1 /NFL /NDL /NJH /NP /XD Logs temp /XF ConfigSystem.xml HIS.exe.config *.bak_* | Out-Null
}
foreach ($d in 'Plugins\Module', 'Plugins\MpsProcessor', 'Plugins\FrdProcessor', 'ReferencedAssemblies', 'Logs', 'temp') {
    New-Item -ItemType Directory -Force -Path (Join-Path $Run $d) | Out-Null
}

# ---------------------------------------------------------------- project sets per stage (full csproj paths)
$slnDir = Split-Path $Sln -Parent
$slnAll = Select-String -Path $Sln -Pattern '"([^"]+\.csproj)"' -AllMatches | ForEach-Object { $_.Matches } | ForEach-Object { $_.Groups[1].Value }
$slnMissing = @($slnAll | Where-Object { -not (Test-Path (Join-Path $slnDir $_)) })
$mpsAll = @(Get-ChildItem $MpsDir -Recurse -Filter *.csproj | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' } | ForEach-Object { $_.FullName })
$sets = [ordered]@{
    MpsCore      = @($mpsAll | Where-Object { (Name $_) -in 'MPS', 'MPS.ProcessorBase' })
    MpsPdo       = @($mpsAll | Where-Object { (Name $_) -match '\.PDO$' })
    MpsProcessor = @($mpsAll | Where-Object { (Name $_) -notmatch '\.PDO$' -and (Name $_) -notin 'MPS', 'MPS.ProcessorBase' })
    His          = @($slnAll | Where-Object { Test-Path (Join-Path $slnDir $_) } | ForEach-Object { [IO.Path]::GetFullPath((Join-Path $slnDir $_)) })
}
function Get-AssemblyName($csproj) {
    $xml = Get-Content $csproj -Raw
    if ($xml -match '<AssemblyName>([^<]+)</AssemblyName>') { return $Matches[1] }
    return Name $csproj
}
# Two sln projects with one AssemblyName (old copy kept beside the current one, e.g. ServiceExecute2.88.5) write the same
# DLL and resources.dll: the one laid out last would win. Keep the project named after its assembly, skip the others.
$dupSkip = @()
foreach ($g in $sets.His | Group-Object { (Get-AssemblyName $_).ToLowerInvariant() } | Where-Object Count -gt 1) {
    $keep = @($g.Group | Where-Object { (Name $_).ToLowerInvariant() -eq $g.Name } | Select-Object -First 1)
    if (-not $keep) { $keep = @($g.Group | Select-Object -First 1) }
    $dupSkip += @($g.Group | Where-Object { $_ -ne $keep[0] })
    Write-Host "Trung AssemblyName $($g.Name): dung $(Name $keep[0]), bo qua $((@($g.Group | Where-Object { $_ -ne $keep[0] }) | ForEach-Object { Name $_ }) -join ', ')" -ForegroundColor Yellow
}
if ($dupSkip) { $sets.His = @($sets.His | Where-Object { $dupSkip -notcontains $_ }) }
# Projects outside HIS.Desktop.sln (about 780: plugins, UC, Common, ..\common) would otherwise reach histest only when someone
# builds them by hand. Taken: a DLL HIS already ships (same name in the run folder), or a desktop plugin of this repo (new ones too).
# An assembly the sln (or another project found first) already builds is skipped, so an old copy never overwrites it.
$shipped = @{}
foreach ($d in $Run, $RA, (Join-Path $Run 'Plugins\Module'), (Join-Path $Run 'Plugins\MpsProcessor'), (Join-Path $Run 'Plugins\FrdProcessor')) {
    Get-ChildItem "$d\*" -File -Include *.dll, *.exe -ErrorAction SilentlyContinue | ForEach-Object { $shipped[$_.BaseName.ToLowerInvariant()] = 1 }
}
$taken = @{}
foreach ($p in $sets.His + $mpsAll) { $taken[(Get-AssemblyName $p).ToLowerInvariant()] = 1; $taken[$p.ToLowerInvariant()] = 1 }
$sets.Ngoai = @(foreach ($src in $Repo, (Join-Path $Root 'common')) {
    if (-not (Test-Path $src)) { continue }
    foreach ($f in Get-ChildItem $src -Recurse -Filter *.csproj | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' }) {
        if ($taken.ContainsKey($f.FullName.ToLowerInvariant())) { continue }
        $asm = Get-AssemblyName $f.FullName
        $key = $asm.ToLowerInvariant()
        if ($taken.ContainsKey($key)) { continue }
        $plugin = $src -eq $Repo -and $asm -match '\.Desktop\.Plugins\.' -and $asm -notmatch '\.Library\.'
        if (-not ($shipped.ContainsKey($key) -or $plugin)) { continue }
        $taken[$key] = 1
        $f.FullName
    }
})
# full path -> path as written in HIS.Desktop.sln (a .slnf must list the sln's own relative paths)
$slnRel = @{}
foreach ($r in $slnAll) { $slnRel[[IO.Path]::GetFullPath((Join-Path $slnDir $r)).ToLowerInvariant()] = $r }
$stages = if ($Stage -contains 'All') { @($sets.Keys) } else { @($sets.Keys | Where-Object { $Stage -contains $_ }) }

if ($RetryFailed) {
    if (-not (Test-Path $FailedList)) { throw "Chua co $FailedList (chay build day du truoc)" }
    $Project += Get-Content $FailedList | Where-Object { $_.Trim() } | ForEach-Object { Name $_.Trim() }
}
# "powershell -File ... -Project a,b" passes one string "a,b": split it here
$Project = @($Project | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim() } | Where-Object { $_ })
$partial = $Project.Count -gt 0
function Select-Projects($list) {
    if (-not $partial) { return @($list) }
    return @($list | Where-Object { $n = Name $_; @($Project | Where-Object { $n -like $_ }).Count -gt 0 })
}

# ---------------------------------------------------------------- layout helper
$module = Join-Path $Run 'Plugins\Module'
$mpsOut = Join-Path $Run 'Plugins\MpsProcessor'
$frd = Join-Path $Run 'Plugins\FrdProcessor'
$locked = New-Object System.Collections.Generic.List[string]
function Copy-Output($src, $dst) {
    try { Copy-Item $src $dst -Force; return $true }
    catch { $locked.Add($src); return $false }
}
function Invoke-Layout($csprojs, $label) {
    $n = [ordered]@{ Module = 0; Mps = 0; Frd = 0; RA = 0; Root = 0 }
    foreach ($path in $csprojs) {
        $xml = Get-Content $path -Raw
        $asm = if ($xml -match '<AssemblyName>([^<]+)</AssemblyName>') { $Matches[1] } else { Name $path }
        $type = if ($xml -match '<OutputType>([^<]+)</OutputType>') { $Matches[1] } else { 'Library' }
        $ext = if ($type -match 'Exe') { '.exe' } else { '.dll' }
        $out = Join-Path (Split-Path $path -Parent) "bin\$Configuration\$asm$ext"
        if (-not (Test-Path $out)) { continue }
        $name = "$asm$ext"
        if ($asm -eq 'HIS') {
            # main application
            foreach ($f in 'HIS.exe', 'HIS.pdb') { $s = Join-Path (Split-Path $out -Parent) $f; if ((Test-Path $s) -and (Copy-Output $s $Run)) { $n.Root++ } }
            if (-not (Test-Path (Join-Path $Run 'HIS.exe.config'))) { Copy-Item ([IO.Path]::ChangeExtension($out, '.exe.config')) $Run }
            continue
        }
        if (Test-Path (Join-Path $module $name)) { $dst = $module; $k = 'Module' }
        elseif (Test-Path (Join-Path $mpsOut $name)) { $dst = $mpsOut; $k = 'Mps' }
        elseif (Test-Path (Join-Path $frd $name)) { $dst = $frd; $k = 'Frd' }
        elseif (Test-Path (Join-Path $RA $name)) { $dst = $RA; $k = 'RA' }
        elseif (Test-Path (Join-Path $Run $name)) { $dst = $Run; $k = 'Root' }
        elseif ($asm -match '\.Desktop\.Plugins\.' -and $asm -notmatch '\.Library\.') { $dst = $module; $k = 'Module' }
        elseif ($asm -match '^MPS\.Processor\.Mps\d+$') { $dst = $mpsOut; $k = 'Mps' }
        elseif ($asm -match '^FRD\.Processor\.Frd\d+$') { $dst = $frd; $k = 'Frd' }
        else { $dst = $RA; $k = 'RA' }
        if (Copy-Output $out $dst) {
            $pdb = [IO.Path]::ChangeExtension($out, '.pdb'); if (Test-Path $pdb) { Copy-Output $pdb $dst | Out-Null }
            # satellite resources (Lang.vi/en/my.resx) -> <run>\<culture>\, where HIS.exe probes them
            foreach ($res in Get-ChildItem (Split-Path $out -Parent) -Filter "$asm.resources.dll" -Recurse -Depth 1 -ErrorAction SilentlyContinue | Where-Object { $_.DirectoryName -ne (Split-Path $out -Parent) }) {
                $cultureDir = Join-Path $Run $res.Directory.Name
                if (-not (Test-Path $cultureDir)) { New-Item -ItemType Directory $cultureDir | Out-Null }
                Copy-Output $res.FullName $cultureDir | Out-Null
            }
            $n[$k]++
        }
    }
    Write-Host ("[{0}] da chep: Module {1}, MpsProcessor {2}, FrdProcessor {3}, ReferencedAssemblies {4}, goc {5}" -f $label, $n.Module, $n.Mps, $n.Frd, $n.RA, $n.Root) -ForegroundColor Green
}

# ---------------------------------------------------------------- 2. build (+ layout after each stage)
$msbuild = $null
if (-not $SkipBuild) {
    $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    $msbuild = & $vswhere -version '[16.0,17.0)' -products * -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
    if (-not $msbuild) { $msbuild = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1 }
    if (-not $msbuild) { throw 'Khong tim thay MSBuild (can Visual Studio 2019+)' }
    Write-Host "MSBuild: $msbuild"
    if ($slnMissing) { Write-Host "HIS.Desktop.sln: bo qua $($slnMissing.Count) project khong co trong repo:" -ForegroundColor Yellow; $slnMissing | ForEach-Object { "   $_" } }

    # assembly search: HintPath -> ReferencedAssemblies -> run folder -> Plugins\Module -> every lib folder with DLLs.
    # Plugins\Module: some plugins reference another plugin's DLL (HintPath ..\histest\x64\Plugins\Module\X.dll).
    $libDirs = Get-ChildItem $Lib -Recurse -Filter *.dll -ErrorAction SilentlyContinue | ForEach-Object { $_.DirectoryName } | Sort-Object -Unique
    $search = @('{CandidateAssemblyFiles}', '{HintPathFromItem}', $RA, $Run, $module, '{TargetFrameworkDirectory}', '{AssemblyFolders}', '{GAC}', '{RawFileName}') + $libDirs
    $rsp = Join-Path $LogDir 'hkpro.rsp'
    @(
        "/p:AssemblySearchPaths=`"$($search -join ';')`""
        "/p:CustomAfterMicrosoftCommonTargets=`"$(Join-Path $BuildDir 'hkpro.build.targets')`""
        "/p:HkproRA=`"$RA`""
        "/p:Configuration=$Configuration"
    ) | Set-Content -Encoding UTF8 $rsp
    $m = if ($MaxCpu -gt 0) { "/m:$MaxCpu" } else { '/m' }
}

$allBuilt = @(); $allFailed = @()
foreach ($st in $stages) {
    $list = Select-Projects $sets[$st]
    if (-not $list) { continue }
    if (-not $SkipBuild) {
        Step "2. Build $st ($($list.Count) project)"
        $errLog = Join-Path $LogDir "errors-$st.log"
        $log = Join-Path $LogDir "build-$st.log"
        if ($st -eq 'His') {
            # solution filter keeps solution-level configuration mapping and build order
            $slnf = Join-Path $slnDir 'HIS.Desktop.local.slnf'
            $rel = @($list | ForEach-Object { $slnRel[$_.ToLowerInvariant()] })
            @{ solution = @{ path = 'HIS.Desktop.sln'; projects = $rel } } | ConvertTo-Json -Depth 4 | Set-Content -Encoding UTF8 $slnf
            & $msbuild $slnf $m /nr:false /v:q /nologo "@$rsp" '"/p:Platform=Any CPU"' '/p:SolutionName=HIS.Desktop' "/flp:errorsonly;logfile=$errLog" "/flp1:verbosity=minimal;logfile=$log" | Out-Null
            Remove-Item $slnf -ErrorAction SilentlyContinue
        }
        else {
            # traversal project over the csproj files of this stage
            $proj = Join-Path $LogDir "stage-$st.proj"
            $items = ($list | ForEach-Object { "    <P Include=`"$([Security.SecurityElement]::Escape($_))`" />" }) -join "`r`n"
            @"
<Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <ItemGroup>
$items
  </ItemGroup>
  <Target Name="Build">
    <MSBuild Projects="@(P)" BuildInParallel="true" ContinueOnError="true" />
  </Target>
</Project>
"@ | Set-Content -Encoding UTF8 $proj
            # Ngoai: each project's own default platform (some are x86 only)
            $plat = @(if ($st -ne 'Ngoai') { '/p:Platform=AnyCPU' })   # @(...) keeps an array: PowerShell 5.1 splats a plain string char by char (MSB1001 Unknown switch: /)
            & $msbuild $proj $m /nr:false /v:q /nologo "@$rsp" @plat "/flp:errorsonly;logfile=$errLog" "/flp1:verbosity=minimal;logfile=$log" | Out-Null
        }
        $failed = @(if (Test-Path $errLog) { Select-String -Path $errLog -Pattern '\[([^\]]+\.csproj)\]\s*$' | ForEach-Object { $_.Matches[0].Groups[1].Value } | Sort-Object -Unique })
        if ($LASTEXITCODE -ne 0 -and $failed.Count -eq 0) {
            Write-Host "[$st] MSBuild loi truoc khi build project (exit $LASTEXITCODE), xem $errLog" -ForegroundColor Red
            Get-Content $errLog -TotalCount 5 -ErrorAction SilentlyContinue | ForEach-Object { "   $_" }
        }
        Write-Host ("[{0}] project loi: {1}/{2} (chi tiet: {3})" -f $st, $failed.Count, $list.Count, $errLog) -ForegroundColor $(if ($failed.Count) { 'Yellow' } else { 'Green' })
        $allBuilt += $list; $allFailed += $failed
    }
    if (-not $SkipLayout) { Invoke-Layout $list $st }
}

if (-not $SkipBuild) {
    # failure list across stages: only the entries of the projects built in this run are replaced
    $prev = if (Test-Path $FailedList) { @(Get-Content $FailedList | Where-Object { $_.Trim() } | ForEach-Object { $_.Trim() }) } else { @() }
    $keep = @($prev | Where-Object { $allBuilt -notcontains $_ })
    Set-Content -Encoding UTF8 -Path $FailedList -Value @($keep + $allFailed | Sort-Object -Unique)
    Write-Host ("Tong project loi: {0} (danh sach: {1})" -f @(Get-Content $FailedList | Where-Object { $_ }).Count, $FailedList) -ForegroundColor Yellow
}
if ($locked.Count) {
    Write-Host "Khong chep duoc $($locked.Count) file (dang bi khoa, hay tat HIS.exe roi chay lai voi -SkipBuild):" -ForegroundColor Yellow
    $locked | Select-Object -First 10 | ForEach-Object { "   $_" }
}
if (-not $SkipLayout) { Write-Host "Chay: $(Join-Path $Run 'HIS.exe')" }
