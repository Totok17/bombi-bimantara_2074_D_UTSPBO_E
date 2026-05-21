using System;
using System.Collections.Generic;
using System.Text;

namespace Bombi_Bimantara_2074_D_UTSPBO_E
{
    abstract class SewaKendaraan
    {
        public string namaPenyewa;
        public string idSewa;
        public string tipeMobil;

        public string NamaPenyewa
        {
            get { return namaPenyewa; }
            set { namaPenyewa = value; }
        }
        public string IdSewa
        {
            get { return idSewa; }
            set { idSewa = value; }
        }
        public string TipeMobil
        {
            get { return tipeMobil; }
            set { tipeMobil = value; }
        }

        public SewaKendaraan(string namaPenyewa, string idSewa, string tipeMobil)
        {
            this.namaPenyewa = namaPenyewa;
            this.idSewa = idSewa;
            this.tipeMobil = tipeMobil;
        }

        public void tampilInfo()
        {
            Console.WriteLine($"Nama : {namaPenyewa}| ID : {idSewa}| Tipe Mobil : {tipeMobil}");
        }
        public abstract double hitungTotalSewa(int lamaHari);
    }
}
