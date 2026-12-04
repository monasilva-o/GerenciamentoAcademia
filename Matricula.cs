using System;

namespace GerenciamentoAcademia
{
    // cada matricula tem um aluno e tem um plano 
    // se chama composição, uma classe guarda outras dentro dela
    public class Matricula
    {
        private Aluno _aluno;
        private Plano _plano;
        private DateTime _dataInicio;
        private bool _ativa;

        public Aluno Aluno
        {
            get { return _aluno; }
            set
            {
                if (value == null)
                    throw new ArgumentException("Selecione a matricula referente a este aluno..");
                _aluno = value;
            }
        }

        public Plano Plano
        {
            get { return _plano; }
            set
            {
                if (value == null)
                    throw new ArgumentException("Selecione o plano referente a esta matrícula.");
                _plano = value;
            }
        }

        public DateTime DataInicio
        {
            get { return _dataInicio; }
            set { _dataInicio = value; }
        }

        public bool Ativa
        {
            get { return _ativa; }
        }

        public Matricula(Aluno aluno, Plano plano)
        {
            Aluno = aluno;
            Plano = plano;
            DataInicio = DateTime.Now; // data e hora de agora
            _ativa = true;             // toda matrícula inicia sendo ativa
        }

        //Aqui para não apagar a matricula, só deixa ela inativa e mantém o histórico caso o aluno queira voltar
        public void Cancelar()
        {
            _ativa = false;
        }

        public override string ToString()
        {
            string situacao = _ativa ? "Ativa" : "Cancelada";
            return Aluno.Nome + " | " + Plano.Nome + " | " + situacao;
        }
    }
}