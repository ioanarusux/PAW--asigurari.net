using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REST_1059_RUSU_ANA_IOANA
{
    public enum StatusPolita
    {
        InAsteptare,
        Activa,
        Expirata,
        Anulata
    }
    public class PolitaAsigurare
    {
        public int PolitaId { get; set; }
        public int ClientId { get; set; }
        public int TipAsigurareId { get; set; }

        public DateTime DataStart { get; set; }
        public DateTime DataExpirare { get; set; }
        public decimal PretFinal { get; set; }
        public StatusPolita Status { get; set; }
        public bool EsteValabila()
        {
            return Status == StatusPolita.Activa && DataExpirare >= DateTime.Now;
        }
    }
}
