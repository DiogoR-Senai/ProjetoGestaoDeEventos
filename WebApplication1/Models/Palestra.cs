namespace WebApplication1.Models
{
    public class Palestra
    {
        public string Titulo { get; set; } = string.Empty;
        public Palestrante? Palestrante { get; set; } // Pode ser nulo no início
        public Palestra() { }
    }
}