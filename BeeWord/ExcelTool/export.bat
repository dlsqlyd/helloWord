@echo off
@chcp 65001 > nul
@REG ADD HKCU\CONSOLE /f /v VirtualTerminalLevel /t REG_DWORD /d 1 > nul
exporter.exe 
echo.
set /P id="导出完成，按任意键继续..."