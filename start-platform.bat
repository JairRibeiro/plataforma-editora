@echo off
title Plataforma Editora - Inicializacao
echo.
echo Iniciando Plataforma Editora...
echo =================================
echo.

REM Verificar se PowerShell está disponível
where powershell.exe >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo ❌ PowerShell nao encontrado. Por favor, instale o PowerShell.
    pause
    exit /b 1
)

REM Executar script PowerShell
powershell.exe -ExecutionPolicy Bypass -File "%~dp0start-platform.ps1"

echo.
echo Pressione qualquer tecla para sair...
pause >nul