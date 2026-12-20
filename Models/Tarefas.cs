namespace Tasks.Models
{
    public class Tarefas
    {
        public int IdTarefa {get; private set; }
        public string NomeTarefa {get; private set; }
        public DateTime DataCriacao {get; private set;}
        public string Status {get; private set; }


        public Tarefas(int IdTarefa, string NomeTarefa, string Status)
        {

            if (String.IsNullOrWhiteSpace(NomeTarefa))
            {
                throw new ArgumentException("O nome da tarefa não pode ser vazio.");
            }

            if (String.IsNullOrWhiteSpace(Status))
            {
                throw new ArgumentException("O status não pode ser vazio.");
            }

            if(!Status.Equals("Pendente", StringComparison.OrdinalIgnoreCase) &&
            !Status.Equals("Em andamento", StringComparison.OrdinalIgnoreCase) &&
            !Status.Equals("Concluída", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Status inválido.");
            }

            this.IdTarefa = IdTarefa;
            this.NomeTarefa = NomeTarefa;
            DataCriacao = DateTime.Now;
            this.Status = Status;
        }


        public void Atualizar(string nomeTarefa, string status)
        {

            if (String.IsNullOrWhiteSpace(nomeTarefa))
            {

                throw new ArgumentException("O nome da tarefa não pode ser vazio.");
            
            }

            if (String.IsNullOrWhiteSpace(status))
            {
                throw new ArgumentException("O status não pode ser vazio.");
            }

            if(!status.Equals("Pendente", StringComparison.OrdinalIgnoreCase) &&
            !status.Equals("Em andamento", StringComparison.OrdinalIgnoreCase) &&
            !status.Equals("Concluída", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Status inválido.");
            }
            
            NomeTarefa = nomeTarefa;
            Status = status;
        }

    }
}