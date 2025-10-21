#!/bin/bash

# Script de inicialização da Plataforma Editora (Linux/Mac)
# Executa banco de dados, backend e frontend automaticamente

echo "🚀 Iniciando Plataforma Editora..."
echo "================================="

# Função para verificar se um comando existe
command_exists() {
    command -v "$1" >/dev/null 2>&1
}

# Verificar dependências
echo "🔍 Verificando dependências..."

missing_deps=()

if ! command_exists dotnet; then
    missing_deps+=(".NET SDK")
fi

if ! command_exists node; then
    missing_deps+=("Node.js")
fi

if [ ${#missing_deps[@]} -ne 0 ]; then
    echo "❌ Dependências não encontradas: ${missing_deps[*]}"
    echo "Por favor, instale as dependências necessárias antes de continuar."
    exit 1
fi

echo "✅ Dependências verificadas com sucesso!"

# Configurar caminhos
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
API_PATH="$SCRIPT_DIR/Plataforma.Api/Plataforma.API"
VIEW_PATH="$SCRIPT_DIR/Plataforma.View"
DB_SCRIPT="$SCRIPT_DIR/Plataforma.Api/Database/CreateDatabase.sql"

# 1. Criar banco de dados
echo ""
echo "📊 Configurando banco de dados..."

if [ -f "$DB_SCRIPT" ]; then
    echo "⚠️  Execute manualmente o script SQL:"
    echo "$DB_SCRIPT"
    echo "Pressione Enter quando o banco estiver criado..."
    read -r
    echo "✅ Banco de dados configurado!"
else
    echo "❌ Script do banco não encontrado em: $DB_SCRIPT"
fi

# 2. Restaurar pacotes e iniciar API
echo ""
echo "🔧 Configurando e iniciando API..."

if [ -d "$API_PATH" ]; then
    cd "$API_PATH" || exit
    
    echo "Restaurando pacotes NuGet..."
    dotnet restore
    
    echo "Compilando projeto..."
    dotnet build
    
    echo "Iniciando API em background..."
    dotnet run &
    API_PID=$!
    
    # Aguardar API inicializar
    echo "Aguardando API inicializar..."
    sleep 10
    
    # Testar se API está rodando
    if curl -s "http://localhost:5190" >/dev/null; then
        echo "✅ API iniciada com sucesso em http://localhost:5190"
    else
        echo "⚠️  API pode não estar respondendo ainda. Verifique http://localhost:5190"
    fi
    
    cd "$SCRIPT_DIR" || exit
else
    echo "❌ Pasta da API não encontrada: $API_PATH"
fi

# 3. Instalar dependências e iniciar Frontend
echo ""
echo "🎨 Configurando e iniciando Frontend..."

if [ -d "$VIEW_PATH" ]; then
    cd "$VIEW_PATH" || exit
    
    echo "Instalando dependências do Node.js..."
    npm install
    
    echo "Iniciando aplicação Next.js..."
    npm run dev &
    FRONTEND_PID=$!
    
    echo "✅ Frontend iniciado! Abrindo no navegador..."
    
    # Aguardar frontend inicializar
    sleep 5
    
    # Abrir no navegador (Linux/Mac)
    if command_exists xdg-open; then
        xdg-open "http://localhost:3000"
    elif command_exists open; then
        open "http://localhost:3000"
    else
        echo "Abra manualmente: http://localhost:3000"
    fi
    
    cd "$SCRIPT_DIR" || exit
else
    echo "❌ Pasta do Frontend não encontrada: $VIEW_PATH"
fi

# Resumo final
echo ""
echo "🎉 Plataforma Editora iniciada com sucesso!"
echo "================================="
echo "📊 Banco de dados: PlataformaEditoraDB (SQL Server)"
echo "🔧 API Backend: http://localhost:5190"
echo "🎨 Frontend: http://localhost:3000"
echo ""
echo "📝 Documentação da API: http://localhost:5190/swagger/index.html"
echo ""
echo "Para parar os serviços, pressione Ctrl+C"

# Função para cleanup quando script for interrompido
cleanup() {
    echo ""
    echo "🛑 Parando serviços..."
    if [ -n "$API_PID" ]; then
        kill $API_PID 2>/dev/null
    fi
    if [ -n "$FRONTEND_PID" ]; then
        kill $FRONTEND_PID 2>/dev/null
    fi
    echo "✅ Serviços parados!"
    exit 0
}

# Capturar Ctrl+C para fazer cleanup
trap cleanup INT

# Aguardar indefinidamente
echo ""
echo "Pressione Ctrl+C para parar todos os serviços..."
wait