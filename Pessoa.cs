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
                    throw new ArgumentException("O campo CPF não pode ficar vazio.");

                // All(char.IsDigit) confere se TODOS os caracteres são números
                if (!value.All(char.IsDigit) || value.Length != 11)
                    throw new ArgumentException("O CPF deve ter 11 números, sem pontos nem traços.");

                _cpf = value;
            }
        }
        public string Telefone
        {
            get { return _telefone; }
            set
            {
                // o telefone é opcional, mas se for preenchido precisa ter só números (DDD + número)
                if (!string.IsNullOrWhiteSpace(value))
                {
                    if (!value.All(char.IsDigit) || value.Length < 10 || value.Length > 11)
                        throw new ArgumentException("O telefone deve ter 10 ou 11 números (com DDD), sem espaços nem traços.");
                }
                _telefone = value;
            }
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