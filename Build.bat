IF NOT DEFINED Configuration SET Configuration=Release
MSBuild.exe DapperLibraries.sln -t:clean
MSBuild.exe DapperLibraries.sln -t:restore -p:RestorePackagesConfig=true
MSBuild.exe DapperLibraries.sln -m /property:Configuration=%Configuration%
git add -A
git commit -a --allow-empty-message -m ''
git push