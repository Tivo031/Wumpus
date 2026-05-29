using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IA.Wumpus.Busqueda;
using IA.Wumpus.Conocimineto;
using IA.Wumpus.Modelos;
using IA.Wumpus.Mundo;

namespace IA.Wumpus.Agentes
{
    public sealed class AgenteInteligente
    {
        private readonly Queue<TipoAccion> planAcciones = new();

        public string DecisionActual { get; private set; } = "El agente todavía no ha tomado una decisión.";
        public List<Posicion> RutaActual { get; private set; } = new();

        public TipoAccion DecidirSiguienteAccion(
            EntornoWumpus mundo,
            BaseConocimiento baseConocimiento,
            Percepcion percepcionActual)
        {
            if (mundo.EstadoJuego != EstadoJuego.EnProgreso || !mundo.EstadoAgente.WumpusVivo)
            {
                DecisionActual = "El juego ya terminó. El agente no realizará más acciones.";
                return TipoAccion.Ninguno;
            }

            if (planAcciones.Count > 0)
            {
                var accionPlaneada = planAcciones.Dequeue();
                DecisionActual = $"Ejecutando acción planeada: {accionPlaneada}.";
                return accionPlaneada;
            }

            if (percepcionActual.Resplandor && !mundo.EstadoAgente.TieneOro)
            {
                DecisionActual = "El agente percibe resplandor, por lo tanto decide agarrar el oro.";
                RutaActual = new List<Posicion>();
                return TipoAccion.Agarrar;
            }

            if (mundo.EstadoAgente.TieneOro)
            {
                return DecidirConOro(mundo, baseConocimiento);
            }

            return DecidirExploracion(mundo, baseConocimiento);
        }

        public void LimpiarPlan()
        {
            planAcciones.Clear();
            RutaActual.Clear();
            DecisionActual = "Plan descartado.";
        }

        private TipoAccion DecidirConOro(
            EntornoWumpus mundo,
            BaseConocimiento baseConocimiento)
        {
            var posicionActual = mundo.EstadoAgente.Posicion;

            if (posicionActual.Equals(mundo.PosicionInicial))
            {
                DecisionActual = "El agente tiene el oro y está en [1,1], por lo tanto decide salir.";
                RutaActual = new List<Posicion>();
                return TipoAccion.Salir;
            }

            var rutaRegreso = BuscadorRutas.BuscarRutaAEstrella(
                baseConocimiento,
                posicionActual,
                mundo.PosicionInicial
            );

            if (PrepararPlanDesdeRuta(
                    mundo,
                    rutaRegreso,
                    "El agente tiene el oro y usará A* para regresar al inicio."))
            {
                return planAcciones.Dequeue();
            }

            DecisionActual = "El agente tiene el oro, pero no encontró una ruta segura al inicio.";
            return TipoAccion.Ninguno;
        }

        private TipoAccion DecidirExploracion(
    EntornoWumpus mundo,
    BaseConocimiento baseConocimiento)
        {
            var posicionActual = mundo.EstadoAgente.Posicion;

            // 1. BFS se usa para encontrar la casilla segura no visitada más cercana.
            var rutaBfs = BuscadorRutas.BuscarRutaHaciaSeguraNoVisitadaBfs(
                baseConocimiento,
                posicionActual
            );

            if (rutaBfs.Count > 1)
            {
                var objetivo = rutaBfs.Last();

                // 2. A* se usa para calcular la ruta óptima hacia el objetivo encontrado por BFS.
                var rutaAEstrella = BuscadorRutas.BuscarRutaAEstrella(
                    baseConocimiento,
                    posicionActual,
                    objetivo
                );

                if (PrepararPlanDesdeRuta(
                        mundo,
                        rutaAEstrella,
                        $"BFS seleccionó {objetivo} como casilla segura no visitada. A* calculó la ruta óptima hacia ese objetivo."))
                {
                    return planAcciones.Dequeue();
                }

                // Respaldo por seguridad: si A* no encontró ruta, se usa la ruta BFS.
                if (PrepararPlanDesdeRuta(
                        mundo,
                        rutaBfs,
                        $"BFS encontró una ruta segura hacia {objetivo}. A* no encontró ruta, se usa BFS como respaldo."))
                {
                    return planAcciones.Dequeue();
                }
            }

            // Si no hay casillas seguras nuevas, intenta volver al inicio usando A*.
            if (posicionActual.Equals(mundo.PosicionInicial))
            {
                DecisionActual = "No hay más casillas seguras conocidas para explorar. El agente decide salir sin oro.";
                RutaActual = new List<Posicion>();
                return TipoAccion.Salir;
            }

            var rutaRegreso = BuscadorRutas.BuscarRutaAEstrella(
                baseConocimiento,
                posicionActual,
                mundo.PosicionInicial
            );

            if (PrepararPlanDesdeRuta(
                    mundo,
                    rutaRegreso,
                    "No hay casillas seguras nuevas. El agente usará A* para volver al inicio."))
            {
                return planAcciones.Dequeue();
            }

            DecisionActual = "El agente no encontró ninguna acción segura.";
            return TipoAccion.Ninguno;
        }

        private bool PrepararPlanDesdeRuta(
            EntornoWumpus mundo,
            List<Posicion> ruta,
            string motivo)
        {
            RutaActual = ruta;

            if (ruta.Count <= 1)
            {
                return false;
            }

            var acciones = ConvertirRutaEnAcciones(
                ruta,
                mundo.EstadoAgente.Direccion
            );

            if (acciones.Count == 0)
            {
                return false;
            }

            foreach (var accion in acciones)
            {
                planAcciones.Enqueue(accion);
            }

            DecisionActual = $"{motivo} Ruta: {BuscadorRutas.FormatearRuta(ruta)}";
            return true;
        }

        private static List<TipoAccion> ConvertirRutaEnAcciones(
            List<Posicion> ruta,
            Direccion direccionInicial)
        {
            var acciones = new List<TipoAccion>();
            var direccionActual = direccionInicial;

            for (int i = 1; i < ruta.Count; i++)
            {
                var posicionActual = ruta[i - 1];
                var siguientePosicion = ruta[i];

                var direccionDeseada = ObtenerDireccionEntre(
                    posicionActual,
                    siguientePosicion
                );

                var giros = ObtenerGirosNecesarios(
                    direccionActual,
                    direccionDeseada
                );

                acciones.AddRange(giros);
                acciones.Add(TipoAccion.Avanzar);

                direccionActual = direccionDeseada;
            }

            return acciones;
        }

        private static Direccion ObtenerDireccionEntre(
            Posicion origen,
            Posicion destino)
        {
            if (destino.X == origen.X + 1 && destino.Y == origen.Y)
            {
                return Direccion.Derecha;
            }

            if (destino.X == origen.X - 1 && destino.Y == origen.Y)
            {
                return Direccion.Izquierda;
            }

            if (destino.X == origen.X && destino.Y == origen.Y + 1)
            {
                return Direccion.Arriba;
            }

            if (destino.X == origen.X && destino.Y == origen.Y - 1)
            {
                return Direccion.Abajo;
            }

            throw new InvalidOperationException(
                $"No se puede calcular dirección entre {origen} y {destino} porque no son casillas vecinas."
            );
        }

        private static List<TipoAccion> ObtenerGirosNecesarios(
            Direccion direccionActual,
            Direccion direccionDeseada)
        {
            var acciones = new List<TipoAccion>();

            int indiceActual = ObtenerIndiceDireccion(direccionActual);
            int indiceDeseado = ObtenerIndiceDireccion(direccionDeseada);

            int diferencia = (indiceDeseado - indiceActual + 4) % 4;

            if (diferencia == 0)
            {
                return acciones;
            }

            if (diferencia == 1)
            {
                acciones.Add(TipoAccion.GirarDerecha);
                return acciones;
            }

            if (diferencia == 3)
            {
                acciones.Add(TipoAccion.GirarIzquierda);
                return acciones;
            }

            acciones.Add(TipoAccion.GirarDerecha);
            acciones.Add(TipoAccion.GirarDerecha);

            return acciones;
        }

        private static int ObtenerIndiceDireccion(Direccion direccion)
        {
            return direccion switch
            {
                Direccion.Arriba => 0,
                Direccion.Derecha => 1,
                Direccion.Abajo => 2,
                Direccion.Izquierda => 3,
                _ => 0
            };
        }
    }
}
