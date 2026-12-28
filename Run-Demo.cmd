@echo off
setlocal
cd /d "%~dp0Presentation"
dotnet build -p:Demo=true || goto failed
dotnet bin\demo\Debug\net11.0\Presentation.dll --self-test || goto failed
echo Open http://localhost:5245 in your browser.
dotnet bin\demo\Debug\net11.0\Presentation.dll --urls http://localhost:5245
exit /b
:failed
echo Check that the .NET 11 SDK is installed.
pause
exit /b 1
