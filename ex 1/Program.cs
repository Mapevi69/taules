namespace ex_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // EXERCICI 1. UNA TAULA EN UN TEXT
            int[] valors = { 10, 20, 30 };
            int[] buida = new int[0];

            Console.WriteLine(ConverteixAText(valors)); 
            Console.WriteLine(ConverteixAText(buida));  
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
