using Tasks.DTOs;
using Tasks.Models;
using Tasks.Services;

namespace Tasks.Endpoints
{
    public static class TarefaEndpoint
    {
        public static void Map(WebApplication app)
        {
            int idIncrement = 1;

            app.MapGet("/tarefas", (TarefaService service) =>
            {
                return service.ListarTarefas();
            });


            app.MapGet("/tarefas/{id}", (int id, TarefaService service) =>
            {
            Tarefas? tarefa = service.BuscarEndPoint(id);
                if(tarefa != null)
                {
                    return Results.Ok(tarefa);
                }

                return Results.NotFound("tarefa inexistente");
            });


            app.MapPost("/tarefas", (CriarTarefaDTO dados, TarefaService service) =>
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

                Tarefas newtarefa = service.CriarTarefas(dados);

                    

                return Results.Created($"/tarefas/{newtarefa.IdTarefa}", newtarefa);

            });

            app.MapPut("/tarefas/{id}", (int id, AtualizarTarefaDTO dadosAtualizados, TarefaService service) =>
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

                Tarefas? tarefasEncontrada = service.Atualizartarefas(id, dadosAtualizados);

                if(tarefasEncontrada != null)
                {

                    return  Results.Ok(tarefasEncontrada);
                    
                }

                return Results.NotFound("Tarefa inexistente");

            });


            app.MapDelete("/tarefas/{id}", (int id, TarefaService service) =>
            {

                bool excluido = service.ExcluirTarefas(id);

                if(excluido)
                {
                    return Results.NoContent();
                }

                return Results.NotFound("Tarefa inexistente");
            });

        }

    }
}