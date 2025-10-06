using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        string entrada = Console.ReadLine();
        string[] sinistros = entrada.Split(',');

        List<Sinistro> listaSinistros = new List<Sinistro>();

        foreach (var sinistro in sinistros)
        {
            string[] partes = sinistro.Split(';');
            listaSinistros.Add(new Sinistro
            {
                Id = int.Parse(partes[0]),
                NomeCliente = partes[1],
                ValorSinistro = decimal.Parse(partes[2])
            });
        }

        listaSinistros = listaSinistros.OrderBy(s => s.Id).ToList();

        string saida = string.Join(",", listaSinistros.Select(s => $"{s.Id}:{s.NomeCliente}:{s.ValorSinistro}"));

        Console.WriteLine(saida);
    }
}

class Sinistro
{
    public int Id { get; set; }
    public string NomeCliente { get; set; }
    public decimal ValorSinistro { get; set; }
}
