; Installer of the Church Management System, for Inno Setup 6. Run Build-Installer.ps1 instead of compiling this file directly:
; that script collects the files, checks them and passes the values below.
#ifndef AppVersion
  #error Run Build-Installer.ps1
#endif
#ifdef TestBuild
  ; Tried out with /DTestBuild: another name and identity, and no administrator rights.
  #define AppName "Church Management System (test)"
  #define AppGuid "C49E61B8-27AF-4D0C-A3D6-18F7E50B2C93"
  #define Rights "lowest"
#else
  #define AppName "Church Management System"
  #define AppGuid "A1F2C7D4-0E63-4B7A-9C15-7D5E2B90F36A"
  #define Rights "admin"
#endif
#define AppExe "Church Management System.exe"

[Setup]
AppId={{{#AppGuid}}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
VersionInfoVersion={#AppVersion}
DefaultDirName={autopf}\{#AppName}
DisableProgramGroupPage=yes
DefaultGroupName={#AppName}
UninstallDisplayIcon={app}\{#AppExe}
OutputDir={#OutputFolder}
OutputBaseFilename=ChurchManagementSystem-Setup-{#AppVersion}
SetupIconFile={#IconFile}
WizardStyle=modern
Compression=lzma2/max
SolidCompression=yes
PrivilegesRequired={#Rights}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
CloseApplications=yes
RestartApplications=no

[Tasks]
Name: desktopicon; Description: "Create a shortcut on the desktop"

[InstallDelete]
; Program files of the previous version. Church records are never kept in this folder.
Type: files; Name: "{app}\*.dll"

[Files]
Source: "{#FilesFolder}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
Source: "{#LocalDbFile}"; DestDir: "{tmp}"; DestName: "SqlLocalDB.msi"; Flags: deleteafterinstall; Check: EngineNeeded

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "Open the {#AppName}"; Flags: nowait postinstall skipifsilent runasoriginaluser

[Code]
const
  EngineKey = 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions';
  RestartCode = 3010;

var
  RestartWanted: Boolean;

{ Any version is enough here: the program itself checks whether it can use the database. }
function EngineNeeded: Boolean;
var
  Names: TArrayOfString;
begin
  Result := not (RegGetSubkeyNames(HKLM64, EngineKey, Names) and (GetArrayLength(Names) > 0));
end;

{ -1, 0 or 1. Versions are three numbers with dots. }
function CompareVersions(A, B: String): Integer;
var
  Left, Right: Int64;
begin
  Result := 0;
  if StrToVersion(A, Left) and StrToVersion(B, Right) then Result := ComparePackedVersion(Left, Right);
end;

function InitializeSetup: Boolean;
var
  Installed: String;
begin
  Result := True;
  if not IsDotNetInstalled(net48, 0) then
  begin
    SuppressibleMsgBox('This program needs Microsoft .NET Framework 4.8. Please run Windows Update and then start this installer again.', mbCriticalError, MB_OK, IDOK);
    Result := False;
  end
  else if RegQueryStringValue(HKA, 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{{#AppGuid}}_is1', 'DisplayVersion', Installed)
    and (CompareVersions(Installed, '{#AppVersion}') > 0) then
  begin
    SuppressibleMsgBox('A newer version (' + Installed + ') is already installed. Nothing was changed.', mbCriticalError, MB_OK, IDOK);
    Result := False;
  end;
end;

function UpdateReadyMemo(Space, NewLine, MemoUserInfoInfo, MemoDirInfo, MemoTypeInfo, MemoComponentsInfo, MemoGroupInfo, MemoTasksInfo: String): String;
begin
  Result := MemoDirInfo;
  if MemoTasksInfo <> '' then Result := Result + NewLine + NewLine + MemoTasksInfo;
  if EngineNeeded then
    Result := Result + NewLine + NewLine + 'Database engine:' + NewLine + Space + 'Microsoft SQL Server LocalDB will be installed as well.' + NewLine +
      Space + 'By choosing Install you accept its Microsoft licence terms (aka.ms/useterms).';
  Result := Result + NewLine + NewLine + 'Church records:' + NewLine + Space + 'Records that are already on this computer are not changed.';
end;

{ Runs after the files are in place. Without the engine the program cannot work, so a failure is shown clearly. }
procedure CurStepChanged(CurStep: TSetupStep);
var
  Code: Integer;
begin
  if (CurStep <> ssPostInstall) or not EngineNeeded then Exit;
  WizardForm.StatusLabel.Caption := 'Installing the database engine...';
  if not Exec(ExpandConstant('{sys}\msiexec.exe'), '/i "' + ExpandConstant('{tmp}\SqlLocalDB.msi') + '" /qn /norestart IACCEPTSQLLOCALDBLICENSETERMS=YES', '', SW_HIDE, ewWaitUntilTerminated, Code) then Code := -1;
  if Code = RestartCode then RestartWanted := True
  else if Code <> 0 then
  begin
    Log('LocalDB installer returned ' + IntToStr(Code));
    SuppressibleMsgBox('The database engine could not be installed (code ' + IntToStr(Code) + '). The church program cannot start without it. Please restart the computer and run this installer again.', mbCriticalError, MB_OK, IDOK);
  end;
end;

function NeedRestart: Boolean;
begin
  Result := RestartWanted;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
    SuppressibleMsgBox('The program is removed. The church records and email settings are still on this computer, in each person''s folder AppData\Local\ChurchManagementStandalone, and are used again if you install the program again.', mbInformation, MB_OK, IDOK);
end;
