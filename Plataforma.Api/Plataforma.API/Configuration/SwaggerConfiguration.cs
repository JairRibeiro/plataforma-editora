using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace Plataforma.API.Configuration;

/// <summary>
/// Configurações personalizadas do Swagger
/// </summary>
public static class SwaggerConfiguration
{
    /// <summary>
    /// Adiciona configuração completa do Swagger
    /// </summary>
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            // Informações da API
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Plataforma Editora API",
                Version = "v1",
                Description = "API REST para gerenciamento de escolas, alunos e mensalidades da Editora.",
                Contact = new OpenApiContact
                {
                    Name = "Editora",
                    Email = "contato@editora.com.br"
                },
                License = new OpenApiLicense
                {
                    Name = "Uso interno",
                }
            });

            // Incluir comentários XML
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                c.IncludeXmlComments(xmlPath);
            }

            // Habilitar anotações
            c.EnableAnnotations();

            // Ordenar ações por método HTTP
            c.OrderActionsBy(apiDesc =>
            {
                var httpMethod = apiDesc.HttpMethod ?? "GET";
                var order = httpMethod switch
                {
                    "GET" => 1,
                    "POST" => 2,
                    "PUT" => 3,
                    "PATCH" => 4,
                    "DELETE" => 5,
                    _ => 6
                };
                return $"{order}_{apiDesc.RelativePath}";
            });

            // Configurar tags
            c.TagActionsBy(api =>
            {
                if (api.ActionDescriptor is Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor controllerActionDescriptor)
                {
                    return new[] { controllerActionDescriptor.ControllerName };
                }
                return new[] { "Default" };
            });

            // Adicionar exemplos de resposta
            c.OperationFilter<SwaggerDefaultValues>();
        });

        return services;
    }

    /// <summary>
    /// Configura o Swagger UI
    /// </summary>
    public static IApplicationBuilder UseSwaggerConfiguration(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Plataforma Editora API v1");
            c.RoutePrefix = string.Empty; // Swagger na raiz
            c.DocumentTitle = "Plataforma Editora - API Documentation";
            
            // Expandir apenas a primeira tag por padrão
            c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
            
            // Mostrar profundidade dos modelos
            c.DefaultModelsExpandDepth(2);
            c.DefaultModelExpandDepth(2);
            
            // Mostrar duração das requisições
            c.DisplayRequestDuration();
            
            // Habilitar deep linking
            c.EnableDeepLinking();
            
            // Habilitar filtro de busca
            c.EnableFilter();
            
            // Mostrar apenas os schemas utilizados
            c.ShowCommonExtensions();
            
            // Tema
            c.ConfigObject.AdditionalItems["syntaxHighlight"] = new Dictionary<string, object>
            {
                ["theme"] = "monokai"
            };
        });

        return app;
    }
}

/// <summary>
/// Adiciona valores padrão ao Swagger
/// </summary>
public class SwaggerDefaultValues : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Parameters == null)
            return;

        foreach (var parameter in operation.Parameters)
        {
            var description = context.ApiDescription.ParameterDescriptions
                .First(p => p.Name == parameter.Name);

            parameter.Description ??= description.ModelMetadata?.Description;

            if (parameter.Schema.Default == null && description.DefaultValue != null)
            {
                parameter.Schema.Default = new Microsoft.OpenApi.Any.OpenApiString(description.DefaultValue.ToString());
            }

            parameter.Required |= description.IsRequired;
        }
    }
}
