namespace Labirintus
{
    internal class Program
    {
        static void Main(string[] args)
        {

            LabSim l1 = new LabSim("Lab2.txt");
            Console.WriteLine("5.feladat : Labirióntus adatai");
            Console.WriteLine($"\t Sorok száma: {l1.SorokSzama}");
            Console.WriteLine($"\t Oszlopok száma: {l1.OszlopokSzama}");
            Console.WriteLine($"\t Kijárat indexe: sor: {l1.KijaratSorIndex} oszlop: {l1.KijaratOszlopIndex}");

            Console.WriteLine("6.feladat : Labirintus");
            l1.KiirLab();

            Console.ReadKey();
            Console.Clear();
            l1.Utkereses();
            if (l1.KeresesKesz)
            {
                Console.WriteLine("Útvonal megtalálva");
            }
            if(l1.NincsMegoldas)
            {
                Console.WriteLine("NIncs megoldás");
            }


        }
    }
}
