using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NasaWPF
{
    public class Statisztika
    {
        public Statisztika(string kategoria, int darabszám, string atlagteher, string atlagkoltseg)
        {
            Kategoria = kategoria;
            Darabszám = darabszám;
            Atlagteher = atlagteher;
            Atlagkoltseg = atlagkoltseg;
        }

        public string Kategoria { get; private set; }
        public int Darabszám { get; private set; }
        public string Atlagteher { get; private set; }
        public string Atlagkoltseg { get; private set; }



    }
}
