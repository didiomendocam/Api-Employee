# Kubernetes Deployment Guide

Este diretório contém os manifestos Kubernetes para deploy da aplicação seguindo arquitetura hexagonal escalável.

## 📋 Pré-requisitos

- Kubernetes cluster (minikube, kind, ou cloud provider)
- kubectl configurado
- Docker para build das imagens
- (Opcional) Ingress Controller (NGINX) instalado

## 🚀 Deploy

### 1. Build da Imagem Docker

```bash
# Build da imagem
docker build -t api-employee:latest -f Api/Dockerfile .

# Tag para registry (se necessário)
docker tag api-employee:latest your-registry/api-employee:latest
docker push your-registry/api-employee:latest
```

### 2. Aplicar Configurações Kubernetes

```bash
# Criar namespace
kubectl apply -f k8s/namespace.yaml

# Aplicar secrets (IMPORTANTE: Altere os valores em produção!)
kubectl apply -f k8s/secret.yaml

# Aplicar ConfigMap
kubectl apply -f k8s/configmap.yaml

# Deploy SQL Server
kubectl apply -f k8s/sqlserver-deployment.yaml

# Aguardar SQL Server estar pronto
kubectl wait --for=condition=ready pod -l app=sqlserver -n api-employee --timeout=300s

# Deploy API
kubectl apply -f k8s/api-deployment.yaml

# Aplicar HPA (Auto-scaling)
kubectl apply -f k8s/hpa.yaml

# Aplicar Ingress (se tiver Ingress Controller)
kubectl apply -f k8s/ingress.yaml
```

### 3. Verificar Status

```bash
# Ver pods
kubectl get pods -n api-employee

# Ver serviços
kubectl get svc -n api-employee

# Ver deployments
kubectl get deployments -n api-employee

# Ver HPA
kubectl get hpa -n api-employee

# Logs da API
kubectl logs -f deployment/api-employee -n api-employee
```

## 🔧 Configurações

### Load Balancing

- **Service Type**: ClusterIP com sessionAffinity para sticky sessions
- **LoadBalancer**: Service externo para acesso público
- **Ingress**: NGINX com hash-based load balancing

### Retry e Fallback

- **Polly Policies**: Implementadas na camada Infrastructure
- **HTTP Retry**: 3 tentativas com backoff exponencial
- **Circuit Breaker**: Abre após 5 falhas consecutivas
- **Fallback**: Resposta padrão quando todos os retries falham
- **Database Retry**: 3 tentativas para erros transientes do SQL Server

### Health Checks

- **Liveness**: `/health/live` - Verifica se o pod está vivo
- **Readiness**: `/health/ready` - Verifica se está pronto para receber tráfego
- **Startup**: `/health` - Verifica durante inicialização

### Auto-scaling (HPA)

- **Min Replicas**: 3
- **Max Replicas**: 10
- **CPU Target**: 70%
- **Memory Target**: 80%
- **Scale Up**: Agressivo (100% ou +2 pods)
- **Scale Down**: Conservador (50% a cada 5 minutos)

## 📊 Monitoramento

### Health Check Endpoints

```bash
# Health completo
curl http://localhost:8080/health

# Liveness
curl http://localhost:8080/health/live

# Readiness
curl http://localhost:8080/health/ready
```

### Port Forward para Teste Local

```bash
# Port forward do service
kubectl port-forward -n api-employee svc/api-employee-service 8080:80

# Acessar API
curl http://localhost:8080/health
```

## 🔐 Segurança

### Secrets

⚠️ **IMPORTANTE**: Os secrets no arquivo `secret.yaml` são apenas para desenvolvimento!

Para produção:
1. Use **Sealed Secrets** (https://github.com/bitnami-labs/sealed-secrets)
2. Use **External Secrets Operator** (https://external-secrets.io/)
3. Use serviços gerenciados (Azure Key Vault, AWS Secrets Manager, etc.)

### TLS/SSL

Descomente e configure a seção TLS no `ingress.yaml` para HTTPS em produção.

## 🧹 Limpeza

```bash
# Deletar todos os recursos
kubectl delete namespace api-employee

# Ou deletar recursos individuais
kubectl delete -f k8s/
```

## 📝 Arquitetura

A implementação segue **Arquitetura Hexagonal**:

- **Domain**: Regras de negócio puras
- **Application**: Casos de uso (CQRS com MediatR)
- **Infrastructure**: 
  - Repositórios com retry policies
  - HTTP clients com circuit breaker
  - Health checks
- **Api**: Controllers e configuração

### Resilience Patterns

1. **Retry Policy**: Tentativas automáticas com backoff exponencial
2. **Circuit Breaker**: Proteção contra cascata de falhas
3. **Fallback**: Resposta padrão quando serviços estão indisponíveis
4. **Health Checks**: Kubernetes usa para gerenciar pods
5. **HPA**: Auto-scaling baseado em métricas

## 🔄 Atualizações

### Rolling Update

```bash
# Atualizar imagem
kubectl set image deployment/api-employee api=api-employee:v2 -n api-employee

# Verificar rollout
kubectl rollout status deployment/api-employee -n api-employee

# Rollback se necessário
kubectl rollout undo deployment/api-employee -n api-employee
```

## 📚 Referências

- [Kubernetes Documentation](https://kubernetes.io/docs/)
- [Polly Documentation](https://github.com/App-vNext/Polly)
- [NGINX Ingress Controller](https://kubernetes.github.io/ingress-nginx/)
- [Horizontal Pod Autoscaler](https://kubernetes.io/docs/tasks/run-application/horizontal-pod-autoscale/)
