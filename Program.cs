using Tasks.Models;
using Tasks.DTOs;

List<Tarefas> tarefas = new List<Tarefas>();

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();



var app = builder.Build();

app.MapGet("/tarefas", () =>
{
    return tarefas;
});

app.MapGet("/tarefas/{id}", (int id) =>
{
    Tarefas? tarefa = tarefas.Find(x => x.IdTarefa == id);
        if(tarefa != null)
        {
            return Results.Ok(tarefa);
        }

        return Results.NotFound();
});

int idIncrement = 1;

app.MapPost("/tarefas", (CriarTarefaDTO dados) =>
{

    if (string.IsNullOrWhiteSpace(dados.NomeTarefa) || string.IsNullOrWhiteSpace(dados.Status))
    {
        return Results.BadRequest();
    }

    if(!dados.Status.Equals("Pendente", StringComparison.OrdinalIgnoreCase) &&
    !dados.Status.Equals("Em andamento", StringComparison.OrdinalIgnoreCase) &&
    !dados.Status.Equals("Concluída", StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest("Status invalido");
    }
    


    Tarefas novaTarefa = new Tarefas(idIncrement, dados.NomeTarefa, dados.Status);


    tarefas.Add(novaTarefa);
    
    idIncrement++;

    return Results.Created($"/tarefas/{novaTarefa.IdTarefa}", novaTarefa);

    
});

app.MapPut("/tarefas/{id}", (int id, Tarefas dadosAtualizados) =>
{
    Tarefas? tarefasEncontrada = tarefas.Find(x => x.IdTarefa == id);

    if(tarefasEncontrada != null)
    {
        tarefasEncontrada.NomeTarefa = dadosAtualizados.NomeTarefa;
        tarefasEncontrada.Status = dadosAtualizados.Status;

        return  Results.Ok(tarefasEncontrada);
        
    }

    return Results.NotFound("Nao encontrado");
});

app.MapDelete("/tarefas/{id}", (int id) =>
{
    Tarefas? encontrado = tarefas.Find(x => x.IdTarefa == id);

    if(encontrado != null)
    {
        tarefas.Remove(encontrado);
        return Results.Ok();
    }

    return Results.NotFound();
});



app.Run();

