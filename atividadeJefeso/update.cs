using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeJefeso
{
    internal class update
    {
        public void ali()
        {
            string conexaoString = "server=127.0.0.1;uid = root;pwd = ;Database=alunos;port=3306";


            Console.WriteLine("digite o novo nome");
            string novoNome = Console.ReadLine();
            Console.WriteLine("digite a nova idade");
            int novaidade = int.Parse(Console.ReadLine());
            Console.WriteLine("digite o novo id");
            int novoid = int.Parse(Console.ReadLine());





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
            string sqlUpdate = "UPDATE alunos SET Nome=@nome, Idade=@idade";
             MySqlCommand cmd = new MySqlCommand(sqlUpdate);
            cmd.Parameters.AddWithValue("@nome", novoNome);
            cmd.Parameters.AddWithValue("@idade", novaidade);
            cmd.Parameters.AddWithValue("@id", novoid);
            int alterados = cmd.ExecuteNonQuery();
            Console.WriteLine($"{alterados} registro(s) atualizado(s).");

        }
    }
}