using Tasks.Models;
using Tasks.DTOs;
using Tasks.Endpoints;
using Tasks.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<List<TarefaService>>(); //disponibiliza a lista de tarefas para o sistema de DI.
builder.Services.AddSingleton<TarefaService>(); //registra a classe TarefaService, que contém os métodos responsáveis por manipular essa lista.

var app = builder.Build();

TarefaEndpoint.Map(app);

app.Run();

