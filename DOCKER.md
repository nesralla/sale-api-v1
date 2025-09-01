# 🐳 Docker Setup - API de Vendas

Este documento explica como executar a API de Vendas usando Docker.

## 📋 Pré-requisitos

- Docker Desktop instalado
- Docker Compose instalado
- Pelo menos 2GB de RAM disponível

## 🚀 Execução Rápida

### Usando o script automatizado (Recomendado)

```bash
# Construir a imagem
./docker-run.sh build

# Executar em desenvolvimento (banco em memória)
./docker-run.sh run

# Testar a API
./docker-run.sh test

# Parar a aplicação
./docker-run.sh stop
```

### Usando Docker Compose diretamente

```bash
# Construir e executar
docker-compose up --build

# Executar em background
docker-compose up -d

# Parar
docker-compose down
```

## 🔧 Configurações

### Modo Desenvolvimento (Padrão)
- **Banco de dados**: In-memory (SQLite)
- **Porta**: 5000
- **URL**: http://localhost:5000
- **Swagger**: http://localhost:5000/swagger

### Modo Produção
```bash
# Executar com PostgreSQL
./docker-run.sh run-prod
```

**Configurações de Produção:**
- **Banco de dados**: PostgreSQL 15
- **Porta API**: 5000
- **Porta PostgreSQL**: 5432
- **Credenciais PostgreSQL**:
  - Database: `salesdb`
  - Username: `salesuser`
  - Password: `salespass`

## 📁 Estrutura dos Arquivos Docker

```
├── Dockerfile              # Configuração da imagem
├── docker-compose.yml      # Orquestração dos serviços
├── .dockerignore          # Arquivos ignorados no build
├── docker-run.sh          # Script de automação
└── DOCKER.md              # Esta documentação
```

## 🛠️ Comandos Disponíveis

### Script `docker-run.sh`

| Comando | Descrição |
|---------|-----------|
| `build` | Construir a imagem Docker |
| `run` | Executar em desenvolvimento |
| `run-prod` | Executar em produção com PostgreSQL |
| `stop` | Parar todos os containers |
| `clean` | Limpar containers e imagens |
| `logs` | Mostrar logs da aplicação |
| `test` | Testar a API |
| `help` | Mostrar ajuda |

### Docker Compose

| Comando | Descrição |
|---------|-----------|
| `docker-compose up` | Executar todos os serviços |
| `docker-compose up -d` | Executar em background |
| `docker-compose down` | Parar todos os serviços |
| `docker-compose logs` | Mostrar logs |
| `docker-compose build` | Reconstruir imagens |

## 🔍 Verificação

### Health Check
```bash
curl http://localhost:5000/health
```

### Teste da API
```bash
# Listar vendas
curl http://localhost:5000/api/sales

# Resumo das vendas
curl http://localhost:5000/api/sales/summary
```

### Swagger UI
Acesse: http://localhost:5000/swagger

## 🐛 Troubleshooting

### Problema: Porta 5000 já está em uso
```bash
# Verificar o que está usando a porta
lsof -i :5000

# Parar o processo ou usar outra porta
# Editar docker-compose.yml e alterar a porta
```

### Problema: Erro de permissão no script
```bash
chmod +x docker-run.sh
```

### Problema: Container não inicia
```bash
# Verificar logs
docker-compose logs sales-api

# Reconstruir imagem
docker-compose build --no-cache
```

### Problema: Banco de dados não conecta (produção)
```bash
# Verificar se PostgreSQL está rodando
docker-compose ps

# Verificar logs do PostgreSQL
docker-compose logs postgres
```

## 🔒 Segurança

### Variáveis de Ambiente
Para produção, configure as seguintes variáveis de ambiente:

```bash
# PostgreSQL
POSTGRES_PASSWORD=sua_senha_segura
POSTGRES_USER=seu_usuario
POSTGRES_DB=seu_banco

# API
ASPNETCORE_ENVIRONMENT=Production
```

### Volumes
- **Logs**: `./logs:/app/logs`
- **PostgreSQL**: `postgres_data:/var/lib/postgresql/data`

## 📊 Monitoramento

### Health Check
A aplicação inclui health checks automáticos:
- **Intervalo**: 30 segundos
- **Timeout**: 10 segundos
- **Retries**: 3 tentativas

### Logs
```bash
# Logs em tempo real
docker-compose logs -f sales-api

# Logs específicos
docker logs sales-api
```

## 🧹 Limpeza

### Limpar tudo
```bash
./docker-run.sh clean
```

### Limpar apenas containers
```bash
docker-compose down
```

### Limpar imagens não utilizadas
```bash
docker image prune -a
```

## 📝 Notas Importantes

1. **Banco em Memória**: No modo desenvolvimento, os dados são perdidos quando o container é parado
2. **PostgreSQL**: No modo produção, os dados são persistidos em volume Docker
3. **Performance**: A primeira execução pode demorar devido ao download das imagens
4. **Recursos**: Recomenda-se pelo menos 2GB de RAM para execução confortável

## 🤝 Contribuição

Para contribuir com melhorias no Docker:

1. Teste as mudanças localmente
2. Atualize a documentação
3. Verifique se todos os comandos funcionam
4. Teste em diferentes ambientes (Linux, macOS, Windows)

---

**🎉 Agora você pode executar a API de Vendas com Docker!**
