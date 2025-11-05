using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeJefeso
{
    internal class somatorios
    {
        public void count()
        {
            string conexaoString = "server=127.0.0.1;uid = root;pwd = ;Database=alunos;port=3306";

            try
            {
                MySqlConnection conexao = new MySqlConnection(conexaoString);
                conexao.Open();
                Console.WriteLine("conexao aberta");
                string sqlCount = "SELECT COUNT(*) FROM alunos";
                MySqlCommand cmd = new MySqlCommand(sqlCount, conexao);
                object resposta = cmd.ExecuteScalar();
                int total = Convert.ToInt32(resposta);
                Console.WriteLine($"Total de alunos cadastrados: {total}");

            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"erro: {ex.Message}");
            }



            
           


        }
    }
}
