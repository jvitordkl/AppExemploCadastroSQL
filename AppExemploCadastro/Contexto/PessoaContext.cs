using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms; // Para ter acesso ao menssageBox
using MySql.Data.MySqlClient; // Para trabalhar com as classes de conexão com o banco de dados Mysql
using AppExemploCadastro.Models;

namespace AppExemploCadastro.Contexto
{
    public class PessoaContext
    {
        private string dados_conexao;
        private MySqlConnection conexao = null;

        // Método construtor para carregar as informações dentro do objeto "conexao" para conectar ao banco MySql   
        public PessoaContext()
        {
            dados_conexao = "server=localhost; port=3306;database=bdpessoa;user=root;password=root; Persist Security Info = False;Connect Timeout = 300;";
            conexao = new MySqlConnection(dados_conexao); // Conexão preparada => objeto criado e pronto para conectar ao banco de dados
        } // Fim do Construtor

        //Método para inserir uma nova pessoa no banco MySql
        public void InserirPessoa(Pessoa pessoa)
        {
            string sql = "INSERT INTO PESSOA (nome,cpf,registrogeral,email) VALUES (@nome,@cpf,@registrogeral,@email)"; //comando enviado para inserir uma pessoa no banco MySql
            try
            {
                MySqlCommand comando = new MySqlCommand(sql,conexao);
                comando.Parameters.AddWithValue("@nome",pessoa.Nome);
                comando.Parameters.AddWithValue("@cpf", pessoa.Cpf);
                comando.Parameters.AddWithValue("@registrogeral", pessoa.RegistroGeral);
                comando.Parameters.AddWithValue("@email", pessoa.Email);

                conexao.Open(); //Abrir portas do banco
                int linhasAfetadas = comando.ExecuteNonQuery(); //executa o comando e mostra quantas linhas foram afetadas
            }
            catch(Exception ex)
            {
                throw new Exception("Erro ao cadastrar uma nova pessoa");
            }
            finally
            {
                conexao.Close(); // Fecha o canal mesmo que ocorra erro no cadastro
            }
        }// Fim do método de InserirPessoa

        // Método para listar as pessoas cadastradas
        public List<Pessoa> ListarPessoa()
        {
            List<Pessoa> listaPessoaParaExportar = new List<Pessoa>(); // Para retornar a lista das pessoas cadastradas no banco MySql
            string sql = "SELECT * FROM pessoa"; // Comando de Consulta SQL para trazer todas as pessoas cadastradas
            try
            {
                MySqlCommand comando = new MySqlCommand(sql, conexao); // objeto responsável para realizar as ações no banco MySql
                conexao.Open(); // Abrir a porta para o banco para realizar a consulta
                MySqlDataReader dados = comando.ExecuteReader();

                // Laço responsável por percorrer todos os registros que estão dentro do objeto dados;
                while (dados.Read())
                {
                    Pessoa pessoa = new Pessoa();
                    pessoa.Id = Convert.ToInt32(dados["id"]);
                    pessoa.Nome = dados["nome"].ToString();
                    pessoa.Cpf = dados["cpf"].ToString();
                    pessoa.RegistroGeral = dados["registrogeral"].ToString();
                    pessoa.Email = dados["email"].ToString();
                    listaPessoaParaExportar.Add(pessoa);
                }
            }
            catch(Exception ex)
            {
                throw new Exception("Erro ao consultar a lista");
            }
            return listaPessoaParaExportar;
        }// Fim do método de listar Pessoas

        // Método para atualizar pessoas
        public void AtualizarPessoa(Pessoa pessoa)
        {
            // Comando SQL para atualizar os dados da pessoa
            string sql = "UPDATE pessoa SET nome = @nome, cpf = @cpf, registrogeral = @registrogeral, email = @email WHERE id = @id";

            try
            {
                MySqlCommand comando = new MySqlCommand(sql, conexao);

                //Adicionando parametros para evitar SQL Injection
                comando.Parameters.AddWithValue("@nome", pessoa.Nome);
                comando.Parameters.AddWithValue("@cpf", pessoa.Cpf);
                comando.Parameters.AddWithValue("@registrogeral", pessoa.RegistroGeral);
                comando.Parameters.AddWithValue("@email", pessoa.Email);
                comando.Parameters.AddWithValue("@id", pessoa.Id);

                conexao.Open();
                int linhasAfetadas = comando.ExecuteNonQuery();
                if (linhasAfetadas > 0)
                    MessageBox.Show("Pessoa atualizada com sucesso");
                else
                    MessageBox.Show("Nenhum registro foi atualizado. Verifique o ID informado");
            }
            catch(Exception ex)
            {
                throw new Exception("Erro ao atualizar a pessoa");
            }
            finally
            {
                conexao.Close(); // Fecha a conexão com o banco
            }
        }



    }// Fim da Classe
}// Fim do NameSpace
