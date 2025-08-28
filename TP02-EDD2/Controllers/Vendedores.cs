using TP02_EDD2.Models;

namespace TP02_EDD2.Controllers;

public class Vendedores
{
    public Vendedor[] Sellers { get; set; }
    public int qtde = 0;

    public Vendedores(int max = 10)
    {
        Sellers = new Vendedor[max];
    }

    public bool AddVendedor(Vendedor v)
    {
        if (qtde < Sellers.Length)
        {
            Sellers[qtde++] = v;
            return true;
        }
        
        return false;
    }

    public Vendedor? FindVendedor(Vendedor v)
    {
        for (int i = 0; i < qtde; i++)
        {
            if (Sellers[i] != null && Sellers[i].Equals(v))
            {
                return Sellers[i];
            }
        }
        return null;
    }

    public bool DeleteVendedor(Vendedor v)
    {
        for (int i = 0; i < qtde; i++)
        {
            if (Sellers[i] != null && Sellers[i].Id == v.Id)
            {
                for (int j = i; j < qtde - 1; j++)
                {
                    Sellers[j] = Sellers[j + 1];
                }

                Sellers[qtde - 1] = null;
                qtde--;
                return true;
            }
        }
        return false;
    }

    public double ValorVendas()
    {
        double sum = 0;
        for (int i = 0; i < qtde; i++)
        {
           sum += Sellers[i].ValorVendas();
        }
        return sum;
    }

    public double ValorComissao()
    {
        double sum = 0;
        for (int i = 0; i < qtde; i++)
        {
            sum += Sellers[i].ValorComissao();
        }
        return sum;
    }
}