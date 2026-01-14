# 🚀 Guia de Configuração CI/CD

Este documento descreve como configurar e usar o pipeline de CI/CD implementado com GitHub Actions.

## 📋 Índice

1. [Workflows Implementados](#workflows-implementados)
2. [Configuração Inicial](#configuração-inicial)
3. [Secrets Necessários](#secrets-necessários)
4. [Como Usar](#como-usar)
5. [Troubleshooting](#troubleshooting)

---

## 🔄 Workflows Implementados

### 1. **CI - Build and Test** (`.github/workflows/ci.yml`)

**Quando executa:**
- Push para `main` ou `develop`
- Pull Requests para `main` ou `develop`

**O que faz:**
- ✅ Build da solução .NET
- ✅ Execução de todos os testes
- ✅ Geração de relatório de cobertura
- ✅ Análise de código (SonarCloud - opcional)
- ✅ Scan de segurança (Trivy)
- ✅ Build da imagem Docker (apenas em push)

**Artefatos:**
- Relatório de cobertura HTML
- Imagem Docker no Docker Hub

---

### 2. **CD - Deploy to Kubernetes** (`.github/workflows/cd.yml`)

**Quando executa:**
- Push para `main`
- Manual dispatch (com seleção de ambiente)

**O que faz:**
- 🚀 Deploy completo no Kubernetes
  - Cria namespace
  - Aplica secrets e configmaps
  - Deploy SQL Server
  - Deploy API com rolling update
  - Aplica HPA e Ingress
  - Verifica health checks
- 📢 Notificação de deploy (Slack - opcional)

**Ambientes:**
- `production` (padrão)
- `staging` (via workflow_dispatch)

---

### 3. **PR Checks** (`.github/workflows/pr-checks.yml`)

**Quando executa:**
- Abertura/atualização de Pull Requests

**O que faz:**
- Valida build
- Executa testes
- Verifica cobertura mínima (30%)
- Comenta no PR com resultados

---

### 4. **Release** (`.github/workflows/release.yml`)

**Quando executa:**
- Push de tag `v*.*.*` (ex: `v1.0.0`)
- Manual dispatch

**O que faz:**
- Build e push da imagem para GHCR
- Cria release no GitHub
- Tagging da imagem com versão

---

### 5. **Dependabot Auto-merge** (`.github/workflows/dependabot-auto-merge.yml`)

**Quando executa:**
- Pull Requests do Dependabot

**O que faz:**
- Valida build e testes
- Auto-merge se tudo passar

---

## ⚙️ Configuração Inicial

### Passo 1: Habilitar GitHub Actions

1. Vá para **Settings** > **Actions** no seu repositório
2. Certifique-se que **Actions** está habilitado

### Passo 2: Configurar Secrets

Vá para **Settings** > **Secrets and variables** > **Actions** e adicione:

#### Obrigatórios para Deploy:

```bash
# Kubernetes
KUBECONFIG              # Config do K8s (base64 encoded)
JWT_KEY                 # Chave JWT (min 32 chars)
DB_PASSWORD             # Senha do banco
DB_USER                 # Usuário do banco (geralmente 'sa')

# Docker Registry
DOCKER_USERNAME         # Usuário do Docker Hub
DOCKER_PASSWORD         # Token do Docker Hub
```

#### Opcionais:

```bash
# SonarCloud
SONAR_TOKEN             # Token do SonarCloud
SONAR_PROJECT_KEY       # Chave do projeto
SONAR_ORG_KEY           # Organização

# Notificações
SLACK_WEBHOOK_URL       # Webhook do Slack
```

### Passo 3: Obter KUBECONFIG

```bash
# No seu cluster Kubernetes
kubectl config view --raw | base64 -w 0

# Copie o resultado e adicione como secret KUBECONFIG
```

### Passo 4: Criar Docker Hub Token

1. Acesse Docker Hub
2. **Account Settings** > **Security** > **New Access Token**
3. Copie o token e adicione como `DOCKER_PASSWORD`

---

## 🚀 Como Usar

### CI Automático

O CI roda automaticamente quando você:
- Faz push para `main` ou `develop`
- Abre/atualiza um Pull Request

**Nada mais precisa ser feito!** 🎉

### Deploy Manual

1. Vá para **Actions** no GitHub
2. Selecione **CD - Deploy to Kubernetes**
3. Clique em **Run workflow**
4. Selecione o ambiente (`production` ou `staging`)
5. Clique em **Run workflow**

### Criar Release

#### Opção 1: Via Tag

```bash
git tag v1.0.0
git push origin v1.0.0
```

#### Opção 2: Via GitHub UI

1. Vá para **Actions** > **Release**
2. Clique em **Run workflow**
3. Informe a versão (ex: `1.0.0`)
4. Clique em **Run workflow**

---

## 📊 Monitoramento

### Ver Status dos Workflows

1. Vá para **Actions** no GitHub
2. Veja o histórico de execuções
3. Clique em uma execução para ver detalhes

### Ver Logs

- Cada job tem logs detalhados
- Clique no job para expandir
- Use o filtro de busca para encontrar erros

### Badges de Status

Adicione ao seu `README.md`:

```markdown
![CI](https://github.com/USERNAME/REPO/workflows/CI%20-%20Build%20and%20Test/badge.svg)
![CD](https://github.com/USERNAME/REPO/workflows/CD%20-%20Deploy%20to%20Kubernetes/badge.svg)
```

---

## 🔧 Customização

### Alterar Branch Padrão

Edite `.github/workflows/ci.yml` e `.github/workflows/cd.yml`:

```yaml
on:
  push:
    branches: [ main ]  # Altere aqui
```

### Alterar Registry Docker

Edite os workflows:

```yaml
env:
  IMAGE_NAME: seu-registry/api-employee
```

### Adicionar Mais Ambientes

Edite `.github/workflows/cd.yml`:

```yaml
workflow_dispatch:
  inputs:
    environment:
      options:
        - production
        - staging
        - development  # Adicione aqui
```

### Alterar Threshold de Cobertura

Edite `.github/workflows/pr-checks.yml`:

```bash
# Altere o valor abaixo
if (( $(echo "$COVERAGE < 30" | bc -l) )); then
```

---

## 🐛 Troubleshooting

### ❌ Build Falha

**Problema:** Job "Build Solution" falha

**Soluções:**
1. Verifique logs do job
2. Teste localmente: `dotnet build`
3. Verifique dependências no `.csproj`

### ❌ Testes Falham

**Problema:** Job "Run Tests" falha

**Soluções:**
1. Execute localmente: `dotnet test`
2. Verifique se todos os testes passam
3. Confirme que não há testes quebrados

### ❌ Deploy Falha

**Problema:** Job "Deploy to Kubernetes" falha

**Soluções:**
1. Verifique `KUBECONFIG` secret
2. Confirme acesso ao cluster:
   ```bash
   kubectl get nodes
   ```
3. Verifique logs do job
4. Confirme que o namespace existe

### ❌ Docker Push Falha

**Problema:** Build da imagem Docker falha

**Soluções:**
1. Verifique `DOCKER_USERNAME` e `DOCKER_PASSWORD`
2. Teste login localmente:
   ```bash
   docker login -u $DOCKER_USERNAME -p $DOCKER_PASSWORD
   ```
3. Confirme permissões no Docker Hub

### ❌ SonarCloud Não Funciona

**Problema:** Análise SonarCloud falha

**Soluções:**
1. Configure os secrets do SonarCloud
2. Ou remova o job "lint" do `ci.yml` se não usar SonarCloud

---

## 📚 Recursos Adicionais

- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [Kubernetes Documentation](https://kubernetes.io/docs/)
- [Docker Hub](https://hub.docker.com/)
- [SonarCloud](https://sonarcloud.io/)

---

## ✅ Checklist de Configuração

- [ ] GitHub Actions habilitado
- [ ] Secrets configurados
- [ ] KUBECONFIG obtido e configurado
- [ ] Docker Hub token criado
- [ ] Teste de CI executado com sucesso
- [ ] Teste de CD executado com sucesso (opcional)
- [ ] Badges adicionados ao README

---

## 🎉 Pronto!

Seu pipeline de CI/CD está configurado e pronto para uso!

**Próximos passos:**
1. Faça um push para testar o CI
2. Configure os secrets para o CD
3. Teste o deploy manual
4. Crie sua primeira release

**Dúvidas?** Consulte os logs dos workflows ou a documentação do GitHub Actions.
