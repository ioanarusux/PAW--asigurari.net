using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REST_1059_RUSU_ANA_IOANA
{
    public class Client
    {
        public int ClientId { get; set; }
        public string Nume { get; set; }
        public string Prenume { get; set; }
        public string CNP { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
       // public string Adresa { get; set; }

        public string NumeComplet => $"{Nume} {Prenume}";

        public override string ToString()
        {
            return $"{Nume} {Prenume} - {Telefon}";
        }
    }
}
