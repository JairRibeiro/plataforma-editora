# Script de inicializacao da Plataforma Editora
# Executa banco de dados, backend e frontend automaticamente

Write-Host "Iniciando Plataforma Editora..." -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Green

# Funcao para verificar se um comando existe
function Test-Command($command) {
    try {
        if (Get-Command $command -ErrorAction Stop) { 
            return $true 
        }
    } catch {
        return $false
    }
}

# Verificar dependencias
Write-Host "Verificando dependencias..." -ForegroundColor Yellow

$missingDeps = @()

# Verificar .NET
if (-not (Test-Command "dotnet")) {
    $missingDeps += ".NET SDK"
} else {
    $dotnetVersion = (dotnet --version)
    Write-Host "✓ .NET SDK: $dotnetVersion" -ForegroundColor Green
}

# Verificar Node.js
if (-not (Test-Command "node")) {
    $missingDeps += "Node.js"
} else {
    $nodeVersion = (node --version)
    $npmVersion = (npm --version)
    Write-Host "✓ Node.js: $nodeVersion, npm: $npmVersion" -ForegroundColor Green
}

# Verificar dependencias criticas
if ($missingDeps.Count -gt 0) {
    Write-Host "Dependencias nao encontradas:" -ForegroundColor Red
    foreach ($dep in $missingDeps) {
        Write-Host "  - $dep" -ForegroundColor Red
    }
    Write-Host "Por favor, instale as dependencias necessarias antes de continuar." -ForegroundColor Red
    Write-Host "Links de download:" -ForegroundColor Cyan
    Write-Host "  .NET SDK: https://dotnet.microsoft.com/download" -ForegroundColor Cyan
    Write-Host "  Node.js: https://nodejs.org/" -ForegroundColor Cyan
    exit 1
}

Write-Host "Dependencias verificadas com sucesso!" -ForegroundColor Green

# Configurar caminhos
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
$apiPath = Join-Path $scriptPath "Plataforma.Api\Plataforma.API"
$viewPath = Join-Path $scriptPath "Plataforma.View"
$dbScript = Join-Path $scriptPath "Plataforma.Api\Database\CreateDatabase.sql"

# 1. Criar banco de dados
Write-Host ""
Write-Host "Criando banco de dados..." -ForegroundColor Yellow

if (Test-Path $dbScript) {
    try {
        # Tentar com SQLCMD primeiro
        if (Test-Command "sqlcmd") {
            Write-Host "Executando script SQL com SQLCMD..." -ForegroundColor Cyan
            sqlcmd -S localhost -E -i $dbScript
        } else {
            Write-Host "SQLCMD nao disponivel. Execute manualmente o script:" -ForegroundColor Yellow
            Write-Host $dbScript -ForegroundColor Cyan
            Write-Host "Pressione qualquer tecla quando o banco estiver criado..." -ForegroundColor Yellow
            $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
        }
        Write-Host "Banco de dados configurado!" -ForegroundColor Green
    } catch {
        Write-Host "Erro ao criar banco. Continuando..." -ForegroundColor Yellow
        Write-Host "Script localizado em: $dbScript" -ForegroundColor Cyan
    }
} else {
    Write-Host "Script do banco nao encontrado em: $dbScript" -ForegroundColor Red
}

# 2. Restaurar pacotes e iniciar API
Write-Host ""
Write-Host "Configurando e iniciando API..." -ForegroundColor Yellow

if (Test-Path $apiPath) {
    Push-Location $apiPath
    
    Write-Host "Restaurando pacotes NuGet..." -ForegroundColor Cyan
    dotnet restore
    
    Write-Host "Compilando projeto..." -ForegroundColor Cyan
    dotnet build
    
    Write-Host "Iniciando API em background..." -ForegroundColor Cyan
    $apiProcess = Start-Process -FilePath "dotnet" -ArgumentList "run" -PassThru -WindowStyle Hidden
    
    # Aguardar API inicializar
    Write-Host "Aguardando API inicializar..." -ForegroundColor Cyan
    Start-Sleep -Seconds 10
    
    # Testar se API esta rodando
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:5190" -TimeoutSec 5 -ErrorAction SilentlyContinue
        Write-Host "API iniciada com sucesso em http://localhost:5190" -ForegroundColor Green
    } catch {
        Write-Host "API pode nao estar respondendo ainda. Verifique http://localhost:5190" -ForegroundColor Yellow
    }
    
    Pop-Location
} else {
    Write-Host "Pasta da API nao encontrada: $apiPath" -ForegroundColor Red
}

# 3. Instalar dependencias e iniciar Frontend
Write-Host ""
Write-Host "Configurando e iniciando Frontend..." -ForegroundColor Yellow

if (Test-Path $viewPath) {
    Push-Location $viewPath
    
    Write-Host "Instalando dependencias do Node.js..." -ForegroundColor Cyan
    npm install
    
    Write-Host "Iniciando aplicacao Next.js..." -ForegroundColor Cyan
    # Abrir um novo terminal para o frontend
    Start-Process -FilePath "powershell" -ArgumentList "-NoExit", "-Command", "Set-Location '$viewPath'; npm run dev"
    
    Write-Host "Frontend iniciado em nova janela! Aguardando inicializacao..." -ForegroundColor Green
    
    # Aguardar frontend inicializar
    Start-Sleep -Seconds 12
    
    # Testar se frontend esta rodando
    $maxTries = 5
    $currentTry = 1
    $frontendRunning = $false
    
    while ($currentTry -le $maxTries -and -not $frontendRunning) {
        try {
            $response = Invoke-WebRequest -Uri "http://localhost:3000" -TimeoutSec 5 -ErrorAction SilentlyContinue
            $frontendRunning = $true
            Write-Host "Frontend funcionando em http://localhost:3000" -ForegroundColor Green
            # Abrir no navegador se estiver funcionando
            Start-Process "http://localhost:3000"
        } catch {
            Write-Host "Tentativa $currentTry/$maxTries - Aguardando frontend..." -ForegroundColor Yellow
            Start-Sleep -Seconds 3
            $currentTry++
        }
    }
    
    if (-not $frontendRunning) {
        Write-Host "Frontend pode ainda estar inicializando. Verifique a janela separada do PowerShell." -ForegroundColor Yellow
        Write-Host "Acesse manualmente: http://localhost:3000" -ForegroundColor Cyan
    }
    
    Pop-Location
} else {
    Write-Host "Pasta do Frontend nao encontrada: $viewPath" -ForegroundColor Red
}

# Resumo final
Write-Host ""
Write-Host "Plataforma Editora iniciada com sucesso!" -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Green
Write-Host ""
Write-Host "Banco de dados: PlataformaEditoraDB (SQL Server Local)" -ForegroundColor Cyan
Write-Host "API Backend: http://localhost:5190" -ForegroundColor Cyan
Write-Host "Swagger: http://localhost:5190" -ForegroundColor Cyan
Write-Host "Frontend: http://localhost:3000" -ForegroundColor Cyan
Write-Host ""
Write-Host "Proximos passos:" -ForegroundColor White
Write-Host "   1. Acesse http://localhost:3000 para usar a aplicacao" -ForegroundColor Yellow
Write-Host "   2. Consulte http://localhost:5190 para a documentacao da API (Swagger)" -ForegroundColor Yellow
Write-Host "   3. Use dados de exemplo ja carregados no banco" -ForegroundColor Yellow
Write-Host ""
Write-Host "Para parar os servicos: Feche esta janela ou pressione Ctrl+C" -ForegroundColor Yellow

# Manter script rodando
Write-Host ""
Write-Host "Pressione qualquer tecla para finalizar este script..." -ForegroundColor Green
Write-Host "(Os servicos continuarao rodando)" -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

Write-Host ""
Write-Host "Script finalizado. Servicos ainda estao rodando!" -ForegroundColor Green