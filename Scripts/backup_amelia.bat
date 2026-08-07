@echo off
SET DB=SpaSystemDB
SET SERVER=localhost\SQLEXPRESS
SET FECHA=%date:~6,4%%date:~3,2%%date:~0,2%
SET HORA=%time:~0,2%%time:~3,2%
SET HORA=%HORA: =0%
SET DESTINO=C:\Users\%USERNAME%\OneDrive\Backups\Amelia
SET ARCHIVO=%DESTINO%\%DB%_%FECHA%_%HORA%.bak

IF NOT EXIST "%DESTINO%" MKDIR "%DESTINO%"

sqlcmd -S %SERVER% -E -Q "BACKUP DATABASE [%DB%] TO DISK='%ARCHIVO%' WITH FORMAT, COMPRESSION, STATS=10"

IF %ERRORLEVEL% EQU 0 (
    echo Backup exitoso: %ARCHIVO%
) ELSE (
    echo ERROR en backup
)

:: Borrar backups de más de 7 días
forfiles /p "%DESTINO%" /s /m *.bak /d -7 /c "cmd /c del @path" 2>nul
