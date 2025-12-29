using Amazon.XRay.Recorder.Core;
using Amazon.XRay.Recorder.Handlers.AwsSdk;
using FCG_Game.Data;
using FCG_Game.Model;
using FCG_Game.Repositories;
using FCG_Game.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Inicializa o X-Ray com as configurações do appsettings.json
AWSXRayRecorder.InitializeInstance(builder.Configuration);
// Registra o rastreamento para todos os clientes AWS
AWSSDKHandler.RegisterXRayForAllServices();

builder.WebHost.UseUrls("http://+:80");

//builder.Services.AddDbContext<JogosDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("JogosDb")));

builder.Services.AddDbContext<JogosDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("JogosDb"));
    // Adiciona o rastreamento de SQL ao X-Ray
    options.AddXRayInterceptor();
});

builder.Services.AddScoped<IJogoRepository, JogoRepository>();

builder.Services.AddEndpointsApiExplorer();

#region "Swagger"

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Fiap Cloud Games (FCG) - Game Service",
        Description = "Plataforma de venda de jogos digitais. Grupo Tech Challenge 8NETT.",
        Contact = new OpenApiContact()
        {
            Name = "Grupo 149, RMs: 364460, 364901, 362661, 363924, 363080",
            Email = "wilson.carvalhais@gmail.com; rodrigomelos@outlook.com.br; felipe.lima1996@hotmail.com; rafaelhvasconcelos@hotmail.com; bruno_murata@hotmail.com",
        },

        License = new OpenApiLicense()
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        },
        Version = "Fase 3"
    });
});

#endregion

var app = builder.Build();

// O nome "FCG-Game-API" é como ele aparecerá no console da AWS
app.UseXRay("FCG-Game-API");

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fiap Cloud Games (FCG) v1");
});

app.MapGet("/api/jogos", async (IJogoRepository repo) =>
{
    var jogos = await repo.GetAllAsync();
    return Results.Ok(jogos);
});

app.MapGet("/api/jogos/{id}", async (int id, IJogoRepository repo) =>
{
    var jogo = await repo.GetByIdAsync(id);
    return jogo is null ? Results.NotFound() : Results.Ok(jogo);
});

app.MapPost("/api/jogos", async (Jogo jogo, IJogoRepository repo) =>
{
    await repo.AddAsync(jogo);
    return Results.Created($"/api/jogos/{jogo.Id}", jogo);
});

app.MapPost("/api/jogos/cadastroEmMassa", async (IJogoRepository repo) =>
{
    var jogosParaCadastrar = SeedData.GetJogos();
    foreach (var jogo in jogosParaCadastrar)
    {
        jogo.Id = 0;
    }
    await repo.AddRangeAsync(jogosParaCadastrar);
    return Results.Ok(new { Mensagem = $"{jogosParaCadastrar.Count()} jogos cadastrados com sucesso!" });
});

app.MapPut("/api/jogos/{id}", async (int id, Jogo jogo, IJogoRepository repo) =>
{
    if (id != jogo.Id) return Results.BadRequest();
    await repo.UpdateAsync(jogo);
    return Results.NoContent();
});

app.MapDelete("/api/jogos/{id}", async (int id, IJogoRepository repo) =>
{
    await repo.DeleteAsync(id);
    return Results.NoContent();
});

app.Run();