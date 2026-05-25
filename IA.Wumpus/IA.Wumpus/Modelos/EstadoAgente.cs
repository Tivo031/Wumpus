using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IA.Wumpus.Modelos
{
    public sealed class EstadoAgente
    {
        public Posicion Posicion { get; set; }
        public Direccion Direccion { get; set; }


        public bool TieneFlecha { get; set; } = true;
        public bool TieneOro { get; set; } = false;
        public bool WumpusVivo { get; set; } = true;
        
        public EstadoAgente(Posicion posicionInicial)
        {
            Posicion = posicionInicial;
            Direccion = Direccion.Derecha; // El agente comienza mirando hacia la derecha
            TieneOro = false;
            TieneFlecha = true;
            WumpusVivo = true;
        }

        public override string ToString()
        {
            return $"Agente en {Posicion}, Flecha: {(TieneFlecha ? "Sí" : "No")}, Oro: {(TieneOro ? "Sí" : "No")}, Wumpus Vivo: {(WumpusVivo ? "Sí" : "No")}";
        }
    }
}
