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
using ClosedXML.Excel;

namespace AppExemploCadastro.Formulario
{
    public partial class FormCadastro : Form
    {
        public FormCadastro()
        {
            InitializeComponent();
        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            var pasta = new XLWorkbook("C:\\Users\\Vitor\\Downloads\\AppExemploCadastro\\pessoas.xlsx");

            var plan = pasta.Worksheet(1); //Selecionei a planilha 1
            int qtdLinha = plan.RowsUsed().Count();
            int linhaLivre = qtdLinha + 1;

            Pessoa pessoa = new Pessoa();
            pessoa.Id = qtdLinha;
            pessoa.Nome = txtNome.Text.ToString();
            pessoa.Cpf = txtCpf.Text.ToString();
            pessoa.Rg = txtRegistroGeral.Text.ToString();
            pessoa.Email = txtEmail.Text.ToString();

            plan.Cell(linhaLivre,1).Value = pessoa.Id;
            plan.Cell(linhaLivre, 2).Value = pessoa.Nome;
            plan.Cell(linhaLivre, 3).Value = pessoa.Cpf;
            plan.Cell(linhaLivre, 4).Value = pessoa.Rg;
            plan.Cell(linhaLivre, 5).Value = pessoa.Email;

            pasta.Save();

            Limpar();
            MessageBox.Show("Cadastro realizado com sucesso",
                            "ADS",
                            MessageBoxButtons.OK);
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            Limpar();
        }

        private void Limpar()
        {
            txtNome.Clear();
            txtCpf.Clear();
            txtRegistroGeral.Clear();
            txtEmail.Clear();
            txtNome.Select();
        }
    }
}
