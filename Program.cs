using System;

Console.WriteLine("================================");
Console.WriteLine("    SISTEMA DE ESTACIONAMENTO");
Console.WriteLine("================================");

decimal precoInicial;
while (true)
{
    Console.Write("Informe o preço inicial: R$ ");
    if (decimal.TryParse(Console.ReadLine(), out precoInicial) && precoInicial >= 0)
        break;

    Console.WriteLine("Informe um valor válido e não negativo.");
}

decimal precoPorHora;
while (true)
{
    Console.Write("Informe o preço por hora: R$ ");
    if (decimal.TryParse(Console.ReadLine(), out precoPorHora) && precoPorHora >= 0)
        break;

    Console.WriteLine("Informe um valor válido e não negativo.");
}

Estacionamento estacionamento = new Estacionamento(
    precoInicial, precoPorHora);

string opcao = "";

while (opcao != "4")
{
    Console.WriteLine("\n========== MENU ==========");
    Console.WriteLine("1 - Cadastrar veículo");
    Console.WriteLine("2 - Remover veículo");
    Console.WriteLine("3 - Listar veículos");
    Console.WriteLine("4 - Encerrar");
    Console.Write("Escolha uma opção: ");

    opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":
            Console.Write("Digite a placa do veículo: ");
            string placaAdicionar = Console.ReadLine()!;
            estacionamento.AdicionarVeiculo(placaAdicionar);
            break;

        case "2":
            Console.Write("Digite a placa do veículo: ");
            string placaRemover = Console.ReadLine()!;
            estacionamento.RemoverVeiculo(placaRemover);
            break;

        case "3":
            estacionamento.ListarVeiculos();
            break;

        case "4":
            Console.WriteLine("Sistema encerrado. Até logo!");
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}
