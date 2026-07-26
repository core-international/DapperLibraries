@echo off
REM Runs the test projects that need no external database.
REM
REM Excluded because they need infrastructure that is not present on every machine:
REM   DapperLibrary.SqlServer.Tests   - LocalDB (or Docker)
REM   DapperLibrary.Docker.Tests      - a running Docker daemon
REM   DapperLibrary.Installation.Tests- Windows installer / registry access
REM Run those explicitly when the prerequisites are available.

SETLOCAL

IF NOT DEFINED Configuration SET Configuration=Debug

SET PROJECTS=^
 DapperLibrary.Tests\DapperLibrary.Tests.csproj^
 DapperLibrary.InMemory.Tests\DapperLibrary.InMemory.Tests.csproj^
 DapperLibrary.SQLite.Tests\DapperLibrary.SQLite.Tests.csproj^
 DapperLibrary.Pivot.Tests\DapperLibrary.Pivot.Tests.csproj^
 DapperLibrary.Merge.Tests\DapperLibrary.Merge.Tests.csproj^
 DependencyInjectionLibrary.Tests\DependencyInjectionLibrary.Test.csproj^
 PropertyBagLibrary.Tests\PropertyBagLibrary.Test.csproj^
 SerilogLibrary.Tests\SerilogLibrary.Test.csproj^
 SpreedsheetLibrary.Tests\SpreedsheetLibrary.Tests.csproj^
 ExcelReader.Tests\ExcelReader.Tests.csproj

SET FAILED=0
FOR %%P IN (%PROJECTS%) DO (
    echo.
    echo === %%P ===
    dotnet test "%%P" -c %Configuration% --nologo
    IF ERRORLEVEL 1 SET FAILED=1
)

IF %FAILED%==1 (
    echo.
    echo TESTS FAILED.
    EXIT /B 1
)

echo.
echo All tests passed.
EXIT /B 0
