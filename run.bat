@echo off
dotnet run --project "%~dp0src\Assembler.csproj" -- %*
exit /b %errorlevel%
