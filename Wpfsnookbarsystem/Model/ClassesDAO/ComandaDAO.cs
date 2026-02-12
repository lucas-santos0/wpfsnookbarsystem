using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Wpfsnookbarsystem
{
    internal class ComandaDAO
    {
        // Logica para aparecer lista de todas as comandas do banco
        public static List<Comanda> BuscarTodas()
        {
            List<Comanda> lista = new List<Comanda>();

            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = "select codigo, cliente, criacao from comandas order by criacao desc";
                MySqlCommand comando = new MySqlCommand(query, connection);
                MySqlDataReader dr = comando.ExecuteReader();

                while (dr.Read())
                {
                    Comanda comanda = new Comanda();
                    {
                        comanda.Codigo = dr.GetInt32("codigo");
                        comanda.Cliente = dr.GetString("cliente");
                        comanda.Criacao = dr.GetDateTime("criacao");
                    }
                    ;

                    lista.Add(comanda);
                }
            }
            return lista;
        }

        public static void Criar(Comanda comanda)
        {
            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = "insert into comandas(cliente, criacao) values (@nome, @criacao)";
                MySqlCommand comando = new MySqlCommand(query, connection);
                comando.Parameters.AddWithValue("@nome", comanda.Cliente);
                comando.Parameters.AddWithValue("@criacao", comanda.Criacao);

                comando.ExecuteNonQuery();
            }


        }

        public static void Deletar(int comanda)
        {
            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = "delete from comandas where codigo = @codigo";
                MySqlCommand comando = new MySqlCommand(query, connection);
                comando.Parameters.AddWithValue("@codigo", comanda);

                comando.ExecuteNonQuery();
            }


        }
    }
}
