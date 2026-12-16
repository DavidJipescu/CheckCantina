@echo off
title Oprire CheckCantina
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0manage-proiect.ps1" -Action stop
pause