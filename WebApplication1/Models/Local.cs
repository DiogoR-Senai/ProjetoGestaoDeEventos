namespace WebApplication1.Models
{
    public class Local
    {
        public string Nome { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public int CapacidadeMaxima { get; set; }
        public Local() { }
    }
}