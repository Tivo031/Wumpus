using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IA.Wumpus.Modelos
{
    public readonly record struct Posicion(int X, int Y)
    {
        /// <summary>
        /// Representa la posicion en el tablero, se muestra en formato [X,Y].
        /// </summary>
        /// <returns>La posicion del tablero.</returns>
        public override string ToString()
        {
            return $"[{X},{Y}]";
        }
    }
}
