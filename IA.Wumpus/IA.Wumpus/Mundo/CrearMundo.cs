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
        public static EntornoWumpus CrearMundoPorNivel(NivelDificultad nivel)
        {
            return nivel switch
            {
                NivelDificultad.Facil => CrearMundoFacil(),
                NivelDificultad.Intermedio => CrearMundoIntermedio(),
                NivelDificultad.Dificil => CrearMundoDificil(),
                _ => CrearMundoFacil()
            };
        }

        public static EntornoWumpus CrearMundoClasico()
        {
            return CrearMundoFacil();
        }

        private static EntornoWumpus CrearMundoFacil()
        {
            var mundo = new EntornoWumpus(ancho: 4, alto: 4);

            mundo.ColocarWumpus(new Posicion(1, 3));

            mundo.ColocarHoyo(new Posicion(3, 1));
            mundo.ColocarHoyo(new Posicion(3, 3));
            mundo.ColocarHoyo(new Posicion(4, 4));

            mundo.ColocarOro(new Posicion(2, 3));

            return mundo;
        }

        private static EntornoWumpus CrearMundoIntermedio()
        {
            var mundo = new EntornoWumpus(ancho: 5, alto: 5);

            // Ruta segura principal aproximada:
            // [1,1] -> [2,1] -> [3,1] -> [4,1] -> [5,1]
            // El oro principal está en [5,1].
            mundo.ColocarOro(new Posicion(5, 1));

            // Oro adicional decorativo/opcional.
            mundo.ColocarOro(new Posicion(3, 4));

            // Wumpus lejos de la ruta segura inicial.
            mundo.ColocarWumpus(new Posicion(1, 4));
            mundo.ColocarWumpus(new Posicion(5, 5));

            // Hoyos lejos de la ruta segura inicial.
            mundo.ColocarHoyo(new Posicion(2, 5));
            mundo.ColocarHoyo(new Posicion(4, 5));
            mundo.ColocarHoyo(new Posicion(5, 3));
            mundo.ColocarHoyo(new Posicion(3, 5));

            return mundo;
        }

        private static EntornoWumpus CrearMundoDificil()
        {
            var mundo = new EntornoWumpus(ancho: 6, alto: 6);

            // Ruta segura principal aproximada:
            // [1,1] -> [2,1] -> [3,1] -> [4,1] -> [5,1] -> [6,1]
            // El oro principal está en [6,1].
            mundo.ColocarOro(new Posicion(6, 1));

            // Oro adicional decorativo/opcional.
            mundo.ColocarOro(new Posicion(4, 3));

            // Más Wumpus, pero lejos de la ruta segura inicial.
            mundo.ColocarWumpus(new Posicion(1, 4));
            mundo.ColocarWumpus(new Posicion(4, 4));
            mundo.ColocarWumpus(new Posicion(6, 6));

            // Más hoyos, también lejos de la ruta segura inicial.
            mundo.ColocarHoyo(new Posicion(2, 4));
            mundo.ColocarHoyo(new Posicion(3, 5));
            mundo.ColocarHoyo(new Posicion(5, 5));
            mundo.ColocarHoyo(new Posicion(6, 3));
            mundo.ColocarHoyo(new Posicion(1, 6));
            mundo.ColocarHoyo(new Posicion(4, 6));

            return mundo;
        }
    }
}
