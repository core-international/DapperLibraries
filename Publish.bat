@echo off
REM Builds, tests, packs and commits - in that order, stopping at the first failure.
REM Split out of Build.bat so that compiling the solution no longer has the side effect of
REM pushing to the remote.
REM
REM Usage: Publish.bat "commit message" [build-number]
REM   build-number pins $(VersionBuildSuffix) so the produced packages reference a fixed set of
REM   sibling Net4x.* builds instead of floating to whatever is in the local feed.

SETLOCAL

IF "%~1"=="" (
    echo Usage: Publish.bat "commit message" [build-number]
    EXIT /B 2
)
SET MESSAGE=%~1

IF NOT DEFINED Configuration SET Configuration=Release

SET PINNED=
IF NOT "%~2"=="" SET PINNED=-p:VersionBuildSuffix=%~2

MSBuild.exe DapperLibraries.sln -t:restore -p:RestorePackagesConfig=true %PINNED%
IF ERRORLEVEL 1 GOTO :failed

MSBuild.exe DapperLibraries.sln -m /property:Configuration=%Configuration% %PINNED%
IF ERRORLEVEL 1 GOTO :failed

CALL Test.bat
IF ERRORLEVEL 1 GOTO :failed

MSBuild.exe DapperLibraries.sln -t:Pack -p:Configuration=%Configuration% %PINNED%
IF ERRORLEVEL 1 GOTO :failed

git add -A
IF ERRORLEVEL 1 GOTO :failed

git commit -m "%MESSAGE%"
IF ERRORLEVEL 1 GOTO :failed

git push
IF ERRORLEVEL 1 GOTO :failed

echo Published (%Configuration%).
EXIT /B 0

:failed
echo.
echo PUBLISH FAILED - nothing was pushed.
EXIT /B 1
