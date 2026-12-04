using System;

namespace GerenciamentoAcademia
{
    public class Plano
    {
        private string _nome = string.Empty;
        private decimal _valor;

        public string Nome
        {
            get { return _nome; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O campo Plano não pode ficar vazio.");
                _nome = value;
            }
        }
        
        //em #C usa "decimal" para dinheiro - evita erro de arredondamento que teria no double
        public decimal Valor
        {
            get { return _valor; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("O valoe do plano deve ser maior que zero.");
                _valor = value;
            }
        }

        public Plano(string nome, decimal valor)
        {
            Nome = nome;
            Valor = valor;
        }

        //usamos ToString para converter objeto em string e assim ser exibido ou lido
        public override string ToString()
        {
            //F2 são duas casas decimais para o valor
            return Nome + " - R$ " + Valor.ToString("F2");
        }
    }
}