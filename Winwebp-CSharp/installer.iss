; Winwebp Installer Script for Inno Setup
; https://jrsoftware.org/isinfo.php

#define MyAppName "Winwebp"
#ifndef MyAppVersion
  #define MyAppVersion "0.0.0-local"
#endif
#define MyAppPublisher "Mobiz International Pvt Ltd"
#define MyAppURL "https://mobiz.lk"
#define MyAppExeName "Winwebp.exe"
#define DotNetVersion "9.0"
#define DotNetInstallerUrl "https://download.visualstudio.microsoft.com/download/pr/685792b6-4827-4dca-a971-bce5d7905170/1bf64e6a394f3a9b88f4a64f6da42fdb/windowsdesktop-runtime-9.0.0-win-x64.exe"
#define DotNetInstallerFile "windowsdesktop-runtime-9.0.0-win-x64.exe"

[Setup]
AppId={{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
LicenseFile=LICENSE.txt
InfoAfterFile=README.txt
OutputDir=installer_output
OutputBaseFilename=Winwebp_Setup_{#MyAppVersion}
SetupIconFile=Resources\icon.ico
WizardImageFile=Resources\wizard-banner.bmp
WizardSmallImageFile=Resources\wizard-small.bmp
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "contextmenu"; Description: "Add 'Convert to WebP' to right-click menu for images"; GroupDescription: "Windows Integration:"

[Files]
Source: "bin\Release\net9.0-windows\Winwebp.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net9.0-windows\Winwebp.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net9.0-windows\Winwebp.deps.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net9.0-windows\Winwebp.runtimeconfig.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net9.0-windows\cwebp.exe"; DestDir: "{app}"; Flags: ignoreversion
; Bundled .NET Desktop Runtime installer (not installed to app dir, extracted to temp)
Source: "prerequisites\{#DotNetInstallerFile}"; DestDir: "{tmp}"; Flags: ignoreversion deleteafterinstall; Check: not IsDotNetInstalled

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
; Context menu for PNG files
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.png\shell\Winwebp"; ValueType: string; ValueName: ""; ValueData: "Convert to WebP with Winwebp"; Tasks: contextmenu; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.png\shell\Winwebp"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\{#MyAppExeName}"; Tasks: contextmenu
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.png\shell\Winwebp\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" --silent --notify ""%1"""; Tasks: contextmenu

; Context menu for JPG files
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.jpg\shell\Winwebp"; ValueType: string; ValueName: ""; ValueData: "Convert to WebP with Winwebp"; Tasks: contextmenu; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.jpg\shell\Winwebp"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\{#MyAppExeName}"; Tasks: contextmenu
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.jpg\shell\Winwebp\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" --silent --notify ""%1"""; Tasks: contextmenu

; Context menu for JPEG files
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.jpeg\shell\Winwebp"; ValueType: string; ValueName: ""; ValueData: "Convert to WebP with Winwebp"; Tasks: contextmenu; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.jpeg\shell\Winwebp"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\{#MyAppExeName}"; Tasks: contextmenu
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.jpeg\shell\Winwebp\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" --silent --notify ""%1"""; Tasks: contextmenu

; Context menu for GIF files
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gif\shell\Winwebp"; ValueType: string; ValueName: ""; ValueData: "Convert to WebP with Winwebp"; Tasks: contextmenu; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gif\shell\Winwebp"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\{#MyAppExeName}"; Tasks: contextmenu
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gif\shell\Winwebp\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" --silent --notify ""%1"""; Tasks: contextmenu

; Context menu for BMP files
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bmp\shell\Winwebp"; ValueType: string; ValueName: ""; ValueData: "Convert to WebP with Winwebp"; Tasks: contextmenu; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bmp\shell\Winwebp"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\{#MyAppExeName}"; Tasks: contextmenu
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bmp\shell\Winwebp\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" --silent --notify ""%1"""; Tasks: contextmenu

; Context menu for TIFF files
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tiff\shell\Winwebp"; ValueType: string; ValueName: ""; ValueData: "Convert to WebP with Winwebp"; Tasks: contextmenu; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tiff\shell\Winwebp"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\{#MyAppExeName}"; Tasks: contextmenu
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tiff\shell\Winwebp\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" --silent --notify ""%1"""; Tasks: contextmenu

Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tif\shell\Winwebp"; ValueType: string; ValueName: ""; ValueData: "Convert to WebP with Winwebp"; Tasks: contextmenu; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tif\shell\Winwebp"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\{#MyAppExeName}"; Tasks: contextmenu
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tif\shell\Winwebp\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" --silent --notify ""%1"""; Tasks: contextmenu

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
var
  DotNetNeeded: Boolean;

function IsDotNetInstalled(): Boolean;
begin
  // Check for WindowsDesktop runtime 9.x in registry
  Result := RegKeyExists(HKLM, 'SOFTWARE\WOW6432Node\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App\9.0.0') or
            RegKeyExists(HKLM, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App\9.0.0') or
            RegKeyExists(HKLM, 'SOFTWARE\WOW6432Node\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App\9.0.1') or
            RegKeyExists(HKLM, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App\9.0.1') or
            RegKeyExists(HKLM, 'SOFTWARE\WOW6432Node\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App\9.0.2') or
            RegKeyExists(HKLM, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App\9.0.2');

  if not Result then
  begin
    // Fallback: check program files
    Result := DirExists(ExpandConstant('{commonpf}\dotnet\shared\Microsoft.WindowsDesktop.App\9.0.0')) or
              DirExists(ExpandConstant('{commonpf}\dotnet\shared\Microsoft.WindowsDesktop.App\9.0.1')) or
              DirExists(ExpandConstant('{commonpf}\dotnet\shared\Microsoft.WindowsDesktop.App\9.0.2'));
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  ResultCode: Integer;
  InstallerPath: String;
begin
  Result := True;

  if CurPageID = wpReady then
  begin
    DotNetNeeded := not IsDotNetInstalled();

    if DotNetNeeded then
    begin
      InstallerPath := ExpandConstant('{tmp}\{#DotNetInstallerFile}');

      if MsgBox('Winwebp requires Microsoft .NET 9.0 Desktop Runtime which is not installed on your system.' + #13#10 + #13#10 +
                'The runtime is bundled with this installer and will be installed now.' + #13#10 +
                'This may require administrator privileges.',
                mbConfirmation, MB_OKCANCEL) = IDOK then
      begin
        // Run the bundled .NET installer (already extracted to {tmp} by Inno Setup)
        if Exec(InstallerPath, '/install /quiet /norestart', '', SW_SHOW, ewWaitUntilTerminated, ResultCode) then
        begin
          if ResultCode = 0 then
          begin
            MsgBox('.NET 9.0 Desktop Runtime installed successfully!', mbInformation, MB_OK);
          end
          else if (ResultCode = 1641) or (ResultCode = 3010) then
          begin
            MsgBox('.NET 9.0 Desktop Runtime installed. Please restart your computer after setup completes.', mbInformation, MB_OK);
          end
          else
          begin
            MsgBox('The .NET installer returned code: ' + IntToStr(ResultCode) + '. ' +
                   'The installation may have succeeded. If Winwebp does not work, please install .NET 9.0 Desktop Runtime manually from:' + #13#10 +
                   'https://dotnet.microsoft.com/en-us/download/dotnet/9.0',
                   mbInformation, MB_OK);
          end;
        end
        else
        begin
          MsgBox('Failed to run the .NET installer. Please install .NET 9.0 Desktop Runtime manually from:' + #13#10 +
                 'https://dotnet.microsoft.com/en-us/download/dotnet/9.0', mbError, MB_OK);
        end;
      end
      else
      begin
        if MsgBox('Winwebp will not work without .NET 9.0 Desktop Runtime.' + #13#10 + #13#10 +
                  'You can install it later from:' + #13#10 +
                  'https://dotnet.microsoft.com/en-us/download/dotnet/9.0' + #13#10 + #13#10 +
                  'Do you want to continue the installation anyway?', mbConfirmation, MB_YESNO) = IDNO then
        begin
          Result := False;
        end;
      end;
    end;
  end;
end;

function UpdateReadyMemo(Space, NewLine, MemoUserInfoInfo, MemoDirInfo, MemoTypeInfo, MemoComponentsInfo, MemoGroupInfo, MemoTasksInfo: String): String;
var
  S: String;
begin
  S := '';

  if not IsDotNetInstalled() then
    S := S + 'Prerequisites to install:' + NewLine + Space + 'Microsoft .NET 9.0 Desktop Runtime (bundled)' + NewLine + NewLine;

  if MemoDirInfo <> '' then
    S := S + MemoDirInfo + NewLine + NewLine;

  if MemoGroupInfo <> '' then
    S := S + MemoGroupInfo + NewLine + NewLine;

  if MemoTasksInfo <> '' then
    S := S + MemoTasksInfo + NewLine + NewLine;

  Result := S;
end;
