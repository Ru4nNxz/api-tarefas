using Tasks.DTOs;
using Tasks.Models;

namespace Tasks.Endpoints
{
    public static class TarefaEndpoint
    {
        public static void Map(WebApplication app, List<Tarefas> tarefas)
        {
            int idIncrement = 1;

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

                return Results.NotFound("tarefa inexistente");
            });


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
                    return Results.BadRequest("dados invalidos");
                }
                    


                Tarefas novaTarefa = new Tarefas(idIncrement, dados.NomeTarefa, dados.Status);


                tarefas.Add(novaTarefa);
                    

                return Results.Created($"/tarefas/{novaTarefa.IdTarefa}", novaTarefa);

            });

            app.MapPut("/tarefas/{id}", (int id, AtualizarTarefaDTO dadosAtualizados) =>
            {

                if (string.IsNullOrWhiteSpace(dadosAtualizados.NomeTarefa) ||
                string.IsNullOrWhiteSpace(dadosAtualizados.Status))
                {
                    return Results.BadRequest("Nome e status obrigatorios");
                }

                if(!dadosAtualizados.Status.Equals("Pendente", StringComparison.OrdinalIgnoreCase) &&
                !dadosAtualizados.Status.Equals("Em andamento", StringComparison.OrdinalIgnoreCase) &&
                !dadosAtualizados.Status.Equals("Concluída", StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("Status invalido");
                }

                Tarefas? tarefasEncontrada = tarefas.Find(x => x.IdTarefa == id);

                if(tarefasEncontrada != null)
                {
                    tarefasEncontrada.NomeTarefa = dadosAtualizados.NomeTarefa;
                    tarefasEncontrada.Status = dadosAtualizados.Status;

                    return  Results.Ok(tarefasEncontrada);
                    
                }

                return Results.NotFound("Tarefa inexistente");

            });


            app.MapDelete("/tarefas/{id}", (int id) =>
            {
                Tarefas? encontrado = tarefas.Find(x => x.IdTarefa == id);

                if(encontrado != null)
                {
                    tarefas.Remove(encontrado);
                    return Results.NoContent();
                }

                return Results.NotFound("Tarefa inexistente");
            });

        }

    }
}