using System;
using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class Evento
    {
        public string Nome { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public Local? Local { get; set; }
        public List<Palestra> Palestras { get; set; } = new();
        public List<Participante> Participantes { get; set; } = new();

        public Evento() { }
    }
}