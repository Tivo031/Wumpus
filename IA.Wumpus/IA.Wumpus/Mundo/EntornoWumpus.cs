using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IA.Wumpus.Modelos;

namespace IA.Wumpus.Mundo
{
    public class EntornoWumpus
    {
        private readonly Dictionary<Posicion, CasillaMundo> casilla;

        public int Ancho { get; }
        public int Alto { get; }
        public int Puntuacion { get; private set; } = 0;

        public EstadoAgente EstadoAgente { get; }
        public EstadoJuego EstadoJuego { get; private set; }

        public bool WumpusVivo { get; private set; }

        public Posicion PosicionInicial { get; }

        public List<ResultadoAccion> HistorialAcciones { get; } = new List<ResultadoAccion>();

        public EntornoWumpus(int ancho, int alto)
        {
            if (ancho <= 0) throw new ArgumentException("El ancho debe ser mayor que cero.");
            if (alto <= 0) throw new ArgumentException("El alto debe ser mayor que cero.");

            Ancho = ancho;
            Alto = alto;
            Puntuacion = 0;
            this.PosicionInicial = new Posicion(1, 1);

            EstadoAgente = new EstadoAgente(this.PosicionInicial);
            EstadoJuego = EstadoJuego.EnProgreso;
            WumpusVivo = true;

            casilla = new Dictionary<Posicion, CasillaMundo>();
            this.HistorialAcciones = new List<ResultadoAccion>();

            this.InicializarCasillas();
        }

        public void InicializarCasillas()
        {
            for (int x = 1; x <= Ancho; x++)
            {
                for (int y = 1; y <= Alto; y++)
                {
                    var posicion = new Posicion(x, y);
                    casilla[posicion] = new CasillaMundo(posicion);
                }
            }
        }

        public CasillaMundo ObtenerCasilla(Posicion posicion)
        {
            if (casilla.TryGetValue(posicion, out var casillaMundo))
            {
                return casillaMundo;
            }
            else
            {
                throw new ArgumentException($"La posición {posicion} está fuera de los límites del mundo.");
            }
        }

        public IEnumerable<CasillaMundo> ObtenerTodasLasCasillas()
        {
            return casilla.Values;
        }

        public bool EstaDentroDelTablero(Posicion posicion)
        {
            return posicion.X >= 1 &&
                   posicion.X <= Ancho &&
                   posicion.Y >= 1 &&
                   posicion.Y <= Alto;
        }

        public List<Posicion> ObtenerVecinas(Posicion posicion)
        {
            var posiblesVecinas = new List<Posicion>
            {
            new Posicion(posicion.X + 1, posicion.Y),
            new Posicion(posicion.X - 1, posicion.Y),
            new Posicion(posicion.X, posicion.Y + 1),
            new Posicion(posicion.X, posicion.Y - 1)
            };

            return posiblesVecinas
                .Where(EstaDentroDelTablero)
                .ToList();
        }

        public void ColocarHoyo(Posicion posicion)
        {
            ValidarPosicionDistintaAlInicio(posicion);

            ObtenerCasilla(posicion).TieneHoyo = true;
        }

        public void ColocarWumpus(Posicion posicion)
        {
            ValidarPosicionDistintaAlInicio(posicion);

            ObtenerCasilla(posicion).TieneWumpus = true;
        }

        public void ColocarOro(Posicion posicion)
        {
            ValidarPosicionDistintaAlInicio(posicion);

            ObtenerCasilla(posicion).TieneOro = true;
        }

        private void ValidarPosicionDistintaAlInicio(Posicion posicion)
        {
            if (!EstaDentroDelTablero(posicion))
            {
                throw new ArgumentException($"La posición {posicion} está fuera del tablero.");
            }

            if (posicion.Equals(PosicionInicial))
            {
                throw new InvalidOperationException("No se puede colocar peligro u oro en la casilla inicial [1,1].");
            }
        }

        public Percepcion ObtenerPercepcionActual(bool huboGolpe = false, bool huboGrito = false)
        {
            var posicionActual = EstadoAgente.Posicion;
            var casillaActual = ObtenerCasilla(posicionActual);
            var vecinas = ObtenerVecinas(posicionActual);

            bool hayHedor = false;
            bool hayBrisa = false;

            if (casillaActual.TieneWumpus && WumpusVivo)
            {
                hayHedor = true;
            }

            foreach (var vecina in vecinas)
            {
                var casillaVecina = ObtenerCasilla(vecina);

                if (casillaVecina.TieneWumpus && WumpusVivo)
                {
                    hayHedor = true;
                }

                if (casillaVecina.TieneHoyo)
                {
                    hayBrisa = true;
                }
            }

            return new Percepcion
            {
                Hedor = hayHedor,
                Brisa = hayBrisa,
                Resplandor = casillaActual.TieneOro,
                Golpe = huboGolpe,
                Grito = huboGrito
            };
        }

        public ResultadoAccion EjecutarAccion(TipoAccion accion)
        {
            if (EstadoJuego != EstadoJuego.EnProgreso)
            {
                var percepcionFinal = ObtenerPercepcionActual();

                return new ResultadoAccion(
                    accion,
                    percepcionFinal,
                    EstadoJuego,
                    "El juego ya finalizó."
                );
            }

            if (accion != TipoAccion.Ninguno)
            {
                Puntuacion -= 1;

                if (accion == TipoAccion.Disparar)
                {
                    Puntuacion -= 10;
                }
            }

            ResultadoAccion resultado = accion switch
            {
                TipoAccion.Avanzar => Avanzar(),
                TipoAccion.GirarIzquierda => GirarIzquierda(),
                TipoAccion.GirarDerecha => GirarDerecha(),
                TipoAccion.Agarrar => AgarrarOro(),
                TipoAccion.Disparar => DispararFlecha(),
                TipoAccion.Salir => SalirDelMundo(),
                _ => CrearResultado(accion, ObtenerPercepcionActual(), "No se realizó ninguna acción.")
            };

            HistorialAcciones.Add(resultado);
            return resultado;
        }

        private ResultadoAccion Avanzar()
        {
            var nuevaPosicion = CalcularSiguientePosicion();

            if (!EstaDentroDelTablero(nuevaPosicion))
            {
                var percepcionGolpe = ObtenerPercepcionActual(huboGolpe: true);

                return CrearResultado(
                    TipoAccion.Avanzar,
                    percepcionGolpe,
                    "El agente intentó avanzar, pero chocó contra una pared."
                );
            }

            EstadoAgente.Posicion = nuevaPosicion;

            VerificarPeligrosDeLaCasillaActual();

            var percepcion = ObtenerPercepcionActual();

            return CrearResultado(
                TipoAccion.Avanzar,
                percepcion,
                $"El agente avanzó a la casilla {EstadoAgente.Posicion}."
            );
        }

        private ResultadoAccion GirarIzquierda()
        {
            EstadoAgente.Direccion = EstadoAgente.Direccion switch
            {
                Direccion.Arriba => Direccion.Izquierda,
                Direccion.Izquierda => Direccion.Abajo,
                Direccion.Abajo => Direccion.Derecha,
                Direccion.Derecha => Direccion.Arriba,
                _ => EstadoAgente.Direccion
            };

            return CrearResultado(
                TipoAccion.GirarIzquierda,
                ObtenerPercepcionActual(),
                $"El agente giró a la izquierda. Ahora mira hacia {EstadoAgente.Direccion}."
            );
        }

        private ResultadoAccion GirarDerecha()
        {
            EstadoAgente.Direccion = EstadoAgente.Direccion switch
            {
                Direccion.Arriba => Direccion.Derecha,
                Direccion.Derecha => Direccion.Abajo,
                Direccion.Abajo => Direccion.Izquierda,
                Direccion.Izquierda => Direccion.Arriba,
                _ => EstadoAgente.Direccion
            };

            return CrearResultado(
                TipoAccion.GirarDerecha,
                ObtenerPercepcionActual(),
                $"El agente giró a la derecha. Ahora mira hacia {EstadoAgente.Direccion}."
            );
        }

        private ResultadoAccion AgarrarOro()
        {
            var casillaActual = ObtenerCasilla(EstadoAgente.Posicion);

            if (!casillaActual.TieneOro)
            {
                return CrearResultado(
                    TipoAccion.Agarrar,
                    ObtenerPercepcionActual(),
                    "El agente intentó agarrar oro, pero no hay oro en esta casilla."
                );
            }

            casillaActual.TieneOro = false;
            EstadoAgente.TieneOro = true;

            this.Puntuacion += 1000;

            return CrearResultado(
                TipoAccion.Agarrar,
                ObtenerPercepcionActual(),
                "El agente agarró el oro."
            );
        }

        private ResultadoAccion DispararFlecha()
        {
            if (!EstadoAgente.TieneFlecha)
            {
                return CrearResultado(
                    TipoAccion.Disparar,
                    ObtenerPercepcionActual(),
                    "El agente intentó disparar, pero ya no tiene flecha."
                );
            }

            EstadoAgente.TieneFlecha = false;

            bool wumpusMuerto = LaFlechaImpactaAlWumpus();

            if (wumpusMuerto)
            {
                WumpusVivo = false;

                return CrearResultado(
                    TipoAccion.Disparar,
                    ObtenerPercepcionActual(huboGrito: true),
                    "La flecha impactó al Wumpus. Se escuchó un grito."
                );
            }

            return CrearResultado(
                TipoAccion.Disparar,
                ObtenerPercepcionActual(),
                "La flecha no impactó al Wumpus."
            );
        }

        private bool LaFlechaImpactaAlWumpus()
        {
            var posicionFlecha = EstadoAgente.Posicion;

            while (true)
            {
                posicionFlecha = CalcularSiguientePosicionDesde(posicionFlecha, EstadoAgente.Direccion);

                if (!EstaDentroDelTablero(posicionFlecha))
                {
                    return false;
                }

                var casilla = ObtenerCasilla(posicionFlecha);

                if (casilla.TieneWumpus && WumpusVivo)
                {
                    return true;
                }
            }
        }

        private ResultadoAccion SalirDelMundo()
        {
            if (!EstadoAgente.Posicion.Equals(PosicionInicial))
            {
                return CrearResultado(
                    TipoAccion.Salir,
                    ObtenerPercepcionActual(),
                    "El agente solo puede salir desde la casilla inicial [1,1]."
                );
            }

            if (EstadoAgente.TieneOro)
            {
                EstadoJuego = EstadoJuego.Victoria;

                return CrearResultado(
                    TipoAccion.Salir,
                    ObtenerPercepcionActual(),
                    "El agente salió con el oro. Juego ganado."
                );
            }

            EstadoJuego = EstadoJuego.Abandono;

            return CrearResultado(
                TipoAccion.Salir,
                ObtenerPercepcionActual(),
                "El agente salió sin el oro. Juego finalizado."
            );
        }

        private void VerificarPeligrosDeLaCasillaActual()
        {
            var casillaActual = ObtenerCasilla(EstadoAgente.Posicion);

            if (casillaActual.TieneHoyo)
            {
                EstadoAgente.WumpusVivo = false;
                EstadoJuego = EstadoJuego.MuerteHoyo;
                Puntuacion -= 1000;
                return;
            }

            if (casillaActual.TieneWumpus && WumpusVivo)
            {
                EstadoAgente.WumpusVivo = false;
                EstadoJuego = EstadoJuego.MuerteWumpus;
                Puntuacion -= 1000;
            }
        }

        private Posicion CalcularSiguientePosicion()
        {
            return CalcularSiguientePosicionDesde(EstadoAgente.Posicion, EstadoAgente.Direccion);
        }

        private Posicion CalcularSiguientePosicionDesde(Posicion posicion, Direccion direccion)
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

        private ResultadoAccion CrearResultado(TipoAccion accion, Percepcion percepcion, string mensaje)
        {
            return new ResultadoAccion(accion, percepcion, EstadoJuego, mensaje);
        }
    }
    }
