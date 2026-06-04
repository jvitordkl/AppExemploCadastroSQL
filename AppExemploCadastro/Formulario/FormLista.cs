using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppExemploCadastro.Contexto;

namespace AppExemploCadastro.Formulario
{
    public partial class FormLista : Form
    {
        public FormLista()
        {
            InitializeComponent();
            PessoaContext context = new PessoaContext(); //Prepara a conexão com o banco
            dtTabela.DataSource = context.ListarPessoa(); // Busca no banco e inseri os dados no grid
        }
    }
}
