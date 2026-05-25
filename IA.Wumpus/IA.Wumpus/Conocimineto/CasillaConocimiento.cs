using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IA.Wumpus.Modelos;

namespace IA.Wumpus.Conocimineto
{
    public class CasillaConocimiento
    {
        public Posicion Posicion { get; }

        public bool Visitada { get; set; }
        public bool Segura { get; set; }

        public bool NoTieneHoyo { get; set; }
        public bool NoTieneWumpus { get; set; }

        public bool PosibleHoyo { get; set; }
        public bool PosibleWumpus { get; set; }

        public bool HoyoConfirmado { get; set; }
        public bool WumpusConfirmado { get; set; }

        public bool? HayBrisa { get; set; }
        public bool? HayHedor { get; set; }
        public bool? HayResplandor { get; set; }

        public bool OroEncontrado { get; set; }

        public CasillaConocimiento(Posicion posicion)
        {
            Posicion = posicion;
        }

        public string ObtenerEtiqueta()
        {
            var etiquetas = new List<string>();

            if (Visitada) etiquetas.Add("V");
            if (Segura) etiquetas.Add("OK");

            if (HayBrisa == true) etiquetas.Add("Br");
            if (HayHedor == true) etiquetas.Add("He");
            if (OroEncontrado) etiquetas.Add("Oro");

            if (HoyoConfirmado)
            {
                etiquetas.Add("!Hoyo");
            }
            else if (PosibleHoyo)
            {
                etiquetas.Add("?Hoyo");
            }

            if (WumpusConfirmado)
            {
                etiquetas.Add("!W");
            }
            else if (PosibleWumpus)
            {
                etiquetas.Add("?W");
            }

            return etiquetas.Count == 0 ? "?" : string.Join(",", etiquetas);
        }

        public override string ToString()
        {
            return $"{Posicion}: {ObtenerEtiqueta()}";
        }
    }
}
