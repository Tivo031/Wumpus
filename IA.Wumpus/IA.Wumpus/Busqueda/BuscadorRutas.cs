using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IA.Wumpus.Conocimineto;
using IA.Wumpus.Modelos;

namespace IA.Wumpus.Busqueda
{
    public class BuscadorRutas
    {
        public static List<Posicion> BuscarRutaBfs(
        BaseConocimiento baseConocimiento,
        Posicion origen,
        Posicion destino)
        {
            if (!baseConocimiento.EstaDentroDelTablero(origen) ||
                !baseConocimiento.EstaDentroDelTablero(destino))
            {
                return new List<Posicion>();
            }

            if (!baseConocimiento.EsSegura(origen) ||
                !baseConocimiento.EsSegura(destino))
            {
                return new List<Posicion>();
            }

            if (origen.Equals(destino))
            {
                return new List<Posicion> { origen };
            }

            var cola = new Queue<Posicion>();
            var visitadas = new HashSet<Posicion>();
            var padres = new Dictionary<Posicion, Posicion?>();

            cola.Enqueue(origen);
            visitadas.Add(origen);
            padres[origen] = null;

            while (cola.Count > 0)
            {
                var actual = cola.Dequeue();

                foreach (var vecina in baseConocimiento.ObtenerVecinas(actual))
                {
                    if (visitadas.Contains(vecina))
                    {
                        continue;
                    }

                    if (!baseConocimiento.EsSegura(vecina))
                    {
                        continue;
                    }

                    visitadas.Add(vecina);
                    padres[vecina] = actual;

                    if (vecina.Equals(destino))
                    {
                        return ReconstruirRuta(padres, vecina);
                    }

                    cola.Enqueue(vecina);
                }
            }

            return new List<Posicion>();
        }

        public static List<Posicion> BuscarRutaHaciaSeguraNoVisitadaBfs(
            BaseConocimiento baseConocimiento,
            Posicion origen)
        {
            if (!baseConocimiento.EstaDentroDelTablero(origen))
            {
                return new List<Posicion>();
            }

            if (!baseConocimiento.EsSegura(origen))
            {
                return new List<Posicion>();
            }

            var cola = new Queue<Posicion>();
            var visitadasBusqueda = new HashSet<Posicion>();
            var padres = new Dictionary<Posicion, Posicion?>();

            cola.Enqueue(origen);
            visitadasBusqueda.Add(origen);
            padres[origen] = null;

            while (cola.Count > 0)
            {
                var actual = cola.Dequeue();

                bool esObjetivo =
                    !actual.Equals(origen) &&
                    baseConocimiento.EsSegura(actual) &&
                    !baseConocimiento.FueVisitada(actual);

                if (esObjetivo)
                {
                    return ReconstruirRuta(padres, actual);
                }

                foreach (var vecina in baseConocimiento.ObtenerVecinas(actual))
                {
                    if (visitadasBusqueda.Contains(vecina))
                    {
                        continue;
                    }

                    if (!baseConocimiento.EsSegura(vecina))
                    {
                        continue;
                    }

                    visitadasBusqueda.Add(vecina);
                    padres[vecina] = actual;
                    cola.Enqueue(vecina);
                }
            }

            return new List<Posicion>();
        }

        public static List<Posicion> BuscarRutaAEstrella(
            BaseConocimiento baseConocimiento,
            Posicion origen,
            Posicion destino)
        {
            if (!baseConocimiento.EstaDentroDelTablero(origen) ||
                !baseConocimiento.EstaDentroDelTablero(destino))
            {
                return new List<Posicion>();
            }

            if (!baseConocimiento.EsSegura(origen) ||
                !baseConocimiento.EsSegura(destino))
            {
                return new List<Posicion>();
            }

            if (origen.Equals(destino))
            {
                return new List<Posicion> { origen };
            }

            var abiertos = new PriorityQueue<Posicion, int>();
            var cerrados = new HashSet<Posicion>();
            var puntajeG = new Dictionary<Posicion, int>();
            var padres = new Dictionary<Posicion, Posicion?>();

            puntajeG[origen] = 0;
            padres[origen] = null;

            int prioridadInicial = DistanciaManhattan(origen, destino);
            abiertos.Enqueue(origen, prioridadInicial);

            while (abiertos.Count > 0)
            {
                var actual = abiertos.Dequeue();

                if (cerrados.Contains(actual))
                {
                    continue;
                }

                cerrados.Add(actual);

                if (actual.Equals(destino))
                {
                    return ReconstruirRuta(padres, actual);
                }

                foreach (var vecina in baseConocimiento.ObtenerVecinas(actual))
                {
                    if (!baseConocimiento.EsSegura(vecina))
                    {
                        continue;
                    }

                    if (cerrados.Contains(vecina))
                    {
                        continue;
                    }

                    int nuevoPuntajeG = puntajeG[actual] + 1;

                    bool esMejorCamino =
                        !puntajeG.ContainsKey(vecina) ||
                        nuevoPuntajeG < puntajeG[vecina];

                    if (!esMejorCamino)
                    {
                        continue;
                    }

                    padres[vecina] = actual;
                    puntajeG[vecina] = nuevoPuntajeG;

                    int heuristica = DistanciaManhattan(vecina, destino);
                    int prioridad = nuevoPuntajeG + heuristica;

                    abiertos.Enqueue(vecina, prioridad);
                }
            }

            return new List<Posicion>();
        }

        public static string FormatearRuta(List<Posicion> ruta)
        {
            if (ruta.Count == 0)
            {
                return "Sin ruta segura conocida";
            }

            return string.Join(" -> ", ruta);
        }

        private static List<Posicion> ReconstruirRuta(
            Dictionary<Posicion, Posicion?> padres,
            Posicion destino)
        {
            var ruta = new List<Posicion>();

            Posicion? actual = destino;

            while (actual.HasValue)
            {
                ruta.Add(actual.Value);
                actual = padres[actual.Value];
            }

            ruta.Reverse();

            return ruta;
        }

        private static int DistanciaManhattan(Posicion origen, Posicion destino)
        {
            return Math.Abs(origen.X - destino.X) + Math.Abs(origen.Y - destino.Y);
        }
    }
}
