namespace Ex_2
{
    internal class Program
    {
        // EXERCICI 2. ELS PRIMERS NATURALS

        static void Main(string[] args)
        {
            int[] naturals = OmpleNaturals(6);
            Console.WriteLine(ConverteixAText(naturals));
        }
        static int[] OmpleNaturals(int quantitat)
        {
            int[] taula = new int[quantitat];

            for (int i = 0; i < quantitat; i++)
            {
                taula[i] = i + 1;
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
