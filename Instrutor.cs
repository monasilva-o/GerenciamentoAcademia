namespace GerenciamentoAcademia
{
    //Instrutor também herda os atributos de Pessoa
    public class Instrutor : Pessoa
    {
        private string _especialidade = string.Empty;

        public string Especialidade
        {
            get { return _especialidade; }
            set { _especialidade = value; }
        }

        public Instrutor(string nome, string cpf, string telefone, string especialidade)
            : base(nome, cpf, telefone)
        {
            Especialidade = especialidade;
        }

        //Mesmo método de Aluno, polimorfismo
        public override string ObterResumo()
        {
            return "Instrutor: " + Nome + " | Especialidade: " + Especialidade;
        }

        public override string ToString()
        {
            return Nome + " (" + Especialidade + ")";
        }
    }
}