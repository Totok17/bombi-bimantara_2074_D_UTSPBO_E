using System;
using System.Collections.Generic;
using System.Text;

namespace Bombi_Bimantara_2074_D_UTSPBO_E
{
    internal class SewaReguler : SewaKendaraan
    {
        public double hargaPerHari { get; set; }

        public SewaReguler(string namaPenumpang, string idSewa, string tipeMobil, double hargaPerHari): base ( namaPenumpang, idSewa, tipeMobil)
        {
            hargaPerHari = hargaPerHari;
        }

        public override double hitungTotalSewa(int lamaHari)
        {
            return hargaPerHari * lamaHari;
        }
        public void tampilInfoReguler()
        {
            base.tampilInfo();
            Console.WriteLine($"Total : {hitungTotalSewa}");
        }
    }
}
