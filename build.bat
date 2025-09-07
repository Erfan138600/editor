@echo off
echo Building Image Editor...
dotnet build -c Release
echo.
echo Build completed! Executable is in: bin\Release\net6.0-windows\
echo.
pause
