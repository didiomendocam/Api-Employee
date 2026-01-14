#!/bin/bash
# Script Bash para gerar relatório de cobertura de código
# Uso: ./generate-coverage-report.sh

echo "Executando testes com cobertura de código..."

# Executar testes com cobertura
dotnet test --collect:"XPlat Code Coverage" --results-directory:./TestResults

echo ""
echo "Gerando relatório HTML..."

# Instalar ReportGenerator globalmente se não estiver instalado
if ! dotnet tool list -g | grep -q "reportgenerator"; then
    echo "Instalando ReportGenerator..."
    dotnet tool install -g dotnet-reportgenerator-globaltool
fi

# Gerar relatório HTML
COVERAGE_FILE=$(find ./TestResults -name "coverage.cobertura.xml" | head -n 1)

if [ -n "$COVERAGE_FILE" ]; then
    reportgenerator \
        -reports:"$COVERAGE_FILE" \
        -targetdir:"./TestResults/CoverageReport" \
        -reporttypes:"Html;Badges;JsonSummary" \
        -classfilters:"-*.Tests.*;-*.Test.*"
    
    echo ""
    echo "Relatório gerado em: ./TestResults/CoverageReport/index.html"
    echo "Abra o arquivo no navegador para visualizar a cobertura!"
else
    echo "Arquivo de cobertura não encontrado!"
fi
