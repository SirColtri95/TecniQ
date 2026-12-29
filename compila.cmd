@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /resource:fonti.txt /r:System.Management.dll /r:System.Web.Extensions.dll /out:TecniQ.exe TecniQ.cs Motore.cs Storico.cs ElettricoStorico.cs
if errorlevel 1 exit /b 1
start "" /wait TecniQ.exe --test
exit /b %errorlevel%