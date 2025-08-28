namespace TP02_EDD2.Models;

public class Venda
{
    public int Qtde { get; set; }
    public double Valor { get; set; }
    public Venda(int qtde, double valor)
    {
        Qtde = qtde;
        Valor = valor;
    }

    public double GetAverage()
    {
        if (Qtde == 0)
        {
            return Valor;
        }
        return Valor / Qtde;
    }
}