namespace Ex_3
{
    internal class Program
    {
        // EXERCICI 3. UNA TAULA ALEATÒRIA
        static void Main(string[] args)
        {
            int[] aleatoris = GeneraTaula(8, 2026);
            Console.WriteLine(ConverteixAText(aleatoris));

            int suma = SumaTaula(aleatoris);
            Console.WriteLine("Suma: " + suma);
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

        static string ConverteixAText(int[] taula)
        {
            string resultat = "[";

            for (int i = 0; i < taula.Length; i++)
            {
                if (i > 0)
                {
                    resultat += ", ";
                }
                resultat += taula[i];
            }

            resultat += "]";
            return resultat;
        }
    }
}
