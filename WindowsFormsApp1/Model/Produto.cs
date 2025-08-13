using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Model
{
    public class Produto
    {
        public int codigo { get; private set; }
        public string descricao { get; private set; }
        public float preco { get; private set; }
        public float taxaLucro { get; private set; }
        public  DateTime prazoValidade { get; private set; }

        public void setCodigo(int c)
        {
            if (c < 0)
                throw new Exception("Código inválido");
            else
                this.codigo = c;
        }
        //
        public void setCodigo(string c)
        {
            this.setCodigo(Convert.ToInt32(c));

        }
        public void setDescricao(string descricao)
        {
            if (string.IsNullOrWhiteSpace(descricao))
                throw new Exception("Descrição não pode estar vazia");
            this.descricao = descricao;
        }
        public void setPrecoFinal(float preco)
        {
            if (preco < 0)
                throw new Exception("Preço final não pode ser negativo");
            this.preco = preco;
        }
        public void setPrecoFinal(string preco)
        {
            this.setPrecoFinal(Convert.ToSingle(preco));
        }
        public void setTaxaLucro(float taxa)
        {
            if (taxa < 0)
                throw new Exception("Taxa de lucro não pode ser negativa");
            this.taxaLucro = taxa;
        }
        public void setTaxaLucro(string taxa)
        {
            this.setTaxaLucro(Convert.ToSingle(taxa));
        }

        // --- Prazo de Validade ---
        public void setPrazoValidade(DateTime prazo)
        {
            if (prazo < DateTime.Today)
                throw new Exception("Prazo de validade não pode ser anterior à data atual");
            this.prazoValidade = prazo;
        }

        public void setPrazoValidade(string prazo)
        {
            this.setPrazoValidade(Convert.ToDateTime(prazo));
        }
    }

}

