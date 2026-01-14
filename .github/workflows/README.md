# GitHub Actions Workflows

Este diretório contém os workflows de CI/CD para o projeto Api-Employee.

## 📋 Workflows Disponíveis

### 1. **CI - Build and Test** (`ci.yml`)
**Trigger**: Push para `main`/`develop` ou Pull Requests

**Jobs**:
- ✅ **Build**: Compila a solução
- ✅ **Test**: Executa testes com cobertura
- ✅ **Lint**: Análise de código com SonarCloud
- ✅ **Security Scan**: Scan de vulnerabilidades com Trivy
- ✅ **Docker Build**: Build da imagem Docker (apenas em push)

**Artefatos**:
- Relatório de cobertura HTML
- Imagem Docker (push para Docker Hub em `main`)

---

### 2. **CD - Deploy to Kubernetes** (`cd.yml`)
**Trigger**: Push para `main` ou manual dispatch

**Jobs**:
- 🚀 **Deploy**: Deploy completo no Kubernetes
  - Cria namespace
  - Aplica secrets e configmaps
  - Deploy SQL Server
  - Deploy API com rolling update
  - Aplica HPA e Ingress
  - Verifica health checks
- 📢 **Notify**: Notificação de deploy (Slack)

**Ambientes**:
- `production` (padrão)
- `staging` (via workflow_dispatch)

---

### 3. **PR Checks** (`pr-checks.yml`)
**Trigger**: Pull Requests

**Validações**:
- Build da solução
- Execução de testes
- Verificação de cobertura mínima (30%)
- Comentário automático no PR

---

### 4. **Release** (`release.yml`)
**Trigger**: Push de tag `v*.*.*` ou manual dispatch

**Ações**:
- Build e push da imagem Docker para GHCR
- Criação de release no GitHub
- Tagging da imagem com versão

---

### 5. **Dependabot Auto-merge** (`dependabot-auto-merge.yml`)
**Trigger**: Pull Requests do Dependabot

**Ações**:
- Valida build e testes
- Auto-merge se tudo passar

---

## 🔐 Secrets Necessários

Configure os seguintes secrets no GitHub:

### CI/CD Básico
- `GITHUB_TOKEN` - Automático (não precisa configurar)

### Docker Registry
- `DOCKER_USERNAME` - Usuário do Docker Hub
- `DOCKER_PASSWORD` - Senha/token do Docker Hub

### Kubernetes
- `KUBECONFIG` - Config do Kubernetes (base64 encoded)
- `JWT_KEY` - Chave JWT para secrets
- `DB_PASSWORD` - Senha do banco de dados
- `DB_USER` - Usuário do banco de dados

### SonarCloud (Opcional)
- `SONAR_TOKEN` - Token do SonarCloud
- `SONAR_PROJECT_KEY` - Chave do projeto
- `SONAR_ORG_KEY` - Organização do SonarCloud

### Notificações (Opcional)
- `SLACK_WEBHOOK_URL` - Webhook do Slack para notificações

---

## 🚀 Como Usar

### 1. Configurar Secrets

```bash
# No GitHub: Settings > Secrets and variables > Actions
# Adicione todos os secrets listados acima
```

### 2. CI Automático

O CI roda automaticamente em:
- Push para `main` ou `develop`
- Pull Requests

### 3. Deploy Manual

```bash
# Via GitHub UI:
# Actions > CD - Deploy to Kubernetes > Run workflow
# Selecione o ambiente (production/staging)
```

### 4. Criar Release

```bash
# Criar tag
git tag v1.0.0
git push origin v1.0.0

# Ou via GitHub UI:
# Actions > Release > Run workflow
# Informe a versão (ex: 1.0.0)
```

---

## 📊 Status Badges

Adicione ao README.md:

```markdown
![CI](https://github.com/USERNAME/REPO/workflows/CI%20-%20Build%20and%20Test/badge.svg)
![CD](https://github.com/USERNAME/REPO/workflows/CD%20-%20Deploy%20to%20Kubernetes/badge.svg)
```

---

## 🔧 Customização

### Alterar Branch Padrão

Edite os workflows e altere:
```yaml
on:
  push:
    branches: [ main ]  # Altere aqui
```

### Alterar Registry Docker

Edite `ci.yml` e `cd.yml`:
```yaml
env:
  IMAGE_NAME: seu-registry/api-employee
```

### Adicionar Mais Ambientes

Edite `cd.yml`:
```yaml
workflow_dispatch:
  inputs:
    environment:
      options:
        - production
        - staging
        - development  # Adicione aqui
```

---

## 📝 Notas

- **Caching**: Docker builds usam GitHub Actions cache
- **Matrix Builds**: Pode ser adicionado para múltiplas versões do .NET
- **Paralelização**: Jobs rodam em paralelo quando possível
- **Fail Fast**: Build falha rapidamente em caso de erro

---

## 🐛 Troubleshooting

### Build falha
- Verifique logs do job "Build Solution"
- Confirme que todas as dependências estão corretas

### Testes falham
- Verifique logs do job "Run Tests"
- Confirme que não há testes quebrados localmente

### Deploy falha
- Verifique `KUBECONFIG` secret
- Confirme acesso ao cluster Kubernetes
- Verifique logs do job "Deploy to Kubernetes"

### Docker push falha
- Verifique `DOCKER_USERNAME` e `DOCKER_PASSWORD`
- Confirme permissões no Docker Hub

---

## 📚 Referências

- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [Docker Build Push Action](https://github.com/docker/build-push-action)
- [Kubernetes Setup](https://kubernetes.io/docs/setup/)
- [SonarCloud](https://sonarcloud.io/)
