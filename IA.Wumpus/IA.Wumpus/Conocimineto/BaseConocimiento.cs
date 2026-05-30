using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IA.Wumpus.Modelos;

namespace IA.Wumpus.Conocimineto
{
    public class BaseConocimiento
    {
        private readonly Dictionary<Posicion, CasillaConocimiento> casillas;

        public int Ancho { get; }
        public int Alto { get; }
        public Posicion PosicionInicial { get; }

        public List<string> InferenciasRecientes { get; }
        public List<string> HistorialInferencias { get; }

        public BaseConocimiento(int ancho, int alto, Posicion posicionInicial)
        {
            if (ancho <= 0) throw new ArgumentException("El ancho debe ser mayor que cero.");
            if (alto <= 0) throw new ArgumentException("El alto debe ser mayor que cero.");

            Ancho = ancho;
            Alto = alto;
            PosicionInicial = posicionInicial;

            casillas = new Dictionary<Posicion, CasillaConocimiento>();

            InferenciasRecientes = new List<string>();
            HistorialInferencias = new List<string>();

            InicializarCasillas();

            MarcarSegura(
                posicionInicial,
                "La casilla inicial se considera segura por regla del entorno."
            );
        }

        private void InicializarCasillas()
        {
            for (int y = 1; y <= Alto; y++)
            {
                for (int x = 1; x <= Ancho; x++)
                {
                    var posicion = new Posicion(x, y);
                    casillas[posicion] = new CasillaConocimiento(posicion);
                }
            }
        }

        public CasillaConocimiento ObtenerCasilla(Posicion posicion)
        {
            if (!EstaDentroDelTablero(posicion))
            {
                throw new ArgumentException($"La posición {posicion} está fuera del tablero.");
            }

            return casillas[posicion];
        }

        public IEnumerable<CasillaConocimiento> ObtenerTodasLasCasillas()
        {
            return casillas.Values;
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

        public void RegistrarPercepcion(Posicion posicionAgente, Percepcion percepcion)
        {
            if (!EstaDentroDelTablero(posicionAgente))
            {
                throw new ArgumentException($"La posición {posicionAgente} está fuera del tablero.");
            }

            InferenciasRecientes.Clear();

            var casillaActual = ObtenerCasilla(posicionAgente);

            if (!casillaActual.Visitada)
            {
                casillaActual.Visitada = true;
                AgregarInferencia($"Visitada{posicionAgente}: el agente llegó a esta casilla.");
            }

            MarcarSegura(
                posicionAgente,
                "La casilla actual es segura porque el agente está vivo en ella."
            );

            casillaActual.HayBrisa = percepcion.Brisa;
            casillaActual.HayHedor = percepcion.Hedor;

            if (percepcion.Resplandor)
            {
                casillaActual.HayResplandor = true;
                casillaActual.OroEncontrado = true;

                AgregarInferencia($"Oro{posicionAgente}: se percibió resplandor en la casilla actual.");
            }
            else if (casillaActual.HayResplandor is null)
            {
                casillaActual.HayResplandor = false;
            }

            AgregarInferencia($"Percepción registrada en {posicionAgente}: {percepcion}.");

            AplicarReglaBrisa(posicionAgente, percepcion.Brisa);
            AplicarReglaHedor(posicionAgente, percepcion.Hedor);

            RecalcularInferenciasConfirmadas();
        }

        private void AplicarReglaBrisa(Posicion posicion, bool hayBrisa)
        {
            if (!hayBrisa)
            {
                foreach (var vecina in ObtenerVecinas(posicion))
                {
                    MarcarSinHoyo(
                        vecina,
                        $"NoBrisa{posicion} => las casillas vecinas no tienen hoyo."
                    );
                }

                return;
            }

            var candidatas = ObtenerCandidatasHoyo(posicion);

            if (candidatas.Count == 0)
            {
                AgregarInferencia($"Brisa{posicion}: la brisa ya está explicada por conocimiento previo.");
                return;
            }

            foreach (var candidata in candidatas)
            {
                MarcarPosibleHoyo(
                    candidata,
                    $"Brisa{posicion} => puede haber hoyo en alguna casilla vecina."
                );
            }
        }

        private void AplicarReglaHedor(Posicion posicion, bool hayHedor)
        {
            if (!hayHedor)
            {
                foreach (var vecina in ObtenerVecinas(posicion))
                {
                    MarcarSinWumpus(
                        vecina,
                        $"NoHedor{posicion} => las casillas vecinas no tienen Wumpus."
                    );
                }

                return;
            }

            var candidatas = ObtenerCandidatasWumpus(posicion);

            if (candidatas.Count == 0)
            {
                AgregarInferencia($"Hedor{posicion}: el hedor ya está explicado por conocimiento previo.");
                return;
            }

            foreach (var candidata in candidatas)
            {
                MarcarPosibleWumpus(
                    candidata,
                    $"Hedor{posicion} => puede haber Wumpus en alguna casilla vecina."
                );
            }
        }

        private List<Posicion> ObtenerCandidatasHoyo(Posicion posicionConBrisa)
        {
            return ObtenerVecinas(posicionConBrisa)
                .Where(posicion =>
                {
                    var casilla = ObtenerCasilla(posicion);

                    return casilla.HoyoConfirmado ||
                           (!casilla.NoTieneHoyo && !casilla.Segura);
                })
                .ToList();
        }

        private List<Posicion> ObtenerCandidatasWumpus(Posicion posicionConHedor)
        {
            return ObtenerVecinas(posicionConHedor)
                .Where(posicion =>
                {
                    var casilla = ObtenerCasilla(posicion);

                    return casilla.WumpusConfirmado ||
                           (!casilla.NoTieneWumpus && !casilla.Segura);
                })
                .ToList();
        }

        private bool MarcarSegura(Posicion posicion, string motivo)
        {
            var casilla = ObtenerCasilla(posicion);
            bool cambio = false;

            if (casilla.HoyoConfirmado || casilla.WumpusConfirmado)
            {
                return false;
            }

            if (!casilla.Segura)
            {
                casilla.Segura = true;
                cambio = true;
            }

            if (!casilla.NoTieneHoyo)
            {
                casilla.NoTieneHoyo = true;
                cambio = true;
            }

            if (!casilla.NoTieneWumpus)
            {
                casilla.NoTieneWumpus = true;
                cambio = true;
            }

            if (casilla.PosibleHoyo)
            {
                casilla.PosibleHoyo = false;
                cambio = true;
            }

            if (casilla.PosibleWumpus)
            {
                casilla.PosibleWumpus = false;
                cambio = true;
            }

            if (cambio)
            {
                AgregarInferencia($"Segura{posicion}: {motivo}");
            }

            return cambio;
        }

        private bool MarcarSinHoyo(Posicion posicion, string motivo)
        {
            var casilla = ObtenerCasilla(posicion);

            if (casilla.HoyoConfirmado)
            {
                return false;
            }

            bool cambio = false;

            if (!casilla.NoTieneHoyo)
            {
                casilla.NoTieneHoyo = true;
                cambio = true;
            }

            if (casilla.PosibleHoyo)
            {
                casilla.PosibleHoyo = false;
                cambio = true;
            }

            if (cambio)
            {
                AgregarInferencia($"NoHoyo{posicion}: {motivo}");
            }

            IntentarMarcarSegura(posicion);

            return cambio;
        }

        private bool MarcarSinWumpus(Posicion posicion, string motivo)
        {
            var casilla = ObtenerCasilla(posicion);

            if (casilla.WumpusConfirmado)
            {
                return false;
            }

            bool cambio = false;

            if (!casilla.NoTieneWumpus)
            {
                casilla.NoTieneWumpus = true;
                cambio = true;
            }

            if (casilla.PosibleWumpus)
            {
                casilla.PosibleWumpus = false;
                cambio = true;
            }

            if (cambio)
            {
                AgregarInferencia($"NoWumpus{posicion}: {motivo}");
            }

            IntentarMarcarSegura(posicion);

            return cambio;
        }

        private bool MarcarPosibleHoyo(Posicion posicion, string motivo)
        {
            var casilla = ObtenerCasilla(posicion);

            if (casilla.Segura || casilla.NoTieneHoyo || casilla.HoyoConfirmado)
            {
                return false;
            }

            if (casilla.PosibleHoyo)
            {
                return false;
            }

            casilla.PosibleHoyo = true;
            AgregarInferencia($"PosibleHoyo{posicion}: {motivo}");

            return true;
        }

        private bool MarcarPosibleWumpus(Posicion posicion, string motivo)
        {
            var casilla = ObtenerCasilla(posicion);

            if (casilla.Segura || casilla.NoTieneWumpus || casilla.WumpusConfirmado)
            {
                return false;
            }

            if (casilla.PosibleWumpus)
            {
                return false;
            }

            casilla.PosibleWumpus = true;
            AgregarInferencia($"PosibleWumpus{posicion}: {motivo}");

            return true;
        }

        private bool ConfirmarHoyo(Posicion posicion, string motivo)
        {
            var casilla = ObtenerCasilla(posicion);

            if (casilla.Segura || casilla.HoyoConfirmado)
            {
                return false;
            }

            casilla.HoyoConfirmado = true;
            casilla.PosibleHoyo = false;
            casilla.NoTieneHoyo = false;
            casilla.Segura = false;

            AgregarInferencia($"HoyoConfirmado{posicion}: {motivo}");

            return true;
        }

        private bool ConfirmarWumpus(Posicion posicion, string motivo)
        {
            var casilla = ObtenerCasilla(posicion);

            if (casilla.Segura || casilla.WumpusConfirmado)
            {
                return false;
            }

            casilla.WumpusConfirmado = true;
            casilla.PosibleWumpus = false;
            casilla.NoTieneWumpus = false;
            casilla.Segura = false;

            AgregarInferencia($"WumpusConfirmado{posicion}: {motivo}");

            // Se comenta para que el agente no asuma que existe un solo wumpus.
            //foreach (var otraCasilla in casillas.Values)
            //{
            //    if (!otraCasilla.Posicion.Equals(posicion))
            //    {
            //        MarcarSinWumpus(
            //            otraCasilla.Posicion,
            //            $"Solo existe un Wumpus; si está en {posicion}, no está en {otraCasilla.Posicion}."
            //        );
            //    }
            //}

            return true;
        }

        private bool IntentarMarcarSegura(Posicion posicion)
        {
            var casilla = ObtenerCasilla(posicion);

            if (casilla.Segura || casilla.HoyoConfirmado || casilla.WumpusConfirmado)
            {
                return false;
            }

            if (casilla.NoTieneHoyo && casilla.NoTieneWumpus)
            {
                casilla.Segura = true;
                casilla.PosibleHoyo = false;
                casilla.PosibleWumpus = false;

                AgregarInferencia(
                    $"Segura{posicion}: no tiene hoyo y no tiene Wumpus según la base de conocimiento."
                );

                return true;
            }

            return false;
        }

        private void RecalcularInferenciasConfirmadas()
        {
            bool huboCambio;
            int intentos = 0;

            do
            {
                intentos++;

                int marcasAntes = ContarMarcasDeConocimiento();

                foreach (var casilla in casillas.Values.Where(c => c.Visitada && c.HayBrisa == true))
                {
                    var candidatas = ObtenerCandidatasHoyo(casilla.Posicion);

                    if (candidatas.Count == 1)
                    {
                        ConfirmarHoyo(
                            candidatas[0],
                            $"Brisa{casilla.Posicion} solo puede explicarse por un hoyo en {candidatas[0]}."
                        );
                    }
                }

                foreach (var casilla in casillas.Values.Where(c => c.Visitada && c.HayHedor == true))
                {
                    var candidatas = ObtenerCandidatasWumpus(casilla.Posicion);

                    if (candidatas.Count == 1)
                    {
                        ConfirmarWumpus(
                            candidatas[0],
                            $"Hedor{casilla.Posicion} solo puede explicarse por el Wumpus en {candidatas[0]}."
                        );
                    }
                }

                foreach (var posicion in casillas.Keys)
                {
                    IntentarMarcarSegura(posicion);
                }

                int marcasDespues = ContarMarcasDeConocimiento();

                huboCambio = marcasAntes != marcasDespues;

            } while (huboCambio && intentos < 10);
        }

        private int ContarMarcasDeConocimiento()
        {
            int total = 0;

            foreach (var casilla in casillas.Values)
            {
                if (casilla.Visitada) total++;
                if (casilla.Segura) total++;
                if (casilla.NoTieneHoyo) total++;
                if (casilla.NoTieneWumpus) total++;
                if (casilla.PosibleHoyo) total++;
                if (casilla.PosibleWumpus) total++;
                if (casilla.HoyoConfirmado) total++;
                if (casilla.WumpusConfirmado) total++;
                if (casilla.OroEncontrado) total++;
            }

            return total;
        }

        public bool EsSegura(Posicion posicion)
        {
            return ObtenerCasilla(posicion).Segura;
        }

        public bool FueVisitada(Posicion posicion)
        {
            return ObtenerCasilla(posicion).Visitada;
        }

        public List<Posicion> ObtenerCasillasSegurasNoVisitadas()
        {
            return casillas.Values
                .Where(c => c.Segura && !c.Visitada)
                .Select(c => c.Posicion)
                .ToList();
        }

        public List<string> ObtenerProposiciones()
        {
            var proposiciones = new List<string>();

            foreach (var casilla in casillas.Values.OrderBy(c => c.Posicion.Y).ThenBy(c => c.Posicion.X))
            {
                int x = casilla.Posicion.X;
                int y = casilla.Posicion.Y;

                if (casilla.Visitada) proposiciones.Add($"Visitada({x},{y})");
                if (casilla.Segura) proposiciones.Add($"Segura({x},{y})");

                if (casilla.HayBrisa == true) proposiciones.Add($"Brisa({x},{y})");
                if (casilla.HayBrisa == false && casilla.Visitada) proposiciones.Add($"NoBrisa({x},{y})");

                if (casilla.HayHedor == true) proposiciones.Add($"Hedor({x},{y})");
                if (casilla.HayHedor == false && casilla.Visitada) proposiciones.Add($"NoHedor({x},{y})");

                if (casilla.NoTieneHoyo) proposiciones.Add($"NoHoyo({x},{y})");
                if (casilla.NoTieneWumpus) proposiciones.Add($"NoWumpus({x},{y})");

                if (casilla.PosibleHoyo) proposiciones.Add($"PosibleHoyo({x},{y})");
                if (casilla.PosibleWumpus) proposiciones.Add($"PosibleWumpus({x},{y})");

                if (casilla.HoyoConfirmado) proposiciones.Add($"Hoyo({x},{y})");
                if (casilla.WumpusConfirmado) proposiciones.Add($"Wumpus({x},{y})");

                if (casilla.OroEncontrado) proposiciones.Add($"Oro({x},{y})");
            }

            return proposiciones;
        }

        public string ObtenerResumen()
        {
            int visitadas = casillas.Values.Count(c => c.Visitada);
            int seguras = casillas.Values.Count(c => c.Segura);
            int posiblesHoyos = casillas.Values.Count(c => c.PosibleHoyo);
            int posiblesWumpus = casillas.Values.Count(c => c.PosibleWumpus);
            int hoyosConfirmados = casillas.Values.Count(c => c.HoyoConfirmado);
            int wumpusConfirmados = casillas.Values.Count(c => c.WumpusConfirmado);

            return $"Visitadas: {visitadas} | Seguras: {seguras} | Posibles hoyos: {posiblesHoyos} | Posibles Wumpus: {posiblesWumpus} | Hoyos confirmados: {hoyosConfirmados} | Wumpus confirmados: {wumpusConfirmados}";
        }

        private void AgregarInferencia(string inferencia)
        {
            if (!InferenciasRecientes.Contains(inferencia))
            {
                InferenciasRecientes.Add(inferencia);
            }

            HistorialInferencias.Add(inferencia);
        }
    }
}
