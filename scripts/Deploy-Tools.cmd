@echo off
REM Deploys every tool to the batch server. Run as the service account.
dotnet publish BatchTools.sln -c Release -o D:\Apps\_publish
iisreset /noforce
