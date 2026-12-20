using System.Net;
using System.Security.Cryptography;
using Tasks.DTOs;
using Tasks.Models;

namespace Tasks.Services
{
    public class TarefaService
    {
        private List<Tarefas> tarefas = new List<Tarefas>();

        private int incrementoId = 1;


        public TarefaService(List<Tarefas> lista)
        {
            tarefas = lista;
        }

        public IReadOnlyList<Tarefas> ListarTarefas()
        {
            return tarefas.AsReadOnly();
        }


        public Tarefas? BuscarTarefaPorId(int id)
        {
            return tarefas.Find(x => x.IdTarefa == id);
        }



        public Tarefas CriarTarefas(CriarTarefaDTO tarefa)
        {
            Tarefas task = new Tarefas(incrementoId,tarefa.NomeTarefa, tarefa.Status);

            tarefas.Add(task);

            incrementoId++;

            return task;

        }

        public Tarefas? Atualizartarefa(int id, AtualizarTarefaDTO dados)
        {
            Tarefas? task = BuscarTarefaPorId(id);

            if(task == null)
            {
                return null;
            }

            task.Atualizar(dados.NomeTarefa, dados.Status);

            return task;
        }


        public bool ExcluirTarefas(int id)
        {
            Tarefas? task = BuscarTarefaPorId(id);

            if(task != null)
            {
                tarefas.Remove(task);
                return true;
            }

            return false;
        }
    }
}