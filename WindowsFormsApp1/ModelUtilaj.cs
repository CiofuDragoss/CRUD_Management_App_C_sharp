using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class ModelUtilaj

    {
        public string Denumire { get; set; }
        public int IdUtil { get; set; }
        public decimal TarifZi { get; set; }
        public int Stoc { get; set; }
        public ModelUtilaj(string denumire, int idUtil, decimal tarifZi, int stoc)
        {
            Denumire = denumire;
            IdUtil = idUtil;
            TarifZi = tarifZi;
            Stoc = stoc;
        }

        
    }
}
