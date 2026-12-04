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
        private List<Matricula> _matriculas = new List<Matricula>();
        public FormsAlunos()
        {
            InitializeComponent();
            lstAlunos.HorizontalScrollbar = true; // barra de rolagem lateral na lista
            // planos da academia (objetos da classe Plano; o "m" indica número decimal)
            cmbPlano.Items.Add(new Plano("Mensal", 99.90m));
            cmbPlano.Items.Add(new Plano("Trimestral", 269.90m));
            cmbPlano.Items.Add(new Plano("Anual", 899.90m));
            // instrutores da academia (nomes de exemplo)
            // um instrutor especializado em cada objetivo (nomes e especialidades em ordem alfabética)
            cmbInstrutor.Items.Add(new Instrutor("Ana Ribeiro", "11111111111", "35999990001", "Aeróbico"));
            cmbInstrutor.Items.Add(new Instrutor("Bruno Carvalho", "22222222222", "35999990002", "Condicionamento físico"));
            cmbInstrutor.Items.Add(new Instrutor("Carla Mendes", "33333333333", "35999990003", "Emagrecimento"));
            cmbInstrutor.Items.Add(new Instrutor("Diego Martins", "44444444444", "35999990004", "Hipertrofia"));
            cmbInstrutor.Items.Add(new Instrutor("Elisa Barbosa", "55555555555", "35999990005", "Mobilidade"));
            cmbInstrutor.Items.Add(new Instrutor("Fábio Nogueira", "66666666666", "35999990006", "Reabilitação"));

        }

        //Aqui apaga o que está escrito nas caixas de texto
        private void LimparCampos()
        {
            txtNome.Clear();
            txtCpf.Clear();
            txtTelefone.Clear();
            cmbObjetivo.SelectedIndex = -1; // -1 = nenhuma opção escolhida
            cmbPlano.SelectedIndex = -1;
            cmbInstrutor.SelectedIndex = -1;
            txtNome.Focus(); //para o cursor voltar pro Nome
        }

        //Refaz a lista da tela a partir da lista _alunos
        //o FOREACH significa: para cada aluno dentro da lista
        private void AtualizarLista()
        {
            lstAlunos.Items.Clear();
            foreach (Aluno aluno in _alunos)
            {
                // procura a matrícula deste aluno para descobrir o plano dele
                Matricula? matricula = _matriculas.FirstOrDefault(m => m.Aluno == aluno);
                string plano = matricula != null ? matricula.Plano.Nome : "Sem plano";

                string instrutor = aluno.Instrutor != null ? aluno.Instrutor.Nome : "Sem instrutor";
                lstAlunos.Items.Add(aluno.ObterResumo() + " | Plano: " + plano + " | Instrutor: " + instrutor);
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
                // não deixa cadastrar dois alunos com o mesmo CPF
                if (_alunos.Any(a => a.Cpf == txtCpf.Text))
                    throw new ArgumentException("Já existe um aluno cadastrado com este CPF.");
                Aluno novo = new Aluno(txtNome.Text, txtCpf.Text,
                    txtTelefone.Text, cmbObjetivo.Text);
                // se nenhum plano foi escolhido, avisa o usuário
                if (cmbPlano.SelectedItem == null)
                    throw new ArgumentException("Selecione um plano para o aluno.");

                // pega o plano escolhido e cria a matrícula ligando o aluno ao plano
                Plano plano = (Plano)cmbPlano.SelectedItem;
                Matricula matricula = new Matricula(novo, plano);

                // o instrutor também é obrigatório
                if (cmbInstrutor.SelectedItem == null)
                    throw new ArgumentException("Selecione um instrutor para o aluno.");
                novo.Instrutor = (Instrutor)cmbInstrutor.SelectedItem;

                _alunos.Add(novo);
                _matriculas.Add(matricula);
                AtualizarLista();
                LimparCampos();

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
            // mostra o plano do aluno selecionado
            Matricula? matricula = _matriculas.FirstOrDefault(m => m.Aluno == selecionado);
            if (matricula != null)
                cmbPlano.SelectedItem = matricula.Plano;
            cmbInstrutor.SelectedItem = selecionado.Instrutor;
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
                Aluno removido = _alunos[lstAlunos.SelectedIndex];

                // não apaga a matrícula: só cancela e guarda o histórico (método Cancelar da classe Matricula)
                Matricula? matricula = _matriculas.FirstOrDefault(m => m.Aluno == removido);
                if (matricula != null)
                    matricula.Cancelar();

                _alunos.RemoveAt(lstAlunos.SelectedIndex);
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

                // não deixa trocar o CPF por um que já pertence a outro aluno
                if (_alunos.Any(a => a != selecionado && a.Cpf == txtCpf.Text))
                    throw new ArgumentException("Já existe outro aluno com este CPF.");

                //atualiza os dados do aluno, pelos novos que estão nas caixas
                //os sets que criei antes validam se os campos estão vazios e mostra o erro.
                selecionado.Nome = txtNome.Text;
                selecionado.Cpf = txtCpf.Text;
                selecionado.Telefone = txtTelefone.Text;
                selecionado.Objetivo = cmbObjetivo.Text;
                // atualiza também o plano da matrícula desse aluno
                Matricula? matricula = _matriculas.FirstOrDefault(m => m.Aluno == selecionado);
                if (matricula != null && cmbPlano.SelectedItem != null)
                    matricula.Plano = (Plano)cmbPlano.SelectedItem;
                if (cmbInstrutor.SelectedItem != null)
                    selecionado.Instrutor = (Instrutor)cmbInstrutor.SelectedItem;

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
