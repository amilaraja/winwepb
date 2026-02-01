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
  DownloadPage: TDownloadWizardPage;
  DotNetNeeded: Boolean;

function IsDotNetInstalled(): Boolean;
var
  ResultCode: Integer;
begin
  // Check if dotnet command works and reports version 9.x
  Result := Exec('dotnet', '--list-runtimes', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) and (ResultCode = 0);

  if Result then
  begin
    // Additional check: look for WindowsDesktop runtime 9.x in registry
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
end;

function OnDownloadProgress(const Url, FileName: String; const Progress, ProgressMax: Int64): Boolean;
begin
  if Progress = ProgressMax then
    Log(Format('Successfully downloaded file to {tmp}: %s', [FileName]));
  Result := True;
end;

procedure InitializeWizard;
begin
  DownloadPage := CreateDownloadPage(SetupMessage(msgWizardPreparing), SetupMessage(msgPreparingDesc), @OnDownloadProgress);
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  ResultCode: Integer;
begin
  Result := True;

  if CurPageID = wpReady then
  begin
    DotNetNeeded := not IsDotNetInstalled();

    if DotNetNeeded then
    begin
      if MsgBox('Winwebp requires Microsoft .NET 9.0 Desktop Runtime which is not installed on your system.' + #13#10 + #13#10 +
                'Would you like to download and install it now?' + #13#10 + #13#10 +
                'Note: This requires an internet connection and may take a few minutes.',
                mbConfirmation, MB_YESNO) = IDYES then
      begin
        DownloadPage.Clear;
        DownloadPage.Add('{#DotNetInstallerUrl}', 'dotnet-runtime-9.0-win-x64.exe', '');
        DownloadPage.Show;
        try
          try
            DownloadPage.Download;

            // Run the .NET installer
            if Exec(ExpandConstant('{tmp}\dotnet-runtime-9.0-win-x64.exe'), '/install /quiet /norestart', '', SW_SHOW, ewWaitUntilTerminated, ResultCode) then
            begin
              if ResultCode = 0 then
              begin
                MsgBox('.NET 9.0 Desktop Runtime installed successfully!', mbInformation, MB_OK);
              end
              else if ResultCode = 1641 then
              begin
                MsgBox('.NET 9.0 Desktop Runtime installed. A restart may be required.', mbInformation, MB_OK);
              end
              else if ResultCode = 3010 then
              begin
                MsgBox('.NET 9.0 Desktop Runtime installed. Please restart your computer after setup completes.', mbInformation, MB_OK);
              end
              else
              begin
                MsgBox('The .NET installer returned code: ' + IntToStr(ResultCode) + #13#10 +
                       'The installation may have succeeded. If Winwebp does not work, please install .NET 9.0 Desktop Runtime manually from microsoft.com/dotnet',
                       mbInformation, MB_OK);
              end;
            end
            else
            begin
              MsgBox('Failed to run .NET installer. Please install .NET 9.0 Desktop Runtime manually from microsoft.com/dotnet', mbError, MB_OK);
            end;
          except
            MsgBox('Failed to download .NET Runtime. Please check your internet connection and try again, or install .NET 9.0 Desktop Runtime manually from microsoft.com/dotnet', mbError, MB_OK);
            Result := False;
          end;
        finally
          DownloadPage.Hide;
        end;
      end
      else
      begin
        if MsgBox('Winwebp may not work without .NET 9.0 Desktop Runtime.' + #13#10 + #13#10 +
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

  if DotNetNeeded then
    S := S + 'Prerequisites to install:' + NewLine + Space + 'Microsoft .NET 9.0 Desktop Runtime' + NewLine + NewLine;

  if MemoDirInfo <> '' then
    S := S + MemoDirInfo + NewLine + NewLine;

  if MemoGroupInfo <> '' then
    S := S + MemoGroupInfo + NewLine + NewLine;

  if MemoTasksInfo <> '' then
    S := S + MemoTasksInfo + NewLine + NewLine;

  Result := S;
end;
