@echo off
title Pornire CheckCantina
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0manage-proiect.ps1" -Action start
pause