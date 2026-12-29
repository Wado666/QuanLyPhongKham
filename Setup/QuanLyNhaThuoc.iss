[Setup]
AppName=Quản lý Phòng khám & Nhà thuốc
AppVersion=1.0
DefaultDirName={autopf}\QuanLyNhaThuoc
DefaultGroupName=Quản lý Phòng khám & Nhà thuốc
OutputDir=Output
OutputBaseFilename=QuanLyNhaThuoc_Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
DisableProgramGroupPage=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "..\QuanLyNhaThuoc\bin\Release\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\Database\QuanLyPhongKham.sql"; DestDir: "{app}\Database"; Flags: ignoreversion
Source: "..\Database\NangCap.sql"; DestDir: "{app}\Database"; Flags: ignoreversion
Source: "..\Docs\*"; DestDir: "{app}\Docs"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\README.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\Quản lý Phòng khám & Nhà thuốc"; Filename: "{app}\QuanLyNhaThuoc.exe"
Name: "{autodesktop}\Quản lý Phòng khám & Nhà thuốc"; Filename: "{app}\QuanLyNhaThuoc.exe"

[Run]
Filename: "{app}\QuanLyNhaThuoc.exe"; Description: "Khởi động ứng dụng ngay"; Flags: nowait postinstall skipifsilent

[Code]
function CoDotNet48(): Boolean;
var
  release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', release) and (release >= 528040);
end;

function InitializeSetup(): Boolean;
begin
  if not CoDotNet48() then
  begin
    MsgBox('Máy tính chưa có .NET Framework 4.8.' + #13#10 + 'Vui lòng cài .NET Framework 4.8 (hoặc chạy Windows Update) trước khi tiếp tục.', mbInformation, MB_OK);
    Result := False;
  end
  else
    Result := True;
end;
