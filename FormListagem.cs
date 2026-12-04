using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GerenciamentoAcademia
{
    public partial class FormListagem : Form
    {
        // guarda a lista de alunos que vem da tela de cadastro
        private List<Aluno> _alunos;

        // o construtor recebe a lista de alunos como parâmetro
        public FormListagem(List<Aluno> alunos)
        {
            InitializeComponent();
            _alunos = alunos;

            // deixa a tabela só para consulta (não dá para digitar nela)
            dgvAlunos.ReadOnly = true;
            dgvAlunos.AllowUserToAddRows = false;
            dgvAlunos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlunos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // opções do filtro
            cmbFiltro.Items.AddRange(new object[] { "Todos", "Emagrecimento",
                "Hipertrofia", "Aeróbico", "Condicionamento físico",
                "Mobilidade", "Reabilitação" });
            cmbFiltro.SelectedIndex = 0; // começa em "Todos"

            AtualizarTabela();

            // muda a ordem das colunas na tabela
            dgvAlunos.Columns["Nome"].DisplayIndex = 0;
            dgvAlunos.Columns["Cpf"].DisplayIndex = 1;
            dgvAlunos.Columns["Telefone"].DisplayIndex = 2;
            dgvAlunos.Columns["Objetivo"].DisplayIndex = 3;

            // sempre que o usuário trocar o filtro, a tabela se atualiza
            cmbFiltro.SelectedIndexChanged += (s, e) => AtualizarTabela();
        }

        private void AtualizarTabela()
        {
            // OrderBy = ordena por objetivo; ThenBy = em caso de empate, ordena por nome
            List<Aluno> lista = _alunos.OrderBy(a => a.Objetivo)
                                       .ThenBy(a => a.Nome)
                                       .ToList();

            // Where = filtra: se não for "Todos", fica só com o objetivo escolhido
            if (cmbFiltro.Text != "Todos")
                lista = lista.Where(a => a.Objetivo == cmbFiltro.Text).ToList();

            dgvAlunos.DataSource = lista; // mostra na tabela
        }
    }
}