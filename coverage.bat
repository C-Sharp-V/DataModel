@echo off

setlocal

call "%~dp0..\..\Certification\set_tokens.bat"

set PROJECTNAME=DataModel
set TOKEN=%CSHARPV_DATAMODEL_CODECOV_TOKEN%
set TESTPROJECTNAME=%PROJECTNAME%.Test
set PLATFORM=x64
set CONFIGURATION=Debug
set FRAMEWORK=net10.0
set RESULTFILENAME=Coverage-%PROJECTNAME%.xml
set RESULTFILEPATH="%~dp0Test\%TESTPROJECTNAME%\bin\%PLATFORM%\%CONFIGURATION%\%FRAMEWORK%\%RESULTFILENAME%"

set REPORTGENERATOR_VERSION=5.4.1
set REPORTGENERATOR=ReportGenerator.%REPORTGENERATOR_VERSION%
set REPORTGENERATOR_EXE=".\packages\%REPORTGENERATOR%\tools\net8.0\ReportGenerator.exe"

nuget install ReportGenerator -Version %REPORTGENERATOR_VERSION% -OutputDirectory packages
dotnet tool install -g dotnet-stryker --version 4.16.0

if '%TOKEN%' == '' goto error_console1
if not exist %REPORTGENERATOR_EXE% goto error_console2

if exist ".\Test\%TESTPROJECTNAME%\publish" rd /S /Q ".\Test\%TESTPROJECTNAME%\publish"

dotnet build ./Test/%TESTPROJECTNAME% /p:Platform=%PLATFORM% -c %CONFIGURATION% -f %FRAMEWORK%

if exist .\Test\%TESTPROJECTNAME%\*.log del .\Test\%TESTPROJECTNAME%\*.log
if exist %RESULTFILEPATH% del %RESULTFILEPATH%

dotnet test --output Detailed --coverage --coverage-output-format cobertura --coverage-output %RESULTFILEPATH%

if not exist %RESULTFILEPATH% goto end
%REPORTGENERATOR_EXE% -reports:%RESULTFILEPATH% -targetdir:.\CoverageReports -reporttypes:Html;TextSummary "-assemblyfilters:+CSharpV.%PROJECTNAME%;+CSharpV.%PROJECTNAME%.Models" "-filefilters:-*.g.cs"

rem The test project references both projects of the package, so each one is mutated in turn.
dotnet stryker --project "%PROJECTNAME%.csproj" --test-project ".\Test\%TESTPROJECTNAME%\%TESTPROJECTNAME%.csproj" --config-file ".\Test\%TESTPROJECTNAME%\stryker-config.json" --configuration:%CONFIGURATION% --output ".\Test\%TESTPROJECTNAME%" --reporter "html" --reporter "progress" --reporter "json"
if exist .\Test\%TESTPROJECTNAME%\.gitignore del .\Test\%TESTPROJECTNAME%\.gitignore
dotnet stryker --project "%PROJECTNAME%.Models.csproj" --test-project ".\Test\%TESTPROJECTNAME%\%TESTPROJECTNAME%.csproj" --config-file ".\Test\%TESTPROJECTNAME%\stryker-config.json" --configuration:%CONFIGURATION% --output ".\Test\%TESTPROJECTNAME%\Models" --reporter "html" --reporter "progress" --reporter "json"
if exist .\Test\%TESTPROJECTNAME%\Models\.gitignore del .\Test\%TESTPROJECTNAME%\Models\.gitignore

echo Coverage:
if exist .\CoverageReports\Summary.txt findstr /C:"coverage: " .\CoverageReports\Summary.txt
echo Mutation Score:
rem The score of each project is printed once all runs are over, since the output of the runs is too long to find them. Errors and ignored mutants are not part of the score.
powershell -NoProfile -Command "foreach ($Name in '\','\Models\') { $Path = '.\Test\DataModel.Test' + $Name + 'reports\mutation-report.json'; if (-not (Test-Path $Path)) { Write-Host ($Name + ': no mutation report'); continue }; $Count = @{}; foreach ($File in (Get-Content -Raw $Path | ConvertFrom-Json).files.PSObject.Properties) { foreach ($Mutant in $File.Value.mutants) { $Count[$Mutant.status] = 1 + $Count[$Mutant.status] } }; $Detected = [int]$Count['Killed'] + [int]$Count['Timeout']; $Total = $Detected + [int]$Count['Survived'] + [int]$Count['NoCoverage']; $Score = if ($Total -gt 0) { (100 * $Detected / $Total).ToString('F2') + '%%' } else { 'n/a' }; Write-Host ('  {0} ({1} killed, {2} timeout, {3} survived, {4} no coverage)' -f $Score, [int]$Count['Killed'], [int]$Count['Timeout'], [int]$Count['Survived'], [int]$Count['NoCoverage']) }"

goto end

:error_console1
echo ERROR: CodeCov token not set.
goto end

:error_console2
echo ERROR: ReportGenerator not found.
goto end

:error_not_built
echo ERROR: %TESTPROJECTNAME%.dll not built.
goto end

:end
if exist *.log del *.log
if exist *Result*.xml del *Result*.xml
