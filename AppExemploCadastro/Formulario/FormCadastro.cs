using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppExemploCadastro.Models;
using AppExemploCadastro.Contexto;

namespace AppExemploCadastro.Formulario
{
    public partial class FormCadastro : Form
    {
        public FormCadastro()
        {
            InitializeComponent();
        }

        private void Limpar()
        {
            txtNome.Clear();
            txtCpf.Clear();
            txtRegistroGeral.Clear();
            txtEmail.Clear();
            txtNome.Select();
        }
        private void btCancelar_Click(object sender, EventArgs e)
        {
            Limpar();
        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            Pessoa pessoa = new Pessoa();
            pessoa.Nome = txtNome.Text.ToString();
            pessoa.Cpf = txtCpf.Text.ToString();
            pessoa.RegistroGeral = txtRegistroGeral.Text.ToString();
            pessoa.Email = txtEmail.Text.ToString();
            // Chamar a classe contexto para inserir os dados no Banco MySql
            PessoaContext context = new PessoaContext();
            context.InserirPessoa(pessoa);
            MessageBox.Show("Salvo com Sucesso!", "ADS IFRO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Limpar();
        }
    }
}
