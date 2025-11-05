using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeJefeso
{
    internal class select
    {

        public void ListarAluno()
        {

            string conexaoString = "server=127.0.0.1;uid = root;pwd = ;Database=alunos;port=3306";



            try
            {
                MySqlConnection conexao = new MySqlConnection(conexaoString);
                conexao.Open();
                Console.WriteLine("Conexão aberta com sucesso!");

                string sqlSelect = "SELECT Id, Nome, Idade FROM alunos";
                MySqlCommand cmd = new MySqlCommand(sqlSelect, conexao);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["Id"]);
                    string nome = reader.GetString("Nome");
                    int idade = Convert.ToInt32(reader["Idade"]);
                    Console.WriteLine($"ID: {id} Nome: {nome} Idade: {idade}");
                }
                reader.Close();
                conexao.Close();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Erro ao conectar: {ex.Message}");
            }
        }



    }
}
