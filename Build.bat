MSBuild.exe DapperLibraries.sln -t:restore -p:RestorePackagesConfig=true
MSBuild.exe DapperLibraries.sln -m /property:Configuration=Release
git add -A
git commit -a --allow-empty-message -m ''
git push