@echo off
REM Builds the solution. This script no longer commits or pushes: it used to run
REM "git add -A && git commit -m '' && git push" unconditionally, without checking whether the
REM build had succeeded, which is why the history is full of empty-message commits containing
REM whatever happened to be in the working tree. Use Publish.bat for that, deliberately.

IF NOT DEFINED Configuration SET Configuration=Release

MSBuild.exe DapperLibraries.sln -t:clean
IF ERRORLEVEL 1 GOTO :failed

MSBuild.exe DapperLibraries.sln -t:restore -p:RestorePackagesConfig=true
IF ERRORLEVEL 1 GOTO :failed

MSBuild.exe DapperLibraries.sln -m /property:Configuration=%Configuration%
IF ERRORLEVEL 1 GOTO :failed

echo Build succeeded (%Configuration%).
EXIT /B 0

:failed
echo.
echo BUILD FAILED - nothing was packed or published.
EXIT /B 1
