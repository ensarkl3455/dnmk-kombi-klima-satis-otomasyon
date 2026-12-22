@echo off
chcp 65001 >nul
title DNMK Kombi & Klima - VTYS Masaustu Otomasyonu
if not exist "%~dp0DnmkSatisOtomasyon\bin\Release\net48\DnmkSatisOtomasyon.exe" (
    echo Uygulama derleniyor...
    dotnet build "%~dp0DnmkSatisOtomasyon\DnmkSatisOtomasyon.csproj" -c Release
)
start "" "%~dp0DnmkSatisOtomasyon\bin\Release\net48\DnmkSatisOtomasyon.exe"

