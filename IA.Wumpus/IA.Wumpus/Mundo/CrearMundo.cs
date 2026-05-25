using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IA.Wumpus.Modelos;

namespace IA.Wumpus.Mundo
{
    public static class CrearMundo
    {
        public static EntornoWumpus CrearMundoClasico()
        {
            var mundo = new EntornoWumpus(ancho: 4, alto: 4);

            mundo.ColocarWumpus(new Posicion(1, 3));

            mundo.ColocarHoyo(new Posicion(3, 1));
            mundo.ColocarHoyo(new Posicion(3, 3));
            mundo.ColocarHoyo(new Posicion(4, 4));

            mundo.ColocarOro(new Posicion(2, 3));

            return mundo;
        }
    }
}
