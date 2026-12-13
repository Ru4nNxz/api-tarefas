namespace Tasks.Models
{
    public class Tarefas
    {
        public int IdTarefa {get; set; }
        public string NomeTarefa {get; set; }
        public DateTime DataCriacao {get; set;}
        public string Status {get; set; }


        public Tarefas(int IdTarefa, string NomeTarefa, string Status)
        {
            this.IdTarefa = IdTarefa;
            this.NomeTarefa = NomeTarefa;
            DataCriacao = DateTime.Now;
            this.Status = Status;
        }

    }
}