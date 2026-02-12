using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpfsnookbarsystem
{
    internal class ProdutoDAO
    {
        //logica para aparecer a lista de todos os produtos do banco

        public static List<Produto> BuscarTodos()
        {
            List<Produto> lista = new List<Produto>();

            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = "select codigo, nome, valor from produtos order by nome asc";
                MySqlCommand comando = new MySqlCommand(query, connection);
                MySqlDataReader dr = comando.ExecuteReader();

                while (dr.Read())
                {
                    Produto produto = new Produto();
                    {
                        produto.Codigo = dr.GetInt32("codigo");
                        produto.Nome = dr.GetString("nome");
                        produto.Valor = Convert.ToDecimal(dr["valor"]);

                    }
                    ;

                    lista.Add(produto);
                }
            }
            return lista;
        }

        //codigo mostrar dados do produto na tela EditarProduto
        public static Produto CarregarDadosProduto(int codigo)
        {
            Produto produto = null;

            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = "select codigo, nome, valor from produtos where codigo = @codigo";

                MySqlCommand comando = new MySqlCommand(query, connection);
                comando.Parameters.AddWithValue("@codigo", codigo);

                using (MySqlDataReader dr = comando.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        produto = new Produto()
                        {
                            Codigo = dr.GetInt32("codigo"),
                            Nome = dr.GetString("nome"),
                            Valor = dr.GetDecimal("valor")
                        };
                    }
                }
            }

            return produto;
        }


        // codigo para adicionar produtos
        public static void Adicionar(Produto produto)
        {
            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = "insert into produtos(nome, valor) values (@nome, @valor)";
                MySqlCommand comando = new MySqlCommand(query, connection);
                comando.Parameters.AddWithValue("@nome", produto.Nome);
                comando.Parameters.AddWithValue("@valor", produto.Valor);

                comando.ExecuteNonQuery();
            }


        }


        //codigo para atualizar os campos
        public static void Atualizar(Produto produto)
        {
            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = "update produtos set nome = @nome, valor = @valor where codigo = @codigo";
                MySqlCommand comando = new MySqlCommand(query, connection);
                comando.Parameters.AddWithValue("@nome", produto.Nome);
                comando.Parameters.AddWithValue("@valor", produto.Valor);
                comando.Parameters.AddWithValue("@codigo", produto.Codigo);

                comando.ExecuteNonQuery();
            }


        }

        public static void Deletar(Produto produto)
        {
            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = "delete from produtos where codigo = @codigo";
                MySqlCommand comando = new MySqlCommand(query, connection);
                comando.Parameters.AddWithValue("@codigo", produto.Codigo);

                comando.ExecuteNonQuery();
            }


        }



    }
}
