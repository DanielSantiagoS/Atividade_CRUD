using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeJefeso
{
    internal class delete
    {
        public void deletar()
        {
            string conexaoString = "server=127.0.0.1;uid = root;pwd = ;Database=alunos;port=3306";

            try
            {
                MySqlConnection conexao = new MySqlConnection(conexaoString);
                conexao.Open();
                Console.WriteLine("conexao aberta");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"erro: {ex.Message}");
            }

            Console.WriteLine("digite o id para excluir");
           int idex = int.Parse(Console.ReadLine());

            string sqlDelete = "DELETE FROM alunos WHERE Id=@id";
             MySqlCommand cmd = new MySqlCommand(sqlDelete);
            cmd.Parameters.AddWithValue("@id", idex);
            int removidos = cmd.ExecuteNonQuery();
            Console.WriteLine($"{removidos} registro(s) excluído(s).");



        }
    }
}
