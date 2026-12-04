using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GerenciamentoAcademia
{
    public partial class FormsAlunos : Form
    {
        //Lista para guardar os alunos cadastrados
        //coloca Aluno entre <> pra dizer que só entram objetos do tipo aluno
        private List<Aluno> _alunos = new List<Aluno>();
        public FormsAlunos()
        {
            InitializeComponent();
        }

        //Aqui apaga o que está escrito nas caixas de texto
        private void LimparCampos()
        {
            txtNome.Clear();
            txtCpf.Clear();
            txtTelefone.Clear();
            cmbObjetivo.SelectedIndex = -1; // -1 = nenhuma opção escolhida
            txtNome.Focus(); //para o cursor voltar pro Nome
        }

        //Refaz a lista da tela a partir da lista _alunos
        //o FOREACH significa: para cada aluno dentro da lista
        private void AtualizarLista()
        {
            lstAlunos.Items.Clear();
            foreach (Aluno aluno in _alunos)
            {
                lstAlunos.Items.Add(aluno.ObterResumo());
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            //try tenta executar, se der erro entra o catch
            //com isso nao precisa fechar o programa, ele continua com o tratamento de erros
            try
            {
                //Cria o aluno, se cpf ou nome estiverem vazios
                //aparece o erro que cai no catch 
                Aluno novo = new Aluno(txtNome.Text, txtCpf.Text,
                    txtTelefone.Text, cmbObjetivo.Text);

                _alunos.Add(novo); //armazena na lsta
                AtualizarLista(); //exibe na tela
                LimparCampos(); //limpa os campos 

                MessageBox.Show("Aluno cadastrado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dados inválidos!");
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            // Reaproveita o método que já tá pronto
            LimparCampos();
        }

        private void lstAlunos_SelectedIndexChanged(object sender, EventArgs e)
        {
            //SelectIndex é a posição do item clicado na lista
            //se nao tiver nada selecionado a pssicao é -1 
            if (lstAlunos.SelectedIndex < 0)
                return;

            //a mesma posicao que tiver na tela, é a que esta dentro de _alunos
            //isso pq o método AtualizarLista mostra os alunos na mesma ordem

            Aluno selecionado = _alunos[lstAlunos.SelectedIndex];

            txtNome.Text = selecionado.Nome;
            txtCpf.Text = selecionado.Cpf;
            txtTelefone.Text = selecionado.Telefone;
            cmbObjetivo.Text = selecionado.Objetivo;
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            //se nao tiver nenhum aluno selecionado na lista
            //aparece aviso e sai
            if (lstAlunos.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione um aluno na lista para excluir");
                return;
            }

            //aqui a gente pede confirmação do usuário antes de apagar
            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este aluno?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo);

            if (resposta == DialogResult.Yes)
            {
                _alunos.RemoveAt(lstAlunos.SelectedIndex); //para remover da lista
                AtualizarLista(); //atualiza a tela
                LimparCampos(); //limpa os campos
            }
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (lstAlunos.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione um aluno na lista para alterar.");
                return;
            }

            try
            {
                //pega o aluno que está selecionado na lista
                Aluno selecionado = _alunos[lstAlunos.SelectedIndex];

                //atualiza os dados do aluno, pelos novos que estão nas caixas
                //os sets que criei antes validam se os campos estão vazios e mostra o erro.
                selecionado.Nome = txtNome.Text;
                selecionado.Cpf = txtCpf.Text;
                selecionado.Telefone = txtTelefone.Text;
                selecionado.Objetivo = cmbObjetivo.Text;

                AtualizarLista();
                LimparCampos();

                MessageBox.Show("Aluno alterado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dados inválidos");
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            // abre a tela de listagem e envia a lista de alunos para ela
            FormListagem tela = new FormListagem(_alunos);
            tela.ShowDialog(); // trava a tela de trás até fechar esta
        }
    }
}
