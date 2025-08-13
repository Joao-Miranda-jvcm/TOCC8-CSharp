using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NpgsqlTypes;
using WindowsFormsApp1.Model;

namespace WindowsFormsApp1.Repository
{
    //DAO -> Data Access Object
    public class ProdutoDAO
    {
        public int gravar(Produto obj)
        {
            Banco banco;
            int qtde = 0;
            try
            {
                banco = new Banco();
                banco.comando.CommandText =
                    "INSERT INTO produto (descricao, preco, datavalidade) " +
                    "VALUES (@descricao, @preco, @prazoValidade);";

                banco.comando.Parameters.Add("@descricao", NpgsqlDbType.Varchar).Value = obj.descricao;
                banco.comando.Parameters.Add("@preco", NpgsqlDbType.Real).Value = obj.preco;
                banco.comando.Parameters.Add("@prazoValidade", NpgsqlDbType.Date).Value = obj.prazoValidade;

                banco.comando.Prepare();
                qtde = banco.comando.ExecuteNonQuery();

                Banco.conexao.Close();
                return qtde;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao gravar produto: " + ex.Message);
            }
        }

        public void gravarGetCodigo(Produto obj)
        {
            Banco banco;
            int codigo;
            try
            {
                banco = new Banco();
                banco.comando.CommandText =
                    "INSERT INTO produto (descricao, preco, datavalidade) " +
                    "VALUES (@descricao, @preco, @prazoValidade) RETURNING codigo;";

                banco.comando.Parameters.Add("@descricao", NpgsqlDbType.Varchar).Value = obj.descricao;
                banco.comando.Parameters.Add("@preco", NpgsqlDbType.Real).Value = obj.preco;
                banco.comando.Parameters.Add("@prazoValidade", NpgsqlDbType.Date).Value = obj.prazoValidade;

                banco.comando.Prepare();

                // Executa o comando e retorna o código gerado
                codigo = (int)banco.comando.ExecuteScalar();

                obj.setCodigo(codigo);

                Banco.conexao.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao gravar produto com código: " + ex.Message);
            }
        }

        public int alterar(Produto obj)
        {
            Banco banco;
            int qtde = 0;
            try
            {
                banco = new Banco();
                banco.comando.CommandText =
                    "UPDATE produto " +
                    "SET descricao = @descricao, preco = @preco, datavalidade = @prazoValidade " +
                    "WHERE codigo = @codigo;";

                banco.comando.Parameters.Add("@descricao", NpgsqlDbType.Varchar).Value = obj.descricao;
                banco.comando.Parameters.Add("@preco", NpgsqlDbType.Real).Value = obj.preco;
                banco.comando.Parameters.Add("@prazoValidade", NpgsqlDbType.Date).Value = obj.prazoValidade;
                banco.comando.Parameters.Add("@codigo", NpgsqlDbType.Integer).Value = obj.codigo;

                banco.comando.Prepare();
                qtde = banco.comando.ExecuteNonQuery();

                Banco.conexao.Close();
                return qtde;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao alterar produto: " + ex.Message);
            }
        }
        public int remover(Produto obj)
        {
            Banco banco;
            int qtde = 0;
            try
            {
                banco = new Banco();
                banco.comando.CommandText = "DELETE FROM produto WHERE codigo = @codigo;";
                banco.comando.Parameters.Add("@codigo", NpgsqlDbType.Integer).Value = obj.codigo;

                banco.comando.Prepare();
                qtde = banco.comando.ExecuteNonQuery();

                Banco.conexao.Close();
                return qtde;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao remover produto: " + ex.Message);
            }
        }
        public DataTable listar()
        {
            Banco banco;
            try
            {
                banco = new Banco();
                banco.comando.CommandText =
                    "SELECT codigo, descricao, preco, datavalidade " +
                    "FROM produto " +
                    "ORDER BY codigo;";

                banco.reader = banco.comando.ExecuteReader(); // retorna uma tabela do PostgreSQL
                banco.tabela = new DataTable();
                banco.tabela.Load(banco.reader);

                Banco.conexao.Close();
                return banco.tabela;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao listar produto: " + ex.Message);
            }
        }
        public Produto preencher(int codigo)
        {
            Banco banco;
            Produto produto = null;
            try
            {
                banco = new Banco();
                banco.comando.CommandText =
                    "SELECT codigo, descricao, preco, datavalidade " +
                    "FROM produto WHERE codigo = @codigo;";

                banco.comando.Parameters.Add("@codigo", NpgsqlDbType.Integer).Value = codigo;
                banco.comando.Prepare();

                banco.reader = banco.comando.ExecuteReader();
                if (banco.reader.Read())
                {
                    produto = new Produto();
                    produto.setCodigo((int)banco.reader[0]);
                    produto.setDescricao((string)banco.reader[1]);
                    produto.setPrecoFinal(Convert.ToSingle(banco.reader[2]));
                    produto.setPrazoValidade((DateTime)banco.reader[3]);
                }

                Banco.conexao.Close();
                return produto;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao preencher produto: " + ex.Message);
            }
        }
    }
}
