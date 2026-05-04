diskpart /s .\winautodeploy.diskpart
dism /apply-image /imagefile:install.wim /index:1 /applydir:e:\
bcdboot /s W: E:\Windows
reg load HKLM\s E:\Windows\System32\config\SYSTEM
reg add HKLM\s\Setup /v CmdLine /t REG_SZ /f /d "cmd.exe"
mkdir E:\Windows\System32\opt
xcopy /E ..\windeploy\bin\Release\* E:\Windows\System32\opt