#!/bin/bash

# Script para verificar status dos serviços da Plataforma Editora

echo "🔍 Verificando status dos serviços da Plataforma Editora..."
echo "========================================================="
echo

# Função para testar URL
test_url() {
    local url=$1
    local name=$2
    
    if command -v curl >/dev/null 2>&1; then
        if curl -s --max-time 5 "$url" >/dev/null; then
            echo "✅ $name: $url"
        else
            echo "❌ $name: $url (não respondendo)"
        fi
    else
        echo "⚠️  $name: $url (curl não disponível para teste)"
    fi
}

# Função para testar porta
test_port() {
    local port=$1
    local name=$2
    
    if command -v nc >/dev/null 2>&1; then
        if nc -z localhost "$port" 2>/dev/null; then
            echo "✅ $name: Porta $port está aberta"
        else
            echo "❌ $name: Porta $port não está acessível"
        fi
    elif command -v telnet >/dev/null 2>&1; then
        if timeout 2 telnet localhost "$port" 2>/dev/null | grep -q "Connected"; then
            echo "✅ $name: Porta $port está aberta"
        else
            echo "❌ $name: Porta $port não está acessível"
        fi
    else
        echo "⚠️  $name: Não foi possível testar a porta $port"
    fi
}

echo "🔧 Backend (API):"
test_url "http://localhost:5190" "API Principal"
test_url "http://localhost:5190/swagger/index.html" "Documentação Swagger"
test_port 5190 "API"
echo

echo "🎨 Frontend (Next.js):"
test_url "http://localhost:3000" "Aplicação Principal"
test_url "http://localhost:3000/admin" "Área Administrativa"
test_url "http://localhost:3000/responsavel" "Área do Responsável"
test_port 3000 "Frontend"
echo

echo "🗄️ Banco de Dados:"
test_port 1433 "SQL Server"
echo

echo "📊 Resumo dos Links Importantes:"
echo "================================"
echo "🌐 Aplicação: http://localhost:3000"
echo "🔧 API: http://localhost:5190"
echo "📚 Swagger: http://localhost:5190/swagger/index.html"
echo "👤 Admin: http://localhost:3000/admin"
echo "👥 Responsável: http://localhost:3000/responsavel"
echo

# Verificar processos em execução (Linux/Mac)
if command -v ps >/dev/null 2>&1; then
    echo "⚙️  Processos relacionados:"
    echo "=========================="
    
    dotnet_processes=$(ps aux | grep -v grep | grep "dotnet" | wc -l)
    node_processes=$(ps aux | grep -v grep | grep -E "(node|next)" | wc -l)
    
    echo "🔧 Processos .NET: $dotnet_processes"
    echo "🎨 Processos Node.js: $node_processes"
    echo
fi

echo "💡 Dicas:"
echo "========"
echo "• Se algum serviço não estiver respondendo, execute: ./start-platform.sh"
echo "• Para parar tudo: Ctrl+C nos terminais ou pkill -f 'dotnet|next'"
echo "• Logs: Verifique os terminais onde os serviços estão rodando"