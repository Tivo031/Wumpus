using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IA.Wumpus.Modelos
{
    public sealed class CasillaMundo
    {
        public Posicion Posicion { get; set; }
        public bool TieneWumpus { get; set; } = false;
        public bool TieneHoyo { get; set; } = false;
        public bool TieneOro { get; set; } = false;

        public CasillaMundo(Posicion posicion)
        {
            Posicion = posicion;
        }

        public bool EsPeligrosa(bool wumpusVivo)
        {
            return TieneHoyo || (TieneWumpus && wumpusVivo);
        }

        public override string ToString()
        {
            var elementos = new List<string>();
            if (TieneWumpus) elementos.Add("Wumpus");
            if (TieneHoyo) elementos.Add("Hoyo");
            if (TieneOro) elementos.Add("Oro");
            return $"Casilla {Posicion}: {(elementos.Count == 0 ? "Vacía" : string.Join(", ", elementos))}";
        }
    }
}
