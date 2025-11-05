using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;

namespace atividadeJefeso
{
    internal class Program
    {
        static void Main(string[] args)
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
            select se = new select();
            somatorios so = new somatorios();
            delete del = new delete();
            update up = new update();



            bool encerrar = false;
            while (!encerrar)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1 - listar");
                Console.WriteLine("2 - somatorios");
                Console.WriteLine("3 - deletar");
                Console.WriteLine("4 - uptade");
                Console.WriteLine("q - Sair");
                Console.Write("Escolha: ");
                string opc = Console.ReadLine();

               

                switch (opc)

                {
                    case "1":
                        se.ListarAluno();
                        break;

                    case "2":
                        so.count();
                        break;

                    case "3":
                        del.deletar();
                        break;

                    case "4":
                        up.ali();
                        break;

                    case "q":
                        encerrar = true;
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }




    }
    }

