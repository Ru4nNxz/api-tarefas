using Tasks.Models;
using Tasks.DTOs;
using Tasks.Endpoints;

List<Tarefas> tarefas = new List<Tarefas>();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

TarefaEndpoint.Map(app, tarefas);

app.Run();

