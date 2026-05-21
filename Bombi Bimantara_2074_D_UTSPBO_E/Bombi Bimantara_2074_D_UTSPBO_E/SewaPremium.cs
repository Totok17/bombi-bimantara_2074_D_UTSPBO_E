using System;
using System.Collections.Generic;
using System.Text;

namespace Bombi_Bimantara_2074_D_UTSPBO_E
{
    internal class SewaPremium : SewaKendaraan
    {
        public double hargaPerHari { get; set; }
        public double biayaSopir { get; set; }

        public SewaPremium(string namaPenyewa, string idSewa, string tipeMobil, double hargaPerHari, double biayaSopir) 
            : base(namaPenyewa, idSewa, tipeMobil)
        {
            hargaPerHari = hargaPerHari;
            this.biayaSopir = biayaSopir;
        }

        public override double hitungTotalSewa(int lamaHari)
        {
            return (hargaPerHari * lamaHari) + biayaSopir;
        }

        public void tampilInfoPremium()
        {
            Console.WriteLine($"Total Sewa : {hitungTotalSewa}");
        }
    }
}
