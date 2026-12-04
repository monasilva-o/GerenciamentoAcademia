using System;
using System.Security.Permissions;

namespace GerenciamentoAcademia
{
    //Cria uma Pessoa
    public abstract class Pessoa
    {
        //Atributos privados
        private string _nome = string.Empty;
        private string _cpf = string.Empty;
        private string _telefone = string.Empty;

        //Propriedades e encapsulamento
        public string Nome
        {
            get { return _nome; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O campo Nome não pode ficar vazio.");
                _nome = value;
            }
        }
        public string Cpf
        {
            get { return _cpf; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O campo CPF não pode ficar vazio");
                _cpf = value;
            }
        }
        public string Telefone
        {
            get { return _telefone; }
            set { _telefone = value; }
        }

        public Pessoa(string nome, string cpf, string telefone)
        {
            Nome = nome;
            Cpf = cpf;
            Telefone = telefone;
        }
        
        //Polimorfismo
        public abstract string ObterResumo();
    }
}