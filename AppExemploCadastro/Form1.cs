using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppExemploCadastro.Formulario;

namespace AppExemploCadastro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btCadastro_Click(object sender, EventArgs e)
        {
            FormCadastro formCadastro = new FormCadastro();
            formCadastro.ShowDialog();
        }

        private void btLista_Click(object sender, EventArgs e)
        {
            FormLista formLista = new FormLista();
            formLista.ShowDialog();
        }

        private void btConsulta_Click(object sender, EventArgs e)
        {
            FormConsulta formConsulta = new FormConsulta();
            formConsulta.ShowDialog();
        }

        private void btConsultaLista_Click(object sender, EventArgs e)
        {
            FormConsultaComb formConsultaComb = new FormConsultaComb();
            formConsultaComb.ShowDialog();
        }
    }
}
