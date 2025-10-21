using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Plataforma.API.Middleware;
using Plataforma.Repository.Imp.Context;
using Plataforma.Repository.Imp.Repositories;
using Plataforma.Repository.Imp.TransactionManager;
using Plataforma.Repository.ITransactionManager;
using Plataforma.Service.Imp.Services;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Configure Entity Framework with SQL Server
builder.Services.AddDbContext<PlataformaDbContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Transaction Manager
builder.Services.AddScoped<ITransactionManager, TransactionManager>();

// Register repositories and services automatically
RegisterGenerico(builder.Services, typeof(EscolaService).Assembly, "Service");
RegisterGenerico(builder.Services, typeof(EscolaRepository).Assembly, "Repository");

// Register Middleware
builder.Services.AddTransient<ApiMiddleware>();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Plataforma Editora API",
        Version = "v1",
        Description = "API REST para gerenciamento de escolas, alunos e mensalidades da Editora",
        Contact = new OpenApiContact
        {
            Name = "Editora",
            Email = "contato@editora.com.br"
        }
    });

    // Include XML comments for Swagger documentation
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }

    // Enable Swagger annotations
    c.EnableAnnotations();
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure Swagger (available in all environments)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Plataforma Editora API v1");
    c.RoutePrefix = string.Empty; // Swagger at root
    c.DocumentTitle = "Plataforma Editora - Documentação da API";
    c.DisplayRequestDuration();
});

// Configure middleware pipeline
app.UseMiddleware<ApiMiddleware>();

// Only redirect to HTTPS in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Auto-open browser in development
if (app.Environment.IsDevelopment())
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        OpenBrowser("http://localhost:5190");
    });
}

app.Run();

/// <summary>
/// Registra automaticamente serviços e repositórios com base no sufixo do nome da classe
/// </summary>
/// <param name="services">Coleção de serviços do DI container</param>
/// <param name="assembly">Assembly onde as implementações estão localizadas</param>
/// <param name="sufixo">Sufixo das classes a serem registradas (ex: "Service", "Repository")</param>
static void RegisterGenerico(IServiceCollection services, Assembly assembly, string sufixo)
{
    var implementacoes = assembly.GetTypes()
                                 .Where(type => type.IsClass && type.Name.EndsWith(sufixo));

    foreach (var implementacao in implementacoes)
    {
        var interfaceType = Array.Find(implementacao.GetInterfaces(), i => i.Name.EndsWith(sufixo));

        if (interfaceType != null)
            services.AddScoped(interfaceType, implementacao);
    }
}

/// <summary>
/// Abre o navegador padrão do sistema operacional com a URL especificada
/// </summary>
/// <param name="url">URL a ser aberta no navegador</param>
static void OpenBrowser(string url)
{
    try
    {
        if (IsBrowserAlreadyOpen(url))
        {
            return;
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            Process.Start("xdg-open", url);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            Process.Start("open", url);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Não foi possível abrir o navegador: {ex.Message}");
    }
}

/// <summary>
/// Verifica se já existe uma instância do navegador aberta com a aplicação
/// </summary>
/// <param name="url">URL da aplicação</param>
/// <returns>True se o navegador já está aberto com a aplicação, false caso contrário</returns>
static bool IsBrowserAlreadyOpen(string url)
{
    try
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            // Para Linux/Mac, não temos uma forma confiável de verificar
            return false;
        }

        // Lista de processos de navegadores comuns
        string[] browserProcessNames = { "chrome", "msedge", "firefox", "brave", "opera", "iexplore" };

        foreach (var browserName in browserProcessNames)
        {
            var processes = Process.GetProcessesByName(browserName);
            
            foreach (var process in processes)
            {
                try
                {
                    // Verifica se o título da janela contém parte da URL ou o título do Swagger
                    if (!string.IsNullOrEmpty(process.MainWindowTitle) &&
                        (process.MainWindowTitle.Contains("localhost:5190") ||
                         process.MainWindowTitle.Contains("Plataforma Editora")))
                    {
                        return true;
                    }
                }
                catch
                {
                    // Ignora erros ao acessar MainWindowTitle
                }
            }
        }
    }
    catch
    {
        // Em caso de erro, assume que não está aberto
    }

    return false;
}