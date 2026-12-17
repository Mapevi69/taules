namespace Ex_5
{
    internal class Program
    {
        // EXERCICI 5. MITJANA
        static void Main(string[] args)
        {
            int[] aleatoris = GeneraTaula(8, 2026);
            Console.WriteLine(ConverteixAText(aleatoris));

            int suma = SumaTaula(aleatoris);
            Console.WriteLine("Suma: " + suma);

            double mitjana = CalculaMitjana(aleatoris);
            Console.WriteLine("Mitjana: " + Math.Round(mitjana, 2));
        }
        static int[] GeneraTaula(int quantitat, int llavor)
        {
            Random rnd = new Random(llavor);
            int[] taula = new int[quantitat];

            for (int i = 0; i < quantitat; i++)
            {
                taula[i] = rnd.Next(-100, 101);
            }

            return taula;
        }

        static int SumaTaula(int[] taula)
        {
            int suma = 0;

            for (int i = 0; i < taula.Length; i++)
            {
                suma += taula[i];
            }

            return suma;
        }
        static double CalculaMitjana(int[] taula)
        {
            int suma = SumaTaula(taula);
            return (double)suma / taula.Length;
        }
    }
}
