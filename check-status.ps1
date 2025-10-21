# Script para verificar status dos serviços da Plataforma Editora (Windows)

Write-Host "🔍 Verificando status dos serviços da Plataforma Editora..." -ForegroundColor Cyan
Write-Host "=========================================================" -ForegroundColor Cyan
Write-Host ""

# Função para testar URL
function Test-Url($url, $name) {
    try {
        $response = Invoke-WebRequest -Uri $url -TimeoutSec 5 -ErrorAction Stop
        Write-Host "✅ $name`: $url" -ForegroundColor Green
        return $true
    } catch {
        Write-Host "❌ $name`: $url (não respondendo)" -ForegroundColor Red
        return $false
    }
}

# Função para testar porta
function Test-Port($port, $name) {
    try {
        $tcpClient = New-Object System.Net.Sockets.TcpClient
        $tcpClient.Connect("localhost", $port)
        $tcpClient.Close()
        Write-Host "✅ $name`: Porta $port está aberta" -ForegroundColor Green
        return $true
    } catch {
        Write-Host "❌ $name`: Porta $port não está acessível" -ForegroundColor Red
        return $false
    }
}

Write-Host "🔧 Backend (API):" -ForegroundColor Yellow
$apiRunning = Test-Url "http://localhost:5190" "API Principal"
Test-Url "http://localhost:5190/swagger/index.html" "Documentação Swagger" | Out-Null
Test-Port 5190 "API" | Out-Null
Write-Host ""

Write-Host "🎨 Frontend (Next.js):" -ForegroundColor Yellow
$frontendRunning = Test-Url "http://localhost:3000" "Aplicação Principal"
Test-Url "http://localhost:3000/admin" "Área Administrativa" | Out-Null
Test-Url "http://localhost:3000/responsavel" "Área do Responsável" | Out-Null
Test-Port 3000 "Frontend" | Out-Null
Write-Host ""

Write-Host "🗄️ Banco de Dados:" -ForegroundColor Yellow
$sqlRunning = Test-Port 1433 "SQL Server"
Write-Host ""

Write-Host "📊 Resumo dos Links Importantes:" -ForegroundColor White
Write-Host "================================" -ForegroundColor White
Write-Host "🌐 Aplicação: http://localhost:3000" -ForegroundColor Cyan
Write-Host "🔧 API: http://localhost:5190" -ForegroundColor Cyan
Write-Host "📚 Swagger: http://localhost:5190/swagger/index.html" -ForegroundColor Cyan
Write-Host "👤 Admin: http://localhost:3000/admin" -ForegroundColor Cyan
Write-Host "👥 Responsável: http://localhost:3000/responsavel" -ForegroundColor Cyan
Write-Host ""

# Verificar processos em execução
Write-Host "⚙️  Processos relacionados:" -ForegroundColor Yellow
Write-Host "==========================" -ForegroundColor Yellow

$dotnetProcesses = @(Get-Process | Where-Object { $_.ProcessName -like "*dotnet*" -or $_.ProcessName -like "*Plataforma.API*" })
$nodeProcesses = @(Get-Process | Where-Object { $_.ProcessName -like "*node*" -or $_.ProcessName -like "*next*" })

Write-Host "🔧 Processos .NET: $($dotnetProcesses.Count)" -ForegroundColor $(if ($dotnetProcesses.Count -gt 0) { "Green" } else { "Red" })
Write-Host "🎨 Processos Node.js: $($nodeProcesses.Count)" -ForegroundColor $(if ($nodeProcesses.Count -gt 0) { "Green" } else { "Red" })
Write-Host ""

# Status geral
Write-Host "🎯 Status Geral:" -ForegroundColor White
Write-Host "===============" -ForegroundColor White

if ($apiRunning -and $frontendRunning) {
    Write-Host "✅ Sistema completamente funcional!" -ForegroundColor Green
} elseif ($apiRunning -or $frontendRunning) {
    Write-Host "⚠️  Sistema parcialmente funcional" -ForegroundColor Yellow
} else {
    Write-Host "❌ Sistema não está rodando" -ForegroundColor Red
}

Write-Host ""
Write-Host "💡 Dicas:" -ForegroundColor White
Write-Host "========" -ForegroundColor White
Write-Host "• Se algum serviço não estiver respondendo, execute: .\start-platform.bat" -ForegroundColor Yellow
Write-Host "• Para parar tudo: Feche os terminais ou use Ctrl+C" -ForegroundColor Yellow
Write-Host "• Logs: Verifique os terminais onde os serviços estão rodando" -ForegroundColor Yellow
Write-Host ""

# Abrir URLs se estiverem funcionando
if ($apiRunning -and $frontendRunning) {
    Write-Host "🌐 Deseja abrir a aplicação no navegador? (S/N)" -ForegroundColor Cyan
    $response = Read-Host
    if ($response -eq "S" -or $response -eq "s" -or $response -eq "Y" -or $response -eq "y") {
        Start-Process "http://localhost:3000"
        Start-Process "http://localhost:5190/swagger/index.html"
        Write-Host "✅ Aplicação e documentação abertas no navegador!" -ForegroundColor Green
    }
}