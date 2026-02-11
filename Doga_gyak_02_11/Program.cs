namespace Doga_gyak_02_11
{
    internal class Program
    {
        static int Szamol(int a, char op, int b)
        
        {
            int ertek = 0;
            if (op == '+')
            {
                ertek = a + b;
            }
            else if (op == '-')
            {
                ertek = a - b;
            }
            else if (op == '/')
            {
                ertek = a / b;
            }
            else if (op == '*')
            {
                ertek = a * b;
            }
            else if (op == '%')
            {
                ertek = a % b;
            }
            return ertek;
        }

        static int OsszegRekurziv(List<int> eredmenyek)
        {
            return 1;
        }
        static void Main(string[] args)
        {
            List<int> eredmenyek = new List<int>();
            List<string> ertekek = new List<string>();
            bool talalhatoE = false;
            while (!talalhatoE)
            {
                Console.Write("Írja be a fájl nevét!: ");
                string fajlnev = Console.ReadLine();
                try
                {
                    StreamReader sr = new StreamReader(fajlnev);
                    int osszeadasSzam = 0;
                    int legnagyobbSzam = 0;
                    while (!sr.EndOfStream)
                    {
                        talalhatoE = true;
                        string[] sor = sr.ReadLine().Split();
                        int elsoSzam = Convert.ToInt32(sor[0]);
                        char operatorErtek = Convert.ToChar(sor[1]);
                        int masodikSzam = Convert.ToInt32(sor[2]);
                        if (operatorErtek == '+')
                        {
                            osszeadasSzam += 1;
                        }
                        if (elsoSzam > legnagyobbSzam)
                        {
                            legnagyobbSzam = elsoSzam;
                        }
                        if (masodikSzam > legnagyobbSzam)
                        {
                            legnagyobbSzam = masodikSzam;
                        }
                        ertekek.Add($"{sor[0]} {sor[1]} {sor[2]} = {Szamol(elsoSzam, operatorErtek, masodikSzam)}");
                        
                    }
                    Console.Write("Összeadások száma: ");
                    Console.WriteLine(osszeadasSzam);
                    Console.Write("Legnagyobb operandus: ");
                    Console.WriteLine(legnagyobbSzam);
                    sr.Close();
                    
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Nem található a fájlnév!");
                }
               
            }
            StreamWriter sw = new StreamWriter("eredmeny.txt");
            foreach (string sor in ertekek)
            {
                sw.WriteLine(sor);
            }
            sw.Close();
            

        }
    }
}
