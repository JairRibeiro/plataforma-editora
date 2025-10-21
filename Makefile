# Makefile para Plataforma Editora
# Facilita a execução de comandos comuns

.PHONY: help start stop install build test clean setup-db

# Comando padrão
help:
	@echo "🚀 Plataforma Editora - Comandos Disponíveis"
	@echo "============================================="
	@echo ""
	@echo "📋 Comandos principais:"
	@echo "  make start     - Inicia toda a plataforma (banco + backend + frontend)"
	@echo "  make stop      - Para todos os serviços"
	@echo "  make install   - Instala todas as dependências"
	@echo "  make build     - Compila backend e frontend"
	@echo "  make test      - Executa todos os testes"
	@echo "  make clean     - Limpa arquivos temporários"
	@echo ""
	@echo "🔧 Comandos específicos:"
	@echo "  make setup-db  - Configura o banco de dados"
	@echo "  make start-api - Inicia apenas o backend"
	@echo "  make start-web - Inicia apenas o frontend"
	@echo "  make dev       - Inicia em modo desenvolvimento"
	@echo ""
	@echo "💡 Exemplo de uso:"
	@echo "  make start     # Inicia tudo automaticamente"

# Comando principal - inicia toda a plataforma
start:
	@echo "🚀 Iniciando Plataforma Editora completa..."
ifeq ($(OS),Windows_NT)
	@powershell.exe -ExecutionPolicy Bypass -File "./start-platform.ps1"
else
	@chmod +x ./start-platform.sh
	@./start-platform.sh
endif

# Instalar dependências
install:
	@echo "📦 Instalando dependências..."
	@echo "Backend (.NET):"
	@cd Plataforma.Api && dotnet restore
	@echo "Frontend (Node.js):"
	@cd Plataforma.View && npm install
	@echo "✅ Dependências instaladas!"

# Compilar projetos
build:
	@echo "🔨 Compilando projetos..."
	@echo "Backend:"
	@cd Plataforma.Api/Plataforma.API && dotnet build
	@echo "Frontend:"
	@cd Plataforma.View && npm run build
	@echo "✅ Compilação concluída!"

# Executar testes
test:
	@echo "🧪 Executando testes..."
	@cd Plataforma.Api && dotnet test
	@echo "✅ Testes concluídos!"

# Limpar arquivos temporários
clean:
	@echo "🧹 Limpando arquivos temporários..."
	@cd Plataforma.Api && dotnet clean
	@cd Plataforma.View && rm -rf .next node_modules/.cache
	@echo "✅ Limpeza concluída!"

# Configurar banco de dados
setup-db:
	@echo "📊 Configurando banco de dados..."
	@echo "Execute o script SQL em: Plataforma.Api/Database/CreateDatabase.sql"
	@echo "String de conexão padrão: Server=localhost;Database=PlataformaEditoraDB;Trusted_Connection=true"

# Iniciar apenas backend
start-api:
	@echo "🔧 Iniciando apenas o backend..."
	@cd Plataforma.Api/Plataforma.API && dotnet run

# Iniciar apenas frontend
start-web:
	@echo "🎨 Iniciando apenas o frontend..."
	@cd Plataforma.View && npm run dev

# Modo desenvolvimento (paralelo)
dev:
	@echo "⚡ Iniciando em modo desenvolvimento..."
	@make start

# Parar serviços (placeholder - específico por SO)
stop:
	@echo "🛑 Para parar os serviços, use Ctrl+C nos terminais ou feche as janelas"

# Comando de status
status:
	@echo "📊 Verificando status dos serviços..."
ifeq ($(OS),Windows_NT)
	@powershell.exe -ExecutionPolicy Bypass -File "./check-status.ps1"
else
	@chmod +x ./check-status.sh
	@./check-status.sh
endif