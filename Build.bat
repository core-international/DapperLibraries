del Packages\DapperLibrary.PieroViano.*
rmdir /s /q %userprofile%\.nuget\Packages\DapperLibrary.PieroViano
del Packages\LoggerLibrary.PieroViano.*
rmdir /s /q %userprofile%\.nuget\Packages\LoggerLibrary.PieroViano
del Packages\SerilogLibrary.PieroViano.*
rmdir /s /q %userprofile%\.nuget\Packages\SerilogLibrary.PieroViano
del Packages\DapperLibrary.SqlServer.PieroViano.*
rmdir /s /q %userprofile%\.nuget\Packages\DapperLibrary.SqlServer.PieroViano
del Packages\DapperLibrary.OleDb.PieroViano.*
rmdir /s /q %userprofile%\.nuget\Packages\DapperLibrary.OleDb.PieroViano
del Packages\DapperLibrary.OleDb.PieroViano.*
rmdir /s /q %userprofile%\.nuget\Packages\DapperLibrary.Generic.PieroViano
del Packages\DapperLibrary.Generic.PieroViano.*
rmdir /s /q %userprofile%\.nuget\Packages\DependencyInjectionLibrary.PieroViano
del Packages\DependencyInjectionLibrary.PieroViano.*
rmdir /s /q %userprofile%\.nuget\Packages\PropertyBagLibrary.PieroViano
del Packages\PropertyBagLibrary.PieroViano.*
rmdir /s /q %userprofile%\.nuget\Packages\SpreadsheetLibrary.PieroViano
del Packages\SpreadsheetLibrary.PieroViano.*
nuget.exe restore DapperLibraries.sln
MSBuild.exe DapperLibraries.sln /property:Configuration=Release
cd NuSpecs.Debug
nuget pack -OutputDirectory ..\Packages LoggerLibrary.nuspec
nuget pack -OutputDirectory ..\Packages SerilogLibrary.nuspec
nuget pack -OutputDirectory ..\Packages DapperLibrary.nuspec
nuget pack -OutputDirectory ..\Packages DapperLibrary.SqlServer.nuspec
nuget pack -OutputDirectory ..\Packages DapperLibrary.OleDb.nuspec
nuget pack -OutputDirectory ..\Packages DapperLibrary.Generic.nuspec
nuget pack -OutputDirectory ..\Packages DependencyInjectionLibrary.nuspec
nuget pack -OutputDirectory ..\Packages PropertyBagLibrary.nuspec
nuget pack -OutputDirectory ..\Packages SpreadsheetLibrary.nuspec
cd ..
git add -A
git commit -a --allow-empty-message -m ''
git push