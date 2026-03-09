using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EuroGUI
{
    public class Eloadok
    {
        public Eloadok(int ev, string eloado, string cim, int helyezes, int pontszam)
        {
            Ev = ev;
            Eloado = eloado;
            Cim = cim;
            Helyezes = helyezes;
            Pontszam = pontszam;
        }

        public int Ev { get; set; }
        public string Eloado { get; set; }
        public string Cim { get; set; }
        public int Helyezes { get; set; }
        public int Pontszam { get; set; }

    }
}
