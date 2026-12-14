using System;
using System.Collections.Generic;

public class Estacionamento
{
    private Dictionary<string, DateTime> veiculos = new Dictionary<string, DateTime>();

    public decimal PrecoInicial { get; set; }
    public decimal PrecoPorHora { get; set; }

    public Estacionamento(decimal precoInicial, decimal precoPorHora)
    {
        if (precoInicial < 0 || precoPorHora < 0)
            throw new ArgumentException("Os preços não podem ser negativos.");

        PrecoInicial = precoInicial;
        PrecoPorHora = precoPorHora;
    }

    public void AdicionarVeiculo(string placa)
    {
        placa = placa.Trim().ToUpper();

        if (string.IsNullOrWhiteSpace(placa))
        {
            Console.WriteLine("A placa não pode ficar vazia!");
            return;
        }

        if (veiculos.ContainsKey(placa))
        {
            Console.WriteLine("Veículo já está estacionado!");
            return;
        }

        veiculos.Add(placa, DateTime.Now);
        Console.WriteLine("Veículo cadastrado com sucesso!");
    }

    public void ListarVeiculos()
    {
        Console.WriteLine("\n--- VEÍCULOS ESTACIONADOS ---");

        if (veiculos.Count == 0)
        {
            Console.WriteLine("Não existem veículos estacionados.");
            return;
        }

        foreach (var veiculo in veiculos)
        {
            Console.WriteLine($"Placa: {veiculo.Key} | Entrada: {veiculo.Value}");
        }
    }

    public void RemoverVeiculo(string placa)
    {
        placa = placa.Trim().ToUpper();

        if (string.IsNullOrWhiteSpace(placa))
        {
            Console.WriteLine("Informe uma placa válida!");
            return;
        }

        if (!veiculos.ContainsKey(placa))
        {
            Console.WriteLine("Veículo não encontrado!");
            return;
        }

        DateTime entrada = veiculos[placa];

        int horas = Math.Max(1, (int)Math.Ceiling(
            (DateTime.Now - entrada).TotalHours));

        decimal valor = PrecoInicial + (PrecoPorHora * horas);

        veiculos.Remove(placa);

        Console.WriteLine("\n--- COMPROVANTE ---");
        Console.WriteLine($"Placa: {placa}");
        Console.WriteLine($"Tempo cobrado: {horas} hora(s)");
        Console.WriteLine($"Valor total: R$ {valor:F2}");
        Console.WriteLine("Veículo removido com sucesso!");
    }
}
