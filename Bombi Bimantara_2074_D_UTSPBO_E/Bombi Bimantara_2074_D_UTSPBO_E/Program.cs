namespace Bombi_Bimantara_2074_D_UTSPBO_E
{
    class program
    {
        //sewaReguler
        static void Main(string[] args)
        {

            //TIKET REGULER

            SewaReguler sewa1 = new SewaReguler("Edward", "REG-001", "SUV", 400000);
            int lamaHari = 3;

            sewa1.tampilInfo();
            double totalHarga = sewa1.hitungTotalSewa(lamaHari);
            Console.WriteLine($"Total Sewa : {totalHarga} ");
        }
    }
}