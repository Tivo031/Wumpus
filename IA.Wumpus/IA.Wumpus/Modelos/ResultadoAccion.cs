using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IA.Wumpus.Modelos
{
    public sealed class ResultadoAccion
    {
        public TipoAccion Acciones { get; set; }
        public Percepcion Percepcion { get; set; }
        public EstadoJuego EstadoJuego { get; set; }
        public string Mensaje { get; set; }

        public ResultadoAccion(TipoAccion accion, Percepcion percepcion, EstadoJuego estadoJuego, string mensaje)
        {
            this.Acciones = accion;
            this.Percepcion = percepcion;
            this.EstadoJuego = estadoJuego;
            this.Mensaje = mensaje;
        }

        public override string ToString()
        {
            return $"Acción: {this.Acciones}, Percepción: {this.Percepcion}, Estado del Juego: {this.EstadoJuego}, Mensaje: {this.Mensaje}";
        }
    }
}
