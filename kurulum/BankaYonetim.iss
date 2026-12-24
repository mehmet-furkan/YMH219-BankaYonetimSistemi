; Banka Yönetim Sistemi - Inno Setup 6 kurulum betiği
; Önce uygulama yayınlanır, sonra bu betik derlenir. İkisini birden yapan betik: kurulum\paketle.ps1
; Yönetici izni istemez; uygulama yalnızca kuran kullanıcı için kurulur.

#define UygulamaAdi "Banka Yönetim Sistemi"
#define Surum "2.0.0"
#define ExeAdi "BankaYonetim.UI.exe"

[Setup]
AppId={{6B1E1C52-7C0B-4B8E-9C35-2D4B7B0F2190}
AppName={#UygulamaAdi}
AppVersion={#Surum}
AppPublisher=YMH219 Dönem Projesi
DefaultDirName={autopf}\BankaYonetim
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DisableWelcomePage=no
DisableDirPage=no
DisableProgramGroupPage=yes
WizardStyle=modern
OutputDir=..\artifacts\kurulum
OutputBaseFilename=BankaYonetim-Kurulum-{#Surum}
Compression=lzma2/fast
SolidCompression=yes
LZMAUseSeparateProcess=yes
LZMANumBlockThreads=4
UninstallDisplayName={#UygulamaAdi}
UninstallDisplayIcon={app}\{#ExeAdi}

[Languages]
Name: "turkce"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\artifacts\yayin-{#Surum}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "{cm:LaunchProgram,{#UygulamaAdi}}"; Flags: nowait postinstall skipifsilent

; Kaldırma yalnızca program dosyalarını siler. Veritabanı (%LOCALAPPDATA%\BankaYonetim) bilerek bırakılır.
