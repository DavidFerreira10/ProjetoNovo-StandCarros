using System.ComponentModel;

namespace ProjetoNovo.Models
{
    public class Carro
    {
        public string? Nome {get; set;}
        public decimal Preco {get; set;}
        public string? Tipo_uso {get; set;}
        public int Ano {get; set;}

        public int Kms {get; set;}
        public int Id {get; set;}
        

        public Carro(string nome, decimal preco, string tipo_uso, int ano, int kms, int id)
        {
            Nome = nome;
            Preco = preco;
            Tipo_uso = tipo_uso;
            Ano = ano;
            Kms = kms;
            Id = id;
        }

        public Carro()
        {}
    }
}