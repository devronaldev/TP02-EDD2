namespace TP02_EDD2.Models;

public class Vendedor
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public double PercComissao {get; set;}
    public Venda[] Sales {get; set;}

    public Vendedor(int id, string nome, double percComissao)
    {
        Sales = new Venda[31];
        Id = id;
        Nome = nome;
        PercComissao = percComissao;
    }

    public void AddVenda(Venda venda, int dia)
    {
        Sales[dia - 1] = venda;
    }

    public double ValorVendas()
    {
        double sum = 0;
        foreach (var sale in Sales)
        {
            sum =+ sale.Valor;
        }
        return sum;
    }

    public double ValorComissao()
    {
        var sum = ValorVendas();
        return sum * (PercComissao / 100);
    }

    public bool Equals(Vendedor vendedor)
    {
        return Id == vendedor.Id;
    }
}