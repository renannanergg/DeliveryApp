using DeliveryApp.Api.Middleware; 
using DeliveryApp.IoC;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Injeção de Dependência (Sua camada IoC)
DependencyInjectionConfig.RegisterServices(builder.Services, builder.Configuration);

// 2. Adiciona suporte aos Controllers (Essencial!)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// 3. Configura o tratamento global de exceções (O "Segurança")
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// 4. Configura o Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 

var app = builder.Build();

// --- PIPELINE DE REQUISIÇÕES (A ordem importa!) ---

// 5. Ativa o "escudo" de erros antes de tudo
app.UseExceptionHandler(); 

if (app.Environment.IsDevelopment())
{
    // Ativa a interface visual do Swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 6. Autorização (Obrigatório se usar AddControllers, mesmo que sem login por enquanto)
app.UseAuthorization();

// 7. Mapeia as rotas dos seus Controllers
app.MapControllers();

app.Run();