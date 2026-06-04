using AppExemploCadastro.Models;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppExemploCadastro.Formulario
{
    public partial class FormConsultaComb : Form
    {
        List<Pessoa> listaPessoa = new List<Pessoa>();
        int cont = 0;
        public FormConsultaComb()
        {
            InitializeComponent();

            var pasta = new XLWorkbook("C:\\Users\\Vitor\\Downloads\\AppExemploCadastro\\pessoas.xlsx");

            var plan = pasta.Worksheet(1); //Selecionei a planilha 1
            int qtdLinha = plan.RowsUsed().Count();
            int linhaLivre = qtdLinha + 1;

            for (int i = 2; i < qtdLinha + 1; i++)
            {
                Pessoa pessoa = new Pessoa();
                pessoa.Id = Convert.ToInt32(plan.Cell(i, 1).Value.ToString());
                pessoa.Nome = plan.Cell(i, 2).Value.ToString();
                pessoa.Cpf = plan.Cell(i, 3).Value.ToString();
                pessoa.Rg = plan.Cell(i, 4).Value.ToString();
                pessoa.Email = plan.Cell(i, 5).Value.ToString();

                listaPessoa.Add(pessoa);
            }

            cbPessoas.DataSource = listaPessoa.OrderBy(x => x.Nome).ToList();
            cbPessoas.DisplayMember = "Nome";
            cbPessoas.SelectedIndex = -1;
        }

        private void cbPessoas_SelectedIndexChanged(object sender, EventArgs e)
        {
            int linhaSelecionada = cbPessoas.SelectedIndex;
            cont++;

            if (linhaSelecionada > -1 && cont > 1)
            {
                var pessoa = listaPessoa.OrderBy(x => x.Nome).ToList()[linhaSelecionada];
                txtNome.Text = pessoa.Nome;
                txtCpf.Text = pessoa.Cpf;
                txtRegistroGeral.Text = pessoa.Rg;
                txtEmail.Text = pessoa.Email;
            }
        }
    }
}
