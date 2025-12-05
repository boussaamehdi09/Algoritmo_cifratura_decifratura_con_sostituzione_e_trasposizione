
namespace cesare2
{
    internal class Program
    {
        static char[] cifratura(char[] alfabeto, char[] parola, int chiave)
        {

            for (int i = 0; i < parola.Length; i++)
            {
                int ld = 0;
                while (parola[i] != alfabeto[ld])
                {
                    ld++;

                }
                if (ld + chiave >= alfabeto.Length)
                {
                    int sM = chiave - (alfabeto.Length - ld);
                    parola[i] = alfabeto[sM];
                }
                parola[i] = alfabeto[ld + chiave];

            }
            return parola;
        }
        static char[] trasposizione(char[] parola, int chiave)
        {
            char[] vT = new char[parola.Length];
            int ld = 0;
            for (int i = 0; i < parola.Length; i++) 
            {
                if (i + chiave > parola.Length - 1) 
                {
                    ld=chiave-(parola.Length - i);
                    vT[ld] = parola[i];               
                }
                vT [i + chiave] = parola[i];
            }
            return vT;
        }
        static char[] decifratura(char[] alfabeto, char[] parola, int chiave)
        {
            int sM;
            for (int i = 0; i < parola.Length; i++)
            {
                int ld = 0;
                while (parola[i] != alfabeto[ld])
                {
                    ld++;
                }
                if (ld - chiave < 0)
                {
                    sM = alfabeto.Length + (ld - chiave);
                    parola[i] = alfabeto[sM];
                }
                parola[i] = alfabeto[ld - chiave];
            }
            return parola;
        }



        static void Main(string[] args)
        {
            char[] alfabeto = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
            int chiave;
            Console.WriteLine("insirisci la chiave di cittografia");
            chiave = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("-----------------------");
            string par;
            Console.WriteLine("insirisci una parola");
            par = Console.ReadLine();
            char[] pA = par.ToCharArray();
            char[] pS = cifratura(alfabeto, pA, chiave);
            Console.WriteLine("-----------------------");
            Console.WriteLine("la parole crittografata è");
            for (int i = 0; i < pS.Length; i++)
            {
                Console.Write(pS[i]);
                Console.WriteLine();
            }
            Console.WriteLine("-----------------------");
            char[] pT = trasposizione(pS, chiave);
            Console.Write("parola con trasposizione: ");
            for (int i = 0; i < pS.Length; i++)
            {
                Console.Write(pT[i]);
            }
            Console.WriteLine("-----------------------");
            char[] pSosI = decifratura(alfabeto, pA, chiave);
            Console.Write("parola con sostituzione decifrata: ");
            for (int i = 0; i < pS.Length; i++)
            {
                Console.Write(pSosI[i]);
            }
        }
    }
}