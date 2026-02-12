using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpfsnookbarsystem
{
    internal class ProdutosDaComandaDAO
    {
        public static List<ProdutosDaComanda> BuscarPorComanda(int codigoComanda)
        {
            List<ProdutosDaComanda> lista = new List<ProdutosDaComanda>();

            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = @"
            SELECT 
                produtos.nome,
                produtos_da_comanda.codigo,
                produtos_da_comanda.codigo_comanda,
                produtos_da_comanda.codigo_produto,
                produtos_da_comanda.quantidade,
                produtos_da_comanda.valor
            FROM produtos_da_comanda
            INNER JOIN produtos 
                ON produtos_da_comanda.codigo_produto = produtos.codigo
            WHERE produtos_da_comanda.codigo_comanda = @codigo;
        ";

                MySqlCommand comando = new MySqlCommand(query, connection);
                comando.Parameters.AddWithValue("@codigo", codigoComanda);

                MySqlDataReader dr = comando.ExecuteReader();

                while (dr.Read())
                {
                    ProdutosDaComanda item = new ProdutosDaComanda();

                    item.Codigo = dr.GetInt32("codigo");
                    item.CodigoComanda = dr.GetInt32("codigo_comanda");
                    item.CodigoProduto = dr.GetInt32("codigo_produto");
                    item.NomeProduto = dr.GetString("nome");
                    item.Quantidade = dr.GetInt32("quantidade");
                    item.ValorUnitario = dr.GetDecimal("valor");
                    item.ValorTotal = item.Quantidade * item.ValorUnitario;

                    lista.Add(item);
                }
            }

            return lista;
        }

        public static decimal SomarTotalDaComanda(int codigoComanda)
        {
            decimal total = 0;

            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = @"
            SELECT quantidade, valor 
            FROM produtos_da_comanda
            WHERE codigo_comanda = @codigo;
        ";

                MySqlCommand comando = new MySqlCommand(query, connection);
                comando.Parameters.AddWithValue("@codigo", codigoComanda);

                MySqlDataReader dr = comando.ExecuteReader();

                while (dr.Read())
                {
                    int qtd = dr.GetInt32("quantidade");
                    decimal valorUnit = dr.GetDecimal("valor");

                    total += qtd * valorUnit;
                }
            }

            return total;
        }

        public static void AdicionarNaComanda(int codigoComanda, int codigoProduto, decimal valor)
        {
            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                // 1️⃣ Primeiro verifica se o produto já está na comanda
                string query = "select quantidade from produtos_da_comanda where codigo_comanda = @comanda and codigo_produto = @produto;";

                MySqlCommand comando = new MySqlCommand(query, connection);
                comando.Parameters.AddWithValue("@comanda", codigoComanda);
                comando.Parameters.AddWithValue("@produto", codigoProduto);

                object resultado = comando.ExecuteScalar();

                // 2️⃣ Se já existe → Aumenta quantidade
                if (resultado != null)
                {
                    int quantidadeAtual = Convert.ToInt32(resultado);
                    int novaQuantidade = quantidadeAtual + 1;

                    string updateQuery = "update produtos_da_comanda set quantidade = @qtd where codigo_comanda = @comanda AND codigo_produto = @produto;";

                    MySqlCommand updateComando = new MySqlCommand(updateQuery, connection);
                    updateComando.Parameters.AddWithValue("@qtd", novaQuantidade);
                    updateComando.Parameters.AddWithValue("@comanda", codigoComanda);
                    updateComando.Parameters.AddWithValue("@produto", codigoProduto);

                    updateComando.ExecuteNonQuery();
                }
                else
                {
                    // 3️⃣ Se não existe → Insere novo produto na comanda
                    string insertQuery = "insert into produtos_da_comanda(codigo_comanda, codigo_produto, quantidade, valor) values (@comanda, @produto, 1, @valor);";

                    MySqlCommand insertComando = new MySqlCommand(insertQuery, connection);
                    insertComando.Parameters.AddWithValue("@comanda", codigoComanda);
                    insertComando.Parameters.AddWithValue("@produto", codigoProduto);
                    insertComando.Parameters.AddWithValue("@valor", valor);

                    insertComando.ExecuteNonQuery();
                }
            }


        }

        public static void RemoverQuantidade(int codigoProduto, int quantidade)
        {
            using (MySqlConnection connection = ConnectionFactory.GetConnection())
            {
                string query = "update produtos_da_comanda set quantidade = quantidade - @quantidade where codigo_produto = @codigo";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@quantidade", quantidade);
                cmd.Parameters.AddWithValue("@codigo", codigoProduto);

                cmd.ExecuteNonQuery();

                // excluir linha caso zere
                string limpar =
                    "delete from produtos_da_comanda where codigo_produto = @codigo and quantidade <= 0";

                MySqlCommand cmd2 = new MySqlCommand(limpar, connection);
                cmd2.Parameters.AddWithValue("@codigo", codigoProduto);
                cmd2.ExecuteNonQuery();
            }
        }







    }
}