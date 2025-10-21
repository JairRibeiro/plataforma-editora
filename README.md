# 📚 Plataforma Editora

Uma plataforma completa para gestão de escolas, alunos e parcelas de mensalidades. Desenvolvida com **C# .NET** no backend e **Next.js** no frontend.

## 🚀 Inicialização Rápida

Para executar toda a plataforma de uma vez (banco de dados + backend + frontend):

### Windows
```powershell
# Executar o script de inicialização
.\start-platform.bat
```

ou diretamente no PowerShell:
```powershell
.\start-platform.ps1
```

### Manual
Se preferir executar manualmente:

1. **Banco de Dados**: Execute o script `Plataforma.Api/Database/CreateDatabase.sql` no SQL Server
2. **Backend**: Na pasta `Plataforma.Api/Plataforma.API`, execute `dotnet run`
3. **Frontend**: Na pasta `Plataforma.View`, execute `npm install` e depois `npm run dev`

## 📋 Pré-requisitos

- **.NET 8.0 SDK** ou superior
- **Node.js 18** ou superior  
- **SQL Server** (LocalDB recomendado - já vem com Visual Studio)
- **Visual Studio 2022** ou **VS Code** (recomendado)

### 💡 **Instalação Simples (Windows)**

1. **Visual Studio Community** (gratuito): https://visualstudio.microsoft.com/
   - ✅ Já inclui .NET SDK e SQL Server LocalDB
   
2. **Node.js**: https://nodejs.org/ (LTS version)

### 🔧 **Instalação Separada**

1. **Download .NET SDK**: https://dotnet.microsoft.com/download
2. **Download Node.js**: https://nodejs.org/
3. **SQL Server LocalDB**: https://docs.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb
4. **SQL Server Express** (alternativa): https://www.microsoft.com/sql-server/sql-server-downloads

## 🏗️ Arquitetura do Projeto

### Backend (.NET Core)
```
Plataforma.Api/
├── Plataforma.API/          # Web API (Controllers, Middleware, Configurações)
├── Plataforma.Entity/       # Entidades e DTOs
├── Plataforma.Repository/   # Interfaces dos Repositórios
├── Plataforma.Repository.Imp/ # Implementação dos Repositórios
├── Plataforma.Service/      # Interfaces dos Serviços
├── Plataforma.Service.Imp/  # Implementação dos Serviços
├── Plataforma.Shared/       # Utilitários e DTOs compartilhados
├── Plataforma.Tests/        # Testes unitários
└── Database/                # Scripts do banco de dados
```

### Frontend (Next.js)
```
Plataforma.View/
├── app/                     # App Router (Next.js 13+)
│   ├── admin/              # Área administrativa
│   └── responsavel/        # Área do responsável
├── components/             # Componentes reutilizáveis
├── lib/                    # Utilitários e configurações
└── types/                  # Definições de tipos TypeScript
```

## 🔧 Configuração Manual

### Backend

1. **Clonar o repositório**
   ```bash
   git clone <url-do-repositorio>
   cd Plataforma
   ```

2. **Configurar banco de dados**
   - Abra o SQL Server Management Studio
   - Execute o script `Plataforma.Api/Database/CreateDatabase.sql`
   - Verifique a string de conexão em `appsettings.json`

3. **Restaurar pacotes e executar**
   ```bash
   cd Plataforma.Api/Plataforma.API
   dotnet restore
   dotnet build
   dotnet run
   ```

4. **Acessar a API**
   - URL: http://localhost:5190
   - Swagger: http://localhost:5190

### Frontend

1. **Instalar dependências**
   ```bash
   cd Plataforma.View
   npm install
   ```

2. **Executar em modo desenvolvimento**
   ```bash
   npm run dev
   ```

3. **Acessar aplicação**
   - URL: http://localhost:3000

## 📊 Banco de Dados

### Estrutura Principal

**Escola**
- Id, Nome, CNPJ, Endereço, Telefone, DataCadastro

**Aluno**
- Id, Nome, CPF, Email, Telefone, DataNascimento, DataMatricula, EscolaId

**Parcela**
- Id, NumeroParcela, Valor, DataVencimento, DataPagamento, Status, Observacoes, AlunoId

### Dados de Exemplo
O script de criação inclui:
- 5 escolas cadastradas
- 12 alunos distribuídos entre as escolas
- Parcelas com diferentes status (Pagas, Pendentes, Vencidas)

## 🛠️ Comandos Úteis

### Backend
```bash
# Executar testes
dotnet test

# Gerar relatório de cobertura
dotnet test --collect:"XPlat Code Coverage"
```

### Frontend
```bash
# Modo desenvolvimento
npm run dev

# Build para produção
npm run build

# Iniciar produção
npm start

# Verificar lint
npm run lint
```

## 🧪 Testes

### Executar Todos os Testes
```bash
cd Plataforma.Api
dotnet test
```

### Testes por Projeto
```bash
cd Plataforma.Tests
dotnet test --logger "console;verbosity=detailed"
```

### Classes de Teste Disponíveis
- `AlunoServiceTests` - Testes do serviço de alunos
- `EscolaServiceTests` - Testes do serviço de escolas
- `ParcelaServiceTests` - Testes do serviço de parcelas
- `StatusParcelaHelperTests` - Testes dos helpers de status

## 🚀 Deploy

### Backend (IIS/Azure)
```bash
# Publicar aplicação
dotnet publish -c Release -o ./publish

# Configurar IIS ou Azure App Service
# Ajustar connection string em appsettings.Production.json
```

### Frontend (Vercel/Netlify)
```bash
# Build para produção
npm run build

# Deploy automático via Git (Vercel/Netlify)
# ou upload manual da pasta .next
```

## ⚡ Começar Agora

1. **Clone o repositório**
2. **Execute `.\start-platform.bat`**
3. **Acesse http://localhost:3000**
4. **Comece a usar! 🎉**

### 📚 Documentação Adicional

- 🚀 **[Guia de Início Rápido](QUICK_START.md)** - Setup em 5 minutos
- 🏗️ **[Workspace VS Code](plataforma.code-workspace)** - Configuração do editor
- ⚙️ **[Makefile](Makefile)** - Comandos de automação

### 🛠️ Scripts Disponíveis

```bash
# Windows
.\start-platform.bat        # Inicia tudo
.\start-platform.ps1        # PowerShell direto

# Linux/Mac  
./start-platform.sh         # Inicia tudo
chmod +x start-platform.sh  # Dar permissão

# Multiplataforma
make start                  # Inicia tudo
make install               # Instala dependências
make test                  # Executa testes
make help                  # Lista comandos
```

### 🎯 Estrutura de Arquivos

```
Plataforma/
├── 📄 README.md              # Este arquivo
├── 🚀 QUICK_START.md         # Guia rápido
├── ⚙️ Makefile              # Comandos
├── 🖥️ start-platform.bat    # Windows
├── 🐧 start-platform.sh     # Linux/Mac
├── 📦 package.json          # Configuração Node
├── 💼 plataforma.code-workspace # VS Code
├── 🔧 Plataforma.Api/       # Backend
├── 🎨 Plataforma.View/      # Frontend
└── 🛠️ .vscode/             # Configurações VS Code
```

---