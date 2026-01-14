# Script PowerShell para gerar relatório de cobertura de código
# Uso: .\generate-coverage-report.ps1

Write-Host "Executando testes com cobertura de código..." -ForegroundColor Green

# Executar testes com cobertura
dotnet test --collect:"XPlat Code Coverage" --results-directory:./TestResults

Write-Host "`nGerando relatório HTML..." -ForegroundColor Green

# Instalar ReportGenerator globalmente se não estiver instalado
$reportGenInstalled = dotnet tool list -g | Select-String "reportgenerator"
if (-not $reportGenInstalled) {
    Write-Host "Instalando ReportGenerator..." -ForegroundColor Yellow
    dotnet tool install -g dotnet-reportgenerator-globaltool
}

# Gerar relatório HTML
$coverageFile = Get-ChildItem -Path "./TestResults" -Filter "coverage.cobertura.xml" -Recurse | Select-Object -First 1

if ($coverageFile) {
    reportgenerator `
        -reports:"$($coverageFile.FullName)" `
        -targetdir:"./TestResults/CoverageReport" `
        -reporttypes:"Html;Badges;JsonSummary" `
        -classfilters:"-*.Tests.*;-*.Test.*"
    
    Write-Host "`nRelatório gerado em: ./TestResults/CoverageReport/index.html" -ForegroundColor Green
    Write-Host "Abra o arquivo no navegador para visualizar a cobertura!" -ForegroundColor Cyan
} else {
    Write-Host "Arquivo de cobertura não encontrado!" -ForegroundColor Red
}
