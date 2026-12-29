@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /resource:fonti.txt /out:TecniQ.exe TecniQ.cs
if errorlevel 1 exit /b 1
start "" /wait TecniQ.exe --test
exit /b %errorlevel%
