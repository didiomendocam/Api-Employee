# 📊 Métricas de Testes e Cobertura de Código

Este documento descreve as ferramentas e métodos para coletar métricas de testes e cobertura de código no projeto.

## 🛠️ Ferramentas Disponíveis

### 1. **Coverlet** (Já Configurado)
- ✅ Já incluído no projeto
- Gera relatórios em múltiplos formatos (OpenCover, Cobertura, JSON, LCOV)
- Integração nativa com `dotnet test`

### 2. **ReportGenerator**
- Gera relatórios HTML visualmente ricos
- Suporta badges e sumários JSON
- Facilita visualização da cobertura

### 3. **SonarQube**
- Análise completa de qualidade de código
- Métricas de cobertura, duplicação, complexidade
- Integração com CI/CD

### 4. **dotnet-coverage** (Microsoft)
- Ferramenta oficial da Microsoft
- Suporta múltiplos formatos de saída

---

## 🚀 Como Usar

### Opção 1: Executar Testes com Cobertura Básica

```bash
# Executar testes e coletar cobertura
dotnet test --collect:"XPlat Code Coverage"

# Com formato específico
dotnet test --collect:"XPlat Code Coverage" -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=cobertura
```

### Opção 2: Gerar Relatório HTML Completo

**Windows (PowerShell):**
```powershell
cd Tests
.\generate-coverage-report.ps1
```

**Linux/Mac (Bash):**
```bash
cd Tests
chmod +x generate-coverage-report.sh
./generate-coverage-report.sh
```

**Manual:**
```bash
# 1. Executar testes
dotnet test --collect:"XPlat Code Coverage" --results-directory:./TestResults

# 2. Instalar ReportGenerator (se necessário)
dotnet tool install -g dotnet-reportgenerator-globaltool

# 3. Gerar relatório HTML
reportgenerator \
  -reports:"./TestResults/**/coverage.cobertura.xml" \
  -targetdir:"./TestResults/CoverageReport" \
  -reporttypes:"Html;Badges;JsonSummary"
```

### Opção 3: Integração com SonarQube

**Pré-requisitos:**
- SonarQube Server instalado e rodando
- SonarScanner instalado

**Passos:**

1. **Iniciar análise SonarQube:**
```bash
# Windows
sonar-scanner.bat

# Linux/Mac
sonar-scanner
```

2. **Ou usar dotnet-sonarscanner:**
```bash
# Instalar ferramenta
dotnet tool install --global dotnet-sonarscanner

# Iniciar análise
dotnet sonarscanner begin /k:"api-employee" /d:sonar.host.url="http://localhost:9000"

# Build e testes
dotnet build
dotnet test --collect:"XPlat Code Coverage"

# Finalizar análise
dotnet sonarscanner end
```

---

## 📈 Métricas Coletadas

### Cobertura de Código
- **Line Coverage**: Percentual de linhas cobertas
- **Branch Coverage**: Percentual de branches cobertos
- **Method Coverage**: Percentual de métodos cobertos
- **Class Coverage**: Percentual de classes cobertas

### Qualidade de Código (SonarQube)
- **Code Smells**: Problemas de manutenibilidade
- **Bugs**: Erros potenciais
- **Vulnerabilities**: Problemas de segurança
- **Duplicação**: Código duplicado
- **Complexidade Ciclomática**: Complexidade do código
- **Debt**: Dívida técnica

### Métricas de Testes
- **Total de Testes**: Quantidade total
- **Testes Passando**: Quantidade de sucessos
- **Testes Falhando**: Quantidade de falhas
- **Tempo de Execução**: Duração dos testes

---

## 📊 Visualizar Relatórios

### Relatório HTML (ReportGenerator)
Após executar o script de geração:
```
Tests/TestResults/CoverageReport/index.html
```

Abra no navegador para ver:
- Cobertura por classe/método
- Linhas cobertas/não cobertas
- Gráficos e estatísticas
- Badges de cobertura

### SonarQube Dashboard
Acesse o dashboard do SonarQube:
```
http://localhost:9000/dashboard?id=api-employee
```

---

## 🔧 Configuração Avançada

### Excluir Arquivos da Cobertura

Edite `Tests.csproj`:
```xml
<PropertyGroup>
  <Exclude>[*.Tests]*,[*.Test]*</Exclude>
  <ExcludeByAttribute>Obsolete,GeneratedCodeAttribute</ExcludeByAttribute>
</PropertyGroup>
```

### Mínimo de Cobertura

Configure no `Tests.csproj`:
```xml
<PropertyGroup>
  <Threshold>80</Threshold>
  <ThresholdType>line</ThresholdType>
  <ThresholdStat>total</ThresholdStat>
</PropertyGroup>
```

### Integração com CI/CD

**GitHub Actions:**
```yaml
- name: Run tests with coverage
  run: dotnet test --collect:"XPlat Code Coverage"

- name: Upload coverage to Codecov
  uses: codecov/codecov-action@v3
  with:
    files: ./Tests/TestResults/**/coverage.cobertura.xml
```

**Azure DevOps:**
```yaml
- task: DotNetCoreCLI@2
  inputs:
    command: 'test'
    arguments: '--collect:"XPlat Code Coverage"'
```

---

## 📝 Formato dos Relatórios

O projeto está configurado para gerar múltiplos formatos:

1. **OpenCover** (`coverage.opencover.xml`)
   - Para SonarQube
   - Análise detalhada

2. **Cobertura** (`coverage.cobertura.xml`)
   - Padrão .NET
   - Compatível com várias ferramentas

3. **JSON** (`coverage.json`)
   - Para processamento programático
   - Integração com outras ferramentas

4. **LCOV** (`coverage.lcov`)
   - Para ferramentas JavaScript/TypeScript
   - Compatível com VS Code extensions

---

## 🎯 Metas de Cobertura Recomendadas

| Tipo | Meta Mínima | Meta Ideal |
|------|-------------|------------|
| **Cobertura de Linhas** | 70% | 85%+ |
| **Cobertura de Branches** | 60% | 80%+ |
| **Cobertura de Métodos** | 75% | 90%+ |
| **Cobertura de Classes** | 80% | 95%+ |

---

## 🔍 Troubleshooting

### Problema: Cobertura não está sendo coletada
**Solução:** Verifique se `coverlet.collector` está instalado:
```bash
dotnet add Tests/Tests.csproj package coverlet.collector
```

### Problema: Relatório HTML não é gerado
**Solução:** Instale o ReportGenerator:
```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

### Problema: SonarQube não encontra arquivos de cobertura
**Solução:** Verifique o caminho em `.sonarqube/sonar-project.properties`:
```properties
sonar.cs.opencover.reportsPaths=Tests/TestResults/**/coverage.opencover.xml
```

---

## 📚 Referências

- [Coverlet Documentation](https://github.com/coverlet-coverage/coverlet)
- [ReportGenerator](https://github.com/danielpalme/ReportGenerator)
- [SonarQube .NET](https://docs.sonarqube.org/latest/analysis/languages/csharp/)
- [dotnet-coverage](https://github.com/microsoft/vstest-docs/blob/main/docs/analyze.md)

---

## ✅ Status Atual

- ✅ Coverlet configurado
- ✅ Múltiplos formatos de saída
- ✅ Scripts de geração de relatórios
- ✅ Configuração SonarQube pronta
- ✅ 83 testes implementados
- ✅ 100% dos testes passando
