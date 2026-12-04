using ProjetoNovo.Models;
namespace ProjetoNovo.Data
{
    public class DataCarro
    {
        public static List<Carro> Carros { get; set; } = new List<Carro>
        {
            new Carro("Ferrari 812", 300000, "Novo", 2025, 1000,1),
            new Carro("Bugatti Chiron", 2000000, "Novo", 2026, 1056,2),
            new Carro("Ford Mustang", 150000, "Novo", 2025, 1547,3),
            new Carro("Audi A4", 3000, "Usado", 2003, 154700,4),
            new Carro("Toyota Yaris", 2700, "Usado", 2006, 2013654,5),
            new Carro("Ford Focus", 1500, "Usado", 2013, 197584,6),
        };
    }
}