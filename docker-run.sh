#!/bin/bash

# Script para facilitar o uso do Docker com a API de Vendas
# Uso: ./docker-run.sh [comando]

set -e

# Cores para output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Porta da aplicação
API_PORT=5001

# Função para imprimir mensagens coloridas
print_message() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

print_header() {
    echo -e "${BLUE}================================${NC}"
    echo -e "${BLUE}  API de Vendas - Docker Setup  ${NC}"
    echo -e "${BLUE}================================${NC}"
}

# Função para mostrar ajuda
show_help() {
    print_header
    echo ""
    echo "Comandos disponíveis:"
    echo "  build     - Construir a imagem Docker"
    echo "  run       - Executar a aplicação (desenvolvimento)"
    echo "  run-prod  - Executar a aplicação (produção com PostgreSQL)"
    echo "  stop      - Parar todos os containers"
    echo "  clean     - Limpar containers e imagens"
    echo "  logs      - Mostrar logs da aplicação"
    echo "  test      - Testar a API"
    echo "  help      - Mostrar esta ajuda"
    echo ""
    echo "Exemplos:"
    echo "  ./docker-run.sh build"
    echo "  ./docker-run.sh run"
    echo "  ./docker-run.sh test"
}

# Função para construir a imagem
build_image() {
    print_message "Construindo imagem Docker..."
    docker-compose build
    print_message "Imagem construída com sucesso!"
}

# Função para executar em desenvolvimento
run_dev() {
    print_message "Executando aplicação em modo desenvolvimento..."
    docker-compose up -d sales-api
    print_message "Aplicação iniciada! Acesse: http://localhost:${API_PORT}"
    print_message "Swagger UI: http://localhost:${API_PORT}/swagger"
}

# Função para executar em produção
run_prod() {
    print_message "Executando aplicação em modo produção..."
    docker-compose --profile production up -d
    print_message "Aplicação iniciada! Acesse: http://localhost:${API_PORT}"
    print_message "PostgreSQL disponível na porta 5432"
}

# Função para parar containers
stop_containers() {
    print_message "Parando containers..."
    docker-compose down
    print_message "Containers parados!"
}

# Função para limpar
clean_docker() {
    print_warning "Limpando containers e imagens..."
    docker-compose down --rmi all --volumes --remove-orphans
    print_message "Limpeza concluída!"
}

# Função para mostrar logs
show_logs() {
    print_message "Mostrando logs da aplicação..."
    docker-compose logs -f sales-api
}

# Função para testar a API
test_api() {
    print_message "Testando a API..."

    # Aguardar um pouco para a aplicação inicializar
    sleep 5

    # Testar health check
    if curl -s http://localhost:${API_PORT}/health > /dev/null; then
        print_message "✅ Health check OK"
    else
        print_error "❌ Health check falhou"
        return 1
    fi

    # Testar endpoint de vendas
    if curl -s http://localhost:${API_PORT}/api/sales > /dev/null; then
        print_message "✅ Endpoint de vendas OK"
    else
        print_error "❌ Endpoint de vendas falhou"
        return 1
    fi

    # Testar Swagger
    if curl -s http://localhost:${API_PORT}/swagger > /dev/null; then
        print_message "✅ Swagger UI OK"
    else
        print_error "❌ Swagger UI falhou"
        return 1
    fi

    print_message "🎉 Todos os testes passaram!"
    echo ""
    print_message "Endpoints disponíveis:"
    echo "  - API: http://localhost:${API_PORT}"
    echo "  - Swagger: http://localhost:${API_PORT}/swagger"
    echo "  - Health: http://localhost:${API_PORT}/health"
}

# Verificar se Docker está instalado
check_docker() {
    if ! command -v docker &> /dev/null; then
        print_error "Docker não está instalado!"
        exit 1
    fi

    if ! command -v docker-compose &> /dev/null; then
        print_error "Docker Compose não está instalado!"
        exit 1
    fi
}

# Função principal
main() {
    check_docker

    case "${1:-help}" in
        build)
            build_image
            ;;
        run)
            run_dev
            ;;
        run-prod)
            run_prod
            ;;
        stop)
            stop_containers
            ;;
        clean)
            clean_docker
            ;;
        logs)
            show_logs
            ;;
        test)
            test_api
            ;;
        help|*)
            show_help
            ;;
    esac
}

# Executar função principal
main "$@"
