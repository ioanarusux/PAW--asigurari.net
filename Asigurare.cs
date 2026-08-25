using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REST_1059_RUSU_ANA_IOANA
{
    public class Asigurare
    {
        public int TipAsigurareId { get; set; }
        public string Denumire { get; set; }
        public string Descriere { get; set; }
        public decimal PretBaza { get; set; }

        public override string ToString()
        {
            return $"{Denumire} (Pretul de baza: {PretBaza} RON)";
        }
    }
}
