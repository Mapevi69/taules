namespace Ex_4
{
    internal class Program
    {
        // EXERCICI 4. SUMA

        static void Main(string[] args)
        {
            int[] aleatoris = GeneraTaula(8, 2026);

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
}
