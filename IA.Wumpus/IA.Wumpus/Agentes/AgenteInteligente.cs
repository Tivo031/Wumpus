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
            if (mundo.EstadoJuego != EstadoJuego.EnProgreso)
            {
                DecisionActual = "El juego ya terminó. El agente no realizará más acciones.";
                return TipoAccion.Ninguno;
            }

            if (percepcionActual.Resplandor && !mundo.EstadoAgente.TieneOro)
            {
                planAcciones.Clear();
                RutaActual = new List<Posicion>();

                DecisionActual = "El agente percibe resplandor, por lo tanto decide agarrar el oro.";
                return TipoAccion.Agarrar;
            }

            if (mundo.EstadoAgente.TieneOro)
            {
                planAcciones.Clear();
                return DecidirConOro(mundo, baseConocimiento);
            }

            if (planAcciones.Count > 0)
            {
                var accionPlaneada = planAcciones.Dequeue();
                DecisionActual = $"Ejecutando acción planeada: {accionPlaneada}.";
                return accionPlaneada;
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

            // 1. Si al frente hay una casilla segura no visitada, avanzar.
            // Esto evita giros innecesarios.
            var posicionFrente = ObtenerPosicionFrente(
                posicionActual,
                mundo.EstadoAgente.Direccion
            );

            if (baseConocimiento.EstaDentroDelTablero(posicionFrente) &&
                baseConocimiento.EsSegura(posicionFrente) &&
                !baseConocimiento.FueVisitada(posicionFrente))
            {
                DecisionActual =
                    $"El agente tiene una casilla segura no visitada al frente ({posicionFrente}), por lo tanto avanza.";

                RutaActual = new List<Posicion>
        {
            posicionActual,
            posicionFrente
        };

                return TipoAccion.Avanzar;
            }

            // 2. BFS selecciona una casilla segura no visitada.
            var rutaBfs = BuscadorRutas.BuscarRutaHaciaSeguraNoVisitadaBfs(
                baseConocimiento,
                posicionActual
            );

            if (rutaBfs.Count > 1)
            {
                var objetivo = rutaBfs.Last();

                // 3. A* calcula la ruta hacia el objetivo encontrado por BFS.
                var rutaAEstrella = BuscadorRutas.BuscarRutaAEstrella(
                    baseConocimiento,
                    posicionActual,
                    objetivo
                );

                if (PrepararPlanDesdeRuta(
                        mundo,
                        rutaAEstrella,
                        $"BFS seleccionó {objetivo} como casilla segura no visitada. A* calculó la ruta hacia ese objetivo."))
                {
                    return planAcciones.Dequeue();
                }

                // Respaldo: si A* falla, usar directamente la ruta BFS.
                if (PrepararPlanDesdeRuta(
                        mundo,
                        rutaBfs,
                        $"BFS encontró una ruta segura hacia {objetivo}."))
                {
                    return planAcciones.Dequeue();
                }
            }

            // 4. Si no hay casillas seguras nuevas, regresar o salir.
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

        private List<Posicion> BuscarRutaSeguraMasComoda(
    EntornoWumpus mundo,
    BaseConocimiento baseConocimiento)
        {
            var origen = mundo.EstadoAgente.Posicion;
            var direccionActual = mundo.EstadoAgente.Direccion;

            var objetivos = baseConocimiento
                .ObtenerCasillasSegurasNoVisitadas();

            var mejorRuta = new List<Posicion>();
            int mejorPuntaje = int.MaxValue;

            foreach (var objetivo in objetivos)
            {
                var ruta = BuscadorRutas.BuscarRutaAEstrella(
                    baseConocimiento,
                    origen,
                    objetivo
                );

                if (ruta.Count <= 1)
                {
                    continue;
                }

                var acciones = ConvertirRutaEnAcciones(
                    ruta,
                    direccionActual
                );

                if (acciones.Count == 0)
                {
                    continue;
                }

                int cantidadGiros = acciones.Count(a =>
                    a == TipoAccion.GirarIzquierda ||
                    a == TipoAccion.GirarDerecha
                );

                int casillasYaVisitadasEnRuta = ruta.Count(posicion =>
                    baseConocimiento.FueVisitada(posicion)
                );

                /*
                 * Puntaje:
                 * - acciones.Count mide el costo real del plan.
                 * - cantidadGiros * 3 penaliza rutas con muchos giros.
                 * - casillasYaVisitadasEnRuta penaliza estar regresando demasiado.
                 */
                int puntaje =
                    acciones.Count +
                    cantidadGiros * 3 +
                    casillasYaVisitadasEnRuta;

                bool esMejor =
                    puntaje < mejorPuntaje ||
                    (puntaje == mejorPuntaje && ruta.Count < mejorRuta.Count);

                if (esMejor)
                {
                    mejorPuntaje = puntaje;
                    mejorRuta = ruta;
                }
            }

            return mejorRuta;
        }

        private static Posicion ObtenerPosicionFrente(
            Posicion posicion,
            Direccion direccion)
        {
            return direccion switch
            {
                Direccion.Arriba => new Posicion(posicion.X, posicion.Y + 1),
                Direccion.Abajo => new Posicion(posicion.X, posicion.Y - 1),
                Direccion.Derecha => new Posicion(posicion.X + 1, posicion.Y),
                Direccion.Izquierda => new Posicion(posicion.X - 1, posicion.Y),
                _ => posicion
            };
        }
    }
}
