namespace Ex_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] aleatoris = GeneraTaula(8, 2026);
            Console.WriteLine(ConverteixAText(aleatoris));

            int suma = SumaTaula(aleatoris);
            Console.WriteLine("Suma: " + suma);

            double mitjana = CalculaMitjana(aleatoris);
            Console.WriteLine("Mitjana: " + Math.Round(mitjana, 2));

            int posicioMinim = CalculaPosicioMinim(aleatoris);
            Console.WriteLine("El mínim és " + aleatoris[posicioMinim] + ", a la posició " + posicioMinim);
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
        static int CalculaPosicioMinim(int[] taula)
        {
            int posMinim = 0;

            for (int i = 1; i < taula.Length; i++)
            {
                if (taula[i] < taula[posMinim])
                {
                    posMinim = i;
                }
            }

            return posMinim;
        }
    }
}
