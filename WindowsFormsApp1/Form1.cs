using System;
using System.Windows.Forms;
using WindowsFormsApp1.Model;
using WindowsFormsApp1.Repository;


namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGravar_Click (object sender, EventArgs e)
        {
            Produto produto;
            ProdutoDAO produtoDAO;
            try
            {
                produto = new Produto();
                produto.setDescricao(txtDescricao.Text);
                produto.setPrecoFinal(txtPrecoFinal.Text);
                produto.setPrazoValidade(txtPrazoValidade.Text);

                produtoDAO = new ProdutoDAO();
                if (produtoDAO.gravar(produto) > 0)
                {
                    MessageBox.Show("Produto salvo com sucesso.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            ProdutoDAO produtoDAO;
            try
            {
                produtoDAO = new ProdutoDAO();
                dgvDados.DataSource = produtoDAO.listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtCodigo_Leave(object sender, EventArgs e)
        {
            ProdutoDAO produtoDAO;
            Produto produto;
            int codigo;
            try
            {
                if (txtCodigo.Text.Trim().Length > 0)
                {
                    codigo = Convert.ToInt32(txtCodigo.Text);
                    produtoDAO = new ProdutoDAO();
                    produto = produtoDAO.preencher(codigo);

                    if (produto != null)
                    {
                        txtCodigo.Text = produto.codigo.ToString();
                        txtDescricao.Text = produto.descricao;
                        txtPrecoFinal.Text = produto.preco.ToString();
                        txtPrazoValidade.Text = produto.prazoValidade.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        txtDescricao.Clear();
                        txtPrecoFinal.Clear();
                        txtPrazoValidade.Value = DateTime.Today;
                        txtDescricao.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvDados_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int linha = this.dgvDados.SelectedCells[0].RowIndex;

            this.txtCodigo.Text = this.dgvDados.Rows[linha].Cells[0].Value.ToString();
            this.txtDescricao.Text = this.dgvDados.Rows[linha].Cells[1].Value.ToString();
            this.txtPrecoFinal.Text = this.dgvDados.Rows[linha].Cells[2].Value.ToString();
            this.txtPrazoValidade.Text = Convert.ToDateTime(this.dgvDados.Rows[linha].Cells[3].Value).ToString("yyyy-MM-dd");
        }

       /* private void btnGrafico_Click(object sender, EventArgs e)
        {
            FGrafico f;
            f = new FGrafico();
            f.WindowState = FormWindowState.Maximized;
            f.ShowDialog(); //não perde o foco

        }*/

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            Produto produto;
            ProdutoDAO produtoDAO;
            try
            {
                produto = new Produto();
                produto.setCodigo(this.txtCodigo.Text);
                produto.setDescricao(txtDescricao.Text);
                produto.setPrecoFinal(txtPrecoFinal.Text);
                produto.setPrazoValidade(txtPrazoValidade.Text);

                produtoDAO = new ProdutoDAO();
                if (produtoDAO.alterar(produto) > 0)
                {
                    MessageBox.Show("Produto alterado com sucesso.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            Produto produto;
            ProdutoDAO produtoDAO;
            try
            {
                produto = new Produto();
                produto.setCodigo(this.txtCodigo.Text);

                produtoDAO = new ProdutoDAO();
                if (produtoDAO.remover(produto) > 0)
                {
                    MessageBox.Show("Produto removido com sucesso.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
