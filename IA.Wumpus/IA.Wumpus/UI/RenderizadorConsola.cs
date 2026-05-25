using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IA.Wumpus.Modelos;
using IA.Wumpus.Mundo;

namespace IA.Wumpus.UI
{
    public static class RenderizadorConsola
    {
        public static void MostrarEstadoGeneral(
        EntornoWumpus mundo,
        Percepcion percepcionActual,
        string mensajeActual)
        {
            Console.WriteLine("MUNDO DEL WUMPUS");
            Console.WriteLine("================");
            Console.WriteLine();

            Console.WriteLine($"Estado del juego: {mundo.EstadoJuego}");
            Console.WriteLine($"Agente: {mundo.EstadoAgente}");
            Console.WriteLine($"Percepción actual: {percepcionActual}");

            if (!string.IsNullOrWhiteSpace(mensajeActual))
            {
                Console.WriteLine($"Mensaje: {mensajeActual}");
            }

            Console.WriteLine();
        }

        public static void MostrarTableroReal(EntornoWumpus mundo)
        {
            Console.WriteLine("TABLERO REAL");
            Console.WriteLine("------------");
            Console.WriteLine("A = Agente | W = Wumpus | H = Hoyo | O = Oro");
            Console.WriteLine();

            for (int y = mundo.Alto; y >= 1; y--)
            {
                Console.Write($"y={y} ");

                for (int x = 1; x <= mundo.Ancho; x++)
                {
                    var posicion = new Posicion(x, y);
                    var casilla = mundo.ObtenerCasilla(posicion);
                    var texto = ObtenerTextoCasilla(mundo, casilla);

                    Console.Write("|" + Centrar(texto, 9));
                }

                Console.WriteLine("|");
                Console.Write("    ");

                for (int x = 1; x <= mundo.Ancho; x++)
                {
                    Console.Write("+---------");
                }

                Console.WriteLine("+");
            }

            Console.Write("     ");

            for (int x = 1; x <= mundo.Ancho; x++)
            {
                Console.Write(Centrar($"x={x}", 10));
            }

            Console.WriteLine();
            Console.WriteLine();
        }

        public static void MostrarHistorialAcciones(EntornoWumpus mundo, int cantidad = 5)
        {
            Console.WriteLine("ÚLTIMAS ACCIONES");
            Console.WriteLine("----------------");

            if (mundo.HistorialAcciones.Count == 0)
            {
                Console.WriteLine("Todavía no hay acciones registradas.");
                Console.WriteLine();
                return;
            }

            var acciones = mundo.HistorialAcciones
                .TakeLast(cantidad)
                .ToList();

            foreach (var accion in acciones)
            {
                Console.WriteLine(accion);
            }

            Console.WriteLine();
        }

        public static void MostrarMenuAcciones()
        {
            Console.WriteLine("ACCIONES DISPONIBLES");
            Console.WriteLine("--------------------");
            Console.WriteLine("W = Avanzar");
            Console.WriteLine("A = Girar izquierda");
            Console.WriteLine("D = Girar derecha");
            Console.WriteLine("G = Agarrar oro");
            Console.WriteLine("F = Disparar flecha");
            Console.WriteLine("S = Salir del mundo");
            Console.WriteLine("Q = Terminar prueba");
            Console.WriteLine();
            Console.Write("Elige una acción: ");
        }

        private static string ObtenerTextoCasilla(EntornoWumpus mundo, CasillaMundo casilla)
        {
            var elementos = new List<string>();

            if (mundo.EstadoAgente.Posicion.Equals(casilla.Posicion))
            {
                elementos.Add("A");
            }

            if (casilla.TieneWumpus)
            {
                elementos.Add(mundo.WumpusVivo ? "W" : "W*");
            }

            if (casilla.TieneHoyo)
            {
                elementos.Add("H");
            }

            if (casilla.TieneOro)
            {
                elementos.Add("O");
            }

            return elementos.Count == 0 ? " " : string.Join(",", elementos);
        }

        private static string Centrar(string texto, int ancho)
        {
            if (texto.Length >= ancho)
            {
                return texto[..ancho];
            }

            int espaciosTotales = ancho - texto.Length;
            int espaciosIzquierda = espaciosTotales / 2;
            int espaciosDerecha = espaciosTotales - espaciosIzquierda;

            return new string(' ', espaciosIzquierda) + texto + new string(' ', espaciosDerecha);
        }
    }
}
