namespace Taules
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Exercici 1");
            int[] valors = { 10, 20, 30 };
            int[] buida = new int[0];
            Console.WriteLine(ConverteixAText(valors));
            Console.WriteLine(ConverteixAText(buida));

            Console.WriteLine("--- Exercici 2");
            int[] naturals = OmpleNaturals(6);
            Console.WriteLine(ConverteixAText(naturals));

            Console.WriteLine("--- Exercici 3");
            int[] aleatoris = GeneraTaula(8, 2026);
            Console.WriteLine(ConverteixAText(aleatoris));
            int suma = SumaTaula(aleatoris);
            Console.WriteLine("Suma: " + suma);

            Console.WriteLine("--- Exercici 4");
            int[] aleatoris = GeneraTaula(8, 2026);

            int suma = SumaTaula(aleatoris);
            Console.WriteLine("Suma: " + suma);

            Console.WriteLine("--- Exercici 5");
            int[] aleatoris = GeneraTaula(8, 2026);
            Console.WriteLine(ConverteixAText(aleatoris));

            int suma = SumaTaula(aleatoris);
            Console.WriteLine("Suma: " + suma);

            double mitjana = CalculaMitjana(aleatoris);
            Console.WriteLine("Mitjana: " + Math.Round(mitjana, 2));

            Console.WriteLine("--- Exercici 6");
            int[] aleatoris = GeneraTaula(8, 2026);
            Console.WriteLine(ConverteixAText(aleatoris));

            int suma = SumaTaula(aleatoris);
            Console.WriteLine("Suma: " + suma);

            double mitjana = CalculaMitjana(aleatoris);
            Console.WriteLine("Mitjana: " + Math.Round(mitjana, 2));

            int posicioMinim = CalculaPosicioMinim(aleatoris);
            Console.WriteLine("El mínim és " + aleatoris[posicioMinim] + ", a la posició " + posicioMinim);

            Console.WriteLine("--- Exercici 7");
            Console.WriteLine(ConteEnRang(dorsals, 31, 1, 3));
            Console.WriteLine(ConteEnRang(dorsals, 12, 1, 3));
            Console.WriteLine(ConteEnRang(dorsals, 40, 4, 4));

            Console.WriteLine("--- Exercici 8");
            Console.WriteLine(BuscaPosicio(dorsals, 7));
            Console.WriteLine(BuscaPosicio(dorsals, 40));
            Console.WriteLine(BuscaPosicio(dorsals, 5));


            Console.WriteLine("--- Exercici 9");
            Console.WriteLine(Conte(dorsals, 31));
            Console.WriteLine(Conte(dorsals, 5));


            Console.WriteLine("--- Exercici 10");
            int[] capicua = { 3, 8, 1, 8, 3 };
            int[] capicuaParell = { 5, 2, 2, 5 };
            int[] noCapicua = { 3, 8, 1, 7, 3 };
            Console.WriteLine(EsCapicua(capicua));
            Console.WriteLine(EsCapicua(capicuaParell));
            Console.WriteLine(EsCapicua(noCapicua));

            Console.WriteLine("--- Exercici 11");
            static void Main()
            {
                int[] perCapgirar = { 1, 2, 3, 4, 5 };
                Capgira(perCapgirar);
                Console.WriteLine(ConverteixAText(perCapgirar));
            }

            Console.WriteLine("--- Exercici 12");
            static void Main()
            {
                int[] original = { 1, 2, 3, 4, 5 };
                int[] capgirada = CreaCapgirada(original);

                Console.WriteLine("Original: " + ConverteixAText(original));
                Console.WriteLine("Capgirada: " + ConverteixAText(capgirada));
            }

            Console.WriteLine("--- Exercici 13");
            {
                string[] guardies = { "ARNAU", "BERTA", "CARLES", "DUNA" };

                RodaUnaPosicio(guardies);
                RodaUnaPosicio(guardies);

                for (int i = 0; i < guardies.Length; i++)
                {
                    Console.Write(guardies[i] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("--- Exercici 14");
            int[] cares = ComptaCares(6000, 2026);

            for (int cara = 1; cara <= 6; cara++)
            {
                Console.WriteLine("Cara " + cara + ": " + cares[cara]);
            }

            Console.WriteLine("--- Exercici 15");

            Console.WriteLine("--- Exercici 16");

            Console.WriteLine("--- Exercici 17");





        }

        // EX 1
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

        // EX 2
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

            // EX 3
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

            // Ex 4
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

            // EX 5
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

            // EX 6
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

            // EX 7
            static bool ConteEnRang(int[] taula, int valor, int posicioInici, int posicioFinal)
            {
                for (int i = posicioInici; i <= posicioFinal; i++)
                {
                    if (taula[i] == valor)
                    {
                        return true;
                    }
                }

                return false;
            }

            // EX 8
            static bool ConteEnRang(int[] taula, int valor, int posicioInici, int posicioFinal)
            {
                for (int i = posicioInici; i <= posicioFinal; i++)
                {
                    if (taula[i] == valor)
                    {
                        return true;
                    }
                }

                return false;
            }

            static int BuscaPosicio(int[] taula, int valor)
            {
                if (taula.Length > 0 && ConteEnRang(taula, valor, 0, 0)) return 0;
                if (taula.Length > 1 && ConteEnRang(taula, valor, 1, 1)) return 1;
                if (taula.Length > 2 && ConteEnRang(taula, valor, 2, 2)) return 2;
                if (taula.Length > 3 && ConteEnRang(taula, valor, 3, 3)) return 3;
                if (taula.Length > 4 && ConteEnRang(taula, valor, 4, 4)) return 4;
                if (taula.Length > 5 && ConteEnRang(taula, valor, 5, 5)) return 5;

                return -1;
            }

            // EX 9
            static bool Conte(int[] taula, int valor)
            {
                int posicio = BuscaPosicio(taula, valor);
                bool trobat = (posicio != -1);

                return trobat;
            }

            // EX 10
            static bool EsCapicua(int[] taula)
            {
                int ultimIndex = taula.Length - 1;

                for (int i = 0; i < taula.Length / 2; i++)
                {
                    if (taula[i] != taula[ultimIndex - i])
                    {
                        return false;
                    }
                }

                return true;
            }

            // EX 11
            static void Capgira(int[] taula)
            {
                int temp;
                int ultimIndex = taula.Length - 1;

                for (int i = 0; i < taula.Length / 2; i++)
                {
                    temp = taula[i];
                    taula[i] = taula[ultimIndex - i];
                    taula[ultimIndex - i] = temp;
                }
            }
            static string ConverteixAText(int[] taula)
            {
                string text = "[";

                for (int i = 0; i < taula.Length; i++)
                {
                    text += taula[i];
                    if (i < taula.Length - 1)
                    {
                        text += ", ";
                    }
                }

                text += "]";
                return text;
            }
            // EX 12
            static int[] CreaCapgirada(int[] taula)
            {
                int[] novaTaula = new int[taula.Length];
                int ultimIndex = taula.Length - 1;

                for (int i = 0; i < taula.Length; i++)
                {
                    novaTaula[i] = taula[ultimIndex - i];
                }

                return novaTaula;
            }

            static string ConverteixAText(int[] taula)
            {
                string text = "[";

                for (int i = 0; i < taula.Length; i++)
                {
                    text += taula[i];
                    if (i < taula.Length - 1)
                    {
                        text += ", ";
                    }
                }

                text += "]";
                return text;
            }

            // EX 13
            static void RodaUnaPosicio(string[] noms)
            {
                if (noms.Length == 0)
                {
                    return;
                }

                string ultim = noms[noms.Length - 1];

                for (int i = noms.Length - 1; i > 0; i--)
                {
                    noms[i] = noms[i - 1];
                }

                noms[0] = ultim;
            }

            // EX 14
            static int[] ComptaCares(int tirades, int llavor)
            {
                Random rng = new Random(llavor);
                int[] comptadors = new int[7];

                for (int i = 0; i < tirades; i++)
                {
                    int cara = rng.Next(1, 7);
                    comptadors[cara]++;
                }

                return comptadors;
            }

            // EX 15
        }
    }
}
