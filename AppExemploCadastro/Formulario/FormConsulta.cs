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
    public partial class FormConsulta : Form
    {
        List<Pessoa> listaPessoas = new List<Pessoa>();
        public FormConsulta()
        {
            InitializeComponent();
            PessoaContext context = new PessoaContext(); // Preparou conexão
            listaPessoas = context.ListarPessoa(); // Conectou ao banco de dados
            dtTabela.DataSource = listaPessoas.ToList();
        }

        private void btPesquisa_Click(object sender, EventArgs e)
        {
            var selecao = listaPessoas.Where(p => p.Nome.Contains(txtNome.Text)).ToList();
            dtTabela.DataSource = selecao.ToList();
        }
    }
}
