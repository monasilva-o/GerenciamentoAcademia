namespace GerenciamentoAcademia
{
    //dois pontos significam "herdam de" - aluno herda nome, cpf e telefone de Pessoa
    public class Aluno : Pessoa
    {
        private string _objetivo = string.Empty;

        public string Objetivo
        {
            get { return _objetivo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Selecione um objetivo para o aluno.");
                _objetivo = value;
            }
        }

        private Instrutor? _instrutor;

        public Instrutor? Instrutor
        {
            get { return _instrutor; }
            set { _instrutor = value; }
        }

        //: base() chama o construtor de Pessoa que preenche nome, cpf e tel
        public Aluno(string nome, string cpf, string telefone, string objetivo)
            : base(nome, cpf, telefone)
        {
            Objetivo = objetivo;
        }

        //Override reescreve o método abstrato de Pessoa
        public override string ObterResumo()
        {
            return "Aluno: " + Nome + " | Objetivo: " + Objetivo;
        }
    }
}