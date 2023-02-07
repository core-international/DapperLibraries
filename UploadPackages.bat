cd Packages
FOR %%i IN (DapperLibrary.Archive.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (DapperLibrary.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (SerilogLibrary.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (DapperLibrary.MockSqlServer.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (DapperLibrary.OleDb.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (SpreadsheetLibrary.Utility.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (DapperLibrary.Generic.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (DapperLibrary.Installation.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (PropertyBagLibrary.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (DapperLibrary.SqlServer.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (DependencyInjectionLibrary.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (SpreadsheetLibrary.PieroViano.*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
FOR %%i IN (QuestionsLibrary.PieroViano.1.0.38-*.nupkg) DO dotnet nuget push %%i --source NuGet --api-key %ApiKey% -t 1000
cd ..
