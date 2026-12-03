namespace ProjetoNovo.Models.dados
{
    public class dadosViewModel
    {
        public required List<Carro> Carros { get; set; }
        public Cliente? Cliente { get; set; }
        public string? Tipo { get; set; }
    }
    
}