# ⚡ Guia de Início Rápido - Plataforma Editora

Este guia te ajudará a executar a plataforma completa em menos de 5 minutos!

## 🎯 TL;DR - Comando Único

```bash
# Windows
.\start-platform.bat

# Linux/Mac
chmod +x start-platform.sh && ./start-platform.sh

# Ou usando Make (qualquer SO)
make start
```

**Pronto! ✅** A plataforma estará rodando em:
- **Frontend**: http://localhost:3000
- **Backend**: http://localhost:5190
- **API Docs**: http://localhost:5190/swagger/index.html

## 📋 Pré-requisitos (5 min)

### ⚡ **Opção Mais Simples (Windows)**
1. **Visual Studio Community** (gratuito): https://visualstudio.microsoft.com/
   - ✅ Já inclui .NET SDK e SQL Server LocalDB
2. **Node.js**: https://nodejs.org/ (versão LTS)

### 🛠️ **Instalação Manual**

#### 1. .NET SDK
- **Windows**: https://dotnet.microsoft.com/download
- **Mac/Linux**: Seguir instruções do site oficial

#### 2. Node.js  
- **Qualquer SO**: https://nodejs.org/ (versão LTS)

#### 3. SQL Server
- **Windows**: SQL Server Express ou LocalDB
- **Download**: https://www.microsoft.com/sql-server/sql-server-downloads
- **💡 LocalDB** já vem com Visual Studio!

## 🚀 Execução

### Método 1: Script Automático (Recomendado)
```bash
# Windows
.\start-platform.bat

# Linux/Mac
./start-platform.sh
```

### Método 2: Makefile
```bash
make start
```

### Método 3: VS Code
1. Abra o arquivo `plataforma.code-workspace`
2. Pressione `Ctrl+Shift+P`
3. Digite "Tasks: Run Task"
4. Selecione "🚀 Start Full Platform"

### Método 4: Manual
```bash
# 1. Banco de dados
# Execute o script: Plataforma.Api/Database/CreateDatabase.sql

# 2. Backend
cd Plataforma.Api/Plataforma.API
dotnet restore && dotnet run

# 3. Frontend (novo terminal)
cd Plataforma.View
npm install && npm run dev
```

## 🎉 Após a Execução

### URLs Importantes
- 🌐 **Aplicação**: http://localhost:3000
- 🔧 **API**: http://localhost:5190
- 📚 **Swagger**: http://localhost:5190/swagger/index.html
- 👤 **Admin**: http://localhost:3000/admin
- 👥 **Responsável**: http://localhost:3000/responsavel

### Dados de Teste
O sistema vem com dados pré-carregados:
- **5 escolas** cadastradas
- **12 alunos** distribuídos
- **Parcelas** com diferentes status

### Credenciais de Teste
```
Admin: admin@plataforma.com
Responsável: joao@email.com (Aluno ID: 1)
```

## 🛠️ Comandos Úteis

```bash
# Ver status
make status

# Executar apenas backend
make start-api

# Executar apenas frontend  
make start-web

# Executar testes
make test

# Limpar cache
make clean

# Instalar dependências
make install
```

## ❗ Resolução de Problemas

### Erro: "dotnet não encontrado"
```bash
# Verificar instalação
dotnet --version

# Se não instalado, baixar de:
# https://dotnet.microsoft.com/download
```

### Erro: "node não encontrado"
```bash
# Verificar instalação
node --version

# Se não instalado, baixar de:
# https://nodejs.org/
```

### Erro: Banco de dados não conecta
1. Verifique se SQL Server está rodando
2. Ajuste a connection string em `appsettings.json`
3. Execute o script `CreateDatabase.sql`

### Porta em uso
```bash
# Backend (padrão: 5190)
# Altere em: Plataforma.API/Properties/launchSettings.json

# Frontend (padrão: 3000)
# Altere em: Plataforma.View/package.json
```

## 📱 Funcionalidades Principais

### Para Administradores
- ✅ Listar todas as escolas
- ✅ Ver mensalidades por escola
- ✅ Relatórios financeiros
- ✅ Gestão de alunos

### Para Responsáveis
- ✅ Ver parcelas do aluno
- ✅ Histórico de pagamentos
- ✅ Marcar parcelas como pagas
- ✅ Dados do aluno

## 🎯 Próximos Passos

1. **Explore a API**: http://localhost:5190/swagger/index.html
2. **Teste as funcionalidades**: Crie/edite escolas e alunos
3. **Veja os testes**: `make test`
4. **Customize**: Edite os arquivos conforme necessário

---

## 🆘 Suporte

- 📖 **README Completo**: Veja `README.md` na raiz
- 🐛 **Issues**: Reporte problemas no repositório
- 💬 **Discussões**: Use as discussões do GitHub

---

**Tempo estimado de setup**: ⏱️ **3-5 minutos**

**Pronto para começar? Execute `.\start-platform.bat` e seja feliz! 🎉**