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
    public partial class FormConsultaComb : Form
    {
        int contExc = 0;
        List<Pessoa> listaPessoas = new List<Pessoa>();
        public FormConsultaComb()
        {
            InitializeComponent();
            PessoaContext context = new PessoaContext(); // Preparou a conexao
            listaPessoas = context.ListarPessoa(); // Conectou e buscou no banco
            comboBox1.DataSource = listaPessoas.ToList();
            comboBox1.DisplayMember = "Nome";
            comboBox1.SelectedIndex = -1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var linhaSelect = comboBox1.SelectedIndex;
            if(linhaSelect > -1 && contExc > 0)
            {
                var pessoaSelect = listaPessoas[linhaSelect];
                txtNome.Text = pessoaSelect.Nome;
                txtCpf.Text = pessoaSelect.Cpf;
                txtRegistroGeral.Text = pessoaSelect.RegistroGeral;
                txtEmail.Text = pessoaSelect.Email;
            }
            contExc++;
        }
    }
}
