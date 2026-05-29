using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IA.Wumpus.Busqueda;
using IA.Wumpus.Conocimineto;
using IA.Wumpus.Modelos;
using IA.Wumpus.Mundo;

namespace IA.Wumpus.UI
{
    public static class RenderizadorConsola
    {
        public static void MostrarEstadoGeneral(EntornoWumpus mundo, Percepcion percepcionActual, string mensajeActual)
        {
            Console.WriteLine("MUNDO DEL WUMPUS");
            Console.WriteLine("================");
            Console.WriteLine();

            Console.WriteLine($"Estado del juego: {mundo.EstadoJuego}");
            Console.WriteLine($"Agente: {mundo.EstadoAgente}");
            Console.WriteLine($"Percepción actual: {percepcionActual}");
            Console.WriteLine($"Puntuación: {mundo.Puntuacion}");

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
            Console.WriteLine("ACCIONES");
            Console.WriteLine("--------");
            Console.WriteLine("W Avanzar | A Izq | D Der | G Oro | F Flecha | S Salir | E Paso IA | R Auto | Q Terminar");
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

        public static void MostrarRazonamientoAgente(EntornoWumpus mundo, BaseConocimiento baseConocimiento)
        {
            Console.WriteLine("RAZONAMIENTO DEL AGENTE");
            Console.WriteLine("-----------------------");
            Console.WriteLine(baseConocimiento.ObtenerResumen());

            var segurasNoVisitadas = baseConocimiento
                .ObtenerCasillasSegurasNoVisitadas();

            var posiblesHoyos = baseConocimiento
                .ObtenerTodasLasCasillas()
                .Where(c => c.PosibleHoyo)
                .Select(c => c.Posicion)
                .ToList();

            var posiblesWumpus = baseConocimiento
                .ObtenerTodasLasCasillas()
                .Where(c => c.PosibleWumpus)
                .Select(c => c.Posicion)
                .ToList();

            Console.WriteLine($"Seguras sin visitar: {FormatearPosiciones(segurasNoVisitadas)}");
            Console.WriteLine($"Posibles hoyos: {FormatearPosiciones(posiblesHoyos)}");
            Console.WriteLine($"Posibles Wumpus: {FormatearPosiciones(posiblesWumpus)}");

            MostrarRutasSugeridas(mundo, baseConocimiento);

            Console.WriteLine("Inferencias:");
            MostrarInferenciasCompactas(baseConocimiento);

            Console.WriteLine();
        }

        private static void MostrarRutasSugeridas(EntornoWumpus mundo, BaseConocimiento baseConocimiento)
        {
            var posicionActual = mundo.EstadoAgente.Posicion;

            var rutaBfs = BuscadorRutas.BuscarRutaHaciaSeguraNoVisitadaBfs(baseConocimiento, posicionActual);

            Console.WriteLine($"BFS a segura no visitada: {BuscadorRutas.FormatearRuta(rutaBfs)}");

            if (rutaBfs.Count > 1)
            {
                var objetivo = rutaBfs.Last();

                var rutaAEstrellaHaciaObjetivo = BuscadorRutas.BuscarRutaAEstrella(
                    baseConocimiento,
                    posicionActual,
                    objetivo
                );

                Console.WriteLine($"A* hacia objetivo BFS {objetivo}: {BuscadorRutas.FormatearRuta(rutaAEstrellaHaciaObjetivo)}");
            }
            else
            {
                Console.WriteLine("A* hacia objetivo BFS: sin objetivo seguro nuevo");
            }

            if (posicionActual.Equals(mundo.PosicionInicial))
            {
                Console.WriteLine("A* al inicio: el agente ya está en [1,1]");
                return;
            }

            var rutaAEstrellaInicio = BuscadorRutas.BuscarRutaAEstrella(
                baseConocimiento,
                posicionActual,
                mundo.PosicionInicial
            );

            Console.WriteLine($"A* al inicio: {BuscadorRutas.FormatearRuta(rutaAEstrellaInicio)}");
        }

        private static string FormatearPosiciones(List<Posicion> posiciones)
        {
            return posiciones.Count == 0
                ? "Ninguna"
                : string.Join(", ", posiciones);
        }

        private static void MostrarInferenciasCompactas(BaseConocimiento baseConocimiento)
        {
            if (baseConocimiento.InferenciasRecientes.Count == 0)
            {
                Console.WriteLine("- Sin inferencias nuevas.");
                return;
            }

            foreach (var inferencia in baseConocimiento.InferenciasRecientes.TakeLast(4))
            {
                Console.WriteLine("- " + AcortarTexto(inferencia, 95));
            }
        }

        private static string AcortarTexto(string texto, int maximo)
        {
            if (texto.Length <= maximo)
            {
                return texto;
            }

            return texto[..(maximo - 3)] + "...";
        }

        public static void MostrarMenuAutomatico()
        {
            Console.WriteLine("MODO AUTOMÁTICO ACTIVO");
            Console.WriteLine("----------------------");
            Console.WriteLine("P Pausar | Q Terminar");
        }
    }
}
