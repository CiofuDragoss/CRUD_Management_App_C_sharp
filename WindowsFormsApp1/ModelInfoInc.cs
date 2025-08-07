using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class ModelInfoInc
    {
        public int IdInchiriere { set; get; }
        public int IdUtilaj { get; set; }
        public int nrZile { get; set; }
        public decimal TarifZi { get; set; }
        public int stoc { get; set; }
        public decimal total { get; set; }
        public ModelInfoInc( int idUtilaj, int nrZile, decimal tarifZi,int stoc)
        {
            
            IdUtilaj = idUtilaj;
            this.nrZile = nrZile;
            TarifZi = tarifZi;
            this.stoc = stoc;
            this.total = stoc * nrZile * TarifZi;
        }
    }
}
