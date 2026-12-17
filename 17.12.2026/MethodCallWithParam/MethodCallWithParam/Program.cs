namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //meil on vaja, et meetod intro kutsutakse välja
            //ja kuvab andemid name on Mari ja age 18
            Intro("Mari", 18);

            Program pro = new();
            //nüüd kutsume NameAge meetodi välja
            //kui kasutad andmetüüpi meetotit , siis tuleb class
            //uuesti välja ini´tsialiseerida
            pro.NameAge("AsD", 20);
            Console.WriteLine(pro.NameAge("Qwe", 23));

            //-------------------------
            //tuleb teha andmemeetod Adding, mille sees on kaks muutujat nimega
            //nr1 ja nr2
            Console.WriteLine("----------------------------");
            Console.WriteLine("Sisesta esimene number");
            int number1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta teine number");
            int number2 = int.Parse(Console.ReadLine());

            int sum = pro.adding(number1, number2);
            Console.WriteLine("Kahe numbri liitmisel said: " + sum);

        }

        //tuleb kirjutada meetod nimega intro, milles on parameetrid name ja age

        static void Intro(string name, int age)
        {
            Console.WriteLine($"Minu nimi on {name} ja vanus on {age}");
        }

        public string NameAge(string name, int age)
        {
            return $"Minu nimi on {name} ja vanus on {age}";
            //return $"Minu nimi on {name} ja vanus on {age}";
            //kui on tegemist andemeetodiga ja antud juhul on see string,
            //siis ei saa tagastada age, mis on nt andmetüüp
            //kui soovid age tagastada, siis meetod peab olema int
            //return age; <--- veateade
        }
        public int adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}
