using Tasks.DTOs;
using Tasks.Models;
using Tasks.Services;

namespace Tasks.Endpoints
{
    public static class TarefaEndpoint
    {
        public static void Map(WebApplication app)
        {

            app.MapGet("/tarefas", (TarefaService service) =>
            {
                return service.ListarTarefas();
            });


            app.MapGet("/tarefas/{id}", (int id, TarefaService service) =>
            {
            Tarefas? tarefa = service.BuscarTarefaPorId(id);
                if(tarefa != null)
                {
                    return Results.Ok(tarefa);
                }

                return Results.NotFound(new
                {
                    mensagem = "Tarefa não encontrada."
                });
            });


            app.MapPost("/tarefas", (CriarTarefaDTO dados, TarefaService service) =>
            {
                try
                {
                    Tarefas novatarefa = service.CriarTarefas(dados);

                     return Results.Created($"/tarefas/{novatarefa.IdTarefa}", novatarefa);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new
                    {
                        mensagem = ex.Message
                    });
                }

            });

            app.MapPut("/tarefas/{id}", (int id, AtualizarTarefaDTO dadosAtualizados, TarefaService service) =>
            {
                try
                {
                    Tarefas? tarefasEncontrada = service.Atualizartarefa(id, dadosAtualizados);

                    if(tarefasEncontrada != null)
                    {

                      return  Results.Ok(tarefasEncontrada);
                    
                    }

                    return Results.NotFound(new
                    {
                        mensagem = "Tarefa não encontrada."
                    });

                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new
                    {
                        mensagem = ex.Message
                    });
                }


            });


            app.MapDelete("/tarefas/{id}", (int id, TarefaService service) =>
            {

                bool excluido = service.ExcluirTarefas(id);

                if(excluido)
                {
                    return Results.NoContent();
                }

                return Results.NotFound(new
                {
                    mensagem = "Tarefa não encontrada."
                });
            });

        }

    }
}