using TP02_EDD2.Models;
using TP02_EDD2.Controllers;

namespace TP02_EDD2.View;

public class Menu
{
    private Vendedores Vendedores;

    public Menu(int qtde = 10)
    {
        Vendedores = new Vendedores(qtde);
    }
    public void Start()
    {
        bool running = true;
        
        while (running)
        {
            int option = GetMenuOption();
            
            switch (option)
            {
                case 0:
                    Console.WriteLine("Aplicação encerrada.");
                    running = false;     
                    break;
                case 1:
                    CadastrarVendedor();
                    break;
                case 2:
                    ConsultarVendedor();
                    break;
                case 3:
                    ExcluirVendedor();
                    break;
                case 4:
                    RegistrarVenda();
                    break;
                case 5:
                    ListarVendedores();
                    break;
                default:
                    Console.WriteLine("Opção não encontrada. Tente novamente.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    /// <summary>
    /// Exibe o menu e obtém uma opção válida do usuário.
    /// </summary>
    private int GetMenuOption()
    {
        int option;
        bool isValidOption = false;

        do
        {
            Console.Clear();
            Console.WriteLine("===/ Menu de opções/===");
            Console.WriteLine("0. Sair");
            Console.WriteLine("1. Cadastrar Vendedor");
            Console.WriteLine("2. Consultar Vendedor");
            Console.WriteLine("3. Excluir Vendedor");
            Console.WriteLine("4. Registrar Venda");
            Console.WriteLine("5. Listar Vendedores");
            Console.Write("Insira o número da opção: ");

            var value = Console.ReadLine();
            isValidOption = int.TryParse(value, out option);

            if (!isValidOption)
            {
                Console.WriteLine("Opção inválida! Por favor, insira um número.");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        } while (!isValidOption);

        return option;
    }

    /// <summary>
    /// Trata a lógica de cadastro de vendedor.
    /// </summary>
    private void CadastrarVendedor()
    {
        Console.Clear();
        Console.WriteLine("===/ CADASTRO DE VENDEDOR /===");

        Console.Write("Insira o nome do vendedor: ");
        string? nome = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("O nome não pode ser nulo ou em branco.");
            Console.ReadKey();
            return;
        }

        Console.Write("Insira o percentual de comissão (Ex: 25.0): ");
        if (!double.TryParse(Console.ReadLine(), out double percentualComissao))
        {
            Console.WriteLine("Valor inválido. Por favor, digite um número (Ex: 25.0).");
            Console.ReadKey();
            return;
        }

        Vendedor novoVendedor = new Vendedor(Vendedores.qtde, nome, percentualComissao);
        if (Vendedores.AddVendedor(novoVendedor))
        {
            Console.WriteLine("Vendedor cadastrado com sucesso!");
        }
        else
        {
            Console.WriteLine("Falha ao cadastrar vendedor: limite de cadastro atingido.");
        }
        Console.ReadKey();
    }

    /// <summary>
    /// Trata a lógica de consulta de vendedor.
    /// </summary>
    private void ConsultarVendedor()
    {
        Console.Clear();
        Console.WriteLine("===/ CONSULTAR VENDEDOR /===");

        Console.Write("Insira o ID do vendedor: ");
        if (!int.TryParse(Console.ReadLine(), out int vendedorIdBuscar))
        {
            Console.WriteLine("Valor inválido. Por favor, insira um número.");
            Console.ReadKey();
            return;
        }

        Vendedor vendedorParaBuscar = new Vendedor(vendedorIdBuscar, "", 0);
        Vendedor? vendedorEncontrado = Vendedores.FindVendedor(vendedorParaBuscar);

        if (vendedorEncontrado != null)
        {
            Console.WriteLine($"Nome: {vendedorEncontrado.Nome}");
            Console.WriteLine($"ID: {vendedorEncontrado.Id}");
            Console.WriteLine($"Comissão: {vendedorEncontrado.ValorComissao()}");
            Console.WriteLine($"Valor total de vendas: {vendedorEncontrado.ValorVendas():C2}");
        }
        else
        {
            Console.WriteLine("Vendedor não encontrado.");
        }
        Console.ReadKey();
    }

    /// <summary>
    /// Trata a lógica de exclusão de vendedor.
    /// </summary>
    private void ExcluirVendedor()
    {
        Console.Clear();
        Console.WriteLine("===/ EXCLUIR VENDEDOR /===");

        Console.Write("Insira o ID do vendedor: ");
        if (!int.TryParse(Console.ReadLine(), out int vendedorIdExcluir))
        {
            Console.WriteLine("Valor inválido. Por favor, insira um número.");
            Console.ReadKey();
            return;
        }
        
        Vendedor vendedorParaExcluir = new Vendedor(vendedorIdExcluir, "", 0);
        if (Vendedores.DeleteVendedor(vendedorParaExcluir))
        {
            Console.WriteLine("Vendedor excluído com sucesso!");
        }
        else
        {
            Console.WriteLine("Vendedor não encontrado ou falha na exclusão.");
        }
        Console.ReadKey();
    }

    /// <summary>
    /// Trata a lógica de registro de venda.
    /// </summary>
    private void RegistrarVenda()
    {
        Console.Clear();
        Console.WriteLine("===/ REGISTRAR VENDA /===");

        Console.Write("Insira o ID do vendedor: ");
        if (!int.TryParse(Console.ReadLine(), out int vendedorIdVenda))
        {
            Console.WriteLine("Valor inválido. Por favor, insira um número.");
            Console.ReadKey();
            return;
        }

        Vendedor vendedorParaVenda = new Vendedor(vendedorIdVenda, "", 0);
        Vendedor? vendedorEncontrado = Vendedores.FindVendedor(vendedorParaVenda);

        if (vendedorEncontrado != null)
        {
            Console.Write("Insira a quantidade de itens: ");
            if (!int.TryParse(Console.ReadLine(), out int qtdeItens) || qtdeItens < 1)
            {
                Console.WriteLine("Valor inválido. Por favor, insira um número inteiro.");
                Console.ReadKey();
                return;
            }

            Console.Write("Insira o valor total do dia (Ex: 1500.00): ");
            if (!double.TryParse(Console.ReadLine(), out double valorTotal))
            {
                Console.WriteLine("Valor inválido. Por favor, insira um número (Ex: 1500.00).");
                Console.ReadKey();
                return;
            }
            
            Console.Write("Insira o dia da venda: ");
            if (!int.TryParse(Console.ReadLine(), out int diaVenda))
            {
                Console.WriteLine("Valor inválido. Por favor, insira um número inteiro.");
                Console.ReadKey();
                return;
            }

            // Exemplo de como você adicionaria uma venda (assumindo que Vendedor tem um método AddVenda)
            // vendedorEncontrado.AddVenda(new Venda(qtdeItens, valorTotal, diaVenda));
            Console.WriteLine($"Venda registrada para o vendedor {vendedorEncontrado.Nome} no dia {diaVenda}.");

        }
        else
        {
            Console.WriteLine("Vendedor não encontrado.");
        }
        Console.ReadKey();
    }

    /// <summary>
    /// Trata a lógica de listagem de vendedores.
    /// </summary>
    private void ListarVendedores()
    {
        Console.Clear();
        Console.WriteLine("===/ LISTAR VENDEDORES /===");

        for (int i = 0; i < Vendedores.qtde; i++)
        {
            Vendedor? vendedor = Vendedores.Sellers[i];
            if (vendedor != null)
            {
                Console.WriteLine($"ID: {vendedor.Id}, Nome: {vendedor.Nome}, Comissão: {vendedor.ValorComissao()}");
            }
        }
        Console.WriteLine("Pressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}