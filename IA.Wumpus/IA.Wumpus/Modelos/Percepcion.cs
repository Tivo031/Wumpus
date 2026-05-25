using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IA.Wumpus.Modelos
{
    public sealed class Percepcion
    {
        // Lista de Percepciones posibles: Hedor, Brisa, Resplandor, Golpe, Grito.
        public bool Hedor { get; set; } = false;
        public bool Brisa { get; set; } = false;
        public bool Resplandor { get; set; } = false;
        public bool Golpe { get; set; } = false;
        public bool Grito { get; set; } = false;

        public override string ToString()
        {
            var percepciones = new List<string>();
            if (Hedor) percepciones.Add("Hedor");
            if (Brisa) percepciones.Add("Brisa");
            if (Resplandor) percepciones.Add("Resplandor");
            if (Golpe) percepciones.Add("Golpe");
            if (Grito) percepciones.Add("Grito");
            return percepciones.Count ==0 ? "Ninguna" : string.Join(", ", percepciones);
        }
    }
}
