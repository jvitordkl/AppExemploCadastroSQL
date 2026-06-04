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
    public partial class FormConsulta : Form
    {
        List<Pessoa> listaPessoa = new List<Pessoa>();
        public FormConsulta()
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
            foreach (var item in listaPessoa)
            {
                dtTabela.Rows.Add(item.Id,
                                  item.Nome,
                                  item.Cpf,
                                  item.Rg,
                                  item.Email);
            }
        }

        private void btPesquisa_Click(object sender, EventArgs e)
        {
            var pasta = new XLWorkbook("C:\\Users\\Vitor\\Downloads\\AppExemploCadastro\\pessoas.xlsx");

            var plan = pasta.Worksheet(1); //Selecionei a planilha 1
            int qtdLinha = plan.RowsUsed().Count();
            int linhaLivre = qtdLinha + 1;

            List<Pessoa> listaFiltrada = listaPessoa.Where(x => x.Nome == txtNome.Text.ToString()).ToList();

            dtTabela.Rows.Clear();

            if (txtNome.Text.ToString() == "") // Se a barra de pesquisa estiver vazia voltara para a lista padrão
            {
                dtTabela.Rows.Clear();
                foreach (var item in listaPessoa)
                {
                    dtTabela.Rows.Add(item.Id,
                                      item.Nome,
                                      item.Cpf,
                                      item.Rg,
                                      item.Email);
                }
            }
            else
            {
                foreach (var item in listaFiltrada)
                {
                    dtTabela.Rows.Add(item.Id,
                                      item.Nome,
                                      item.Cpf,
                                      item.Rg,
                                      item.Email);
                }
            }
        }
    }
}
