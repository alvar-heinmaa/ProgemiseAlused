using System.Text;
using System.Text.RegularExpressions;

namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta otsitav sõna");
            Console.WriteLine("Kasuta formaati: s--a, " + "kus - tähhistab tundmatut tähte");

            string input = Console.ReadLine();
            //Wordfinder meetod on vaja välja kutsuda
            //kui meetodil on parameeter, siis see eeldab välja kutsumisel ka parameetrit
            //milleks antud juhul on input
            //liseaks sellel ootab ka sama andetüübina
            wordfinder(input);

        }
        //@"\b" – otsib täpselt sõna algusest.
        //choice.Replace("-", "\\w") – asendab puuduvaid tähti tähistavad kriipsud (-) mustriga \w (ükskõik milline täht või number).
        //RegexOptions.Compiled – muudab korduva otsimise kiiremaks.
        // RegexOptions.IgnoreCase – ei tee vahet suur- ja väiketähtedel.

        private static void wordfinder(string choice)
        {
            Regex regularExp = new Regex(@"\b" + choice.Replace("-", "\\w"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/lemmad.txt", Encoding.Default))
                {
                    int linenumber = 0;

                    while (sr.EndOfStream == false)
                    {
                        string line = sr.ReadLine();

                        if (line.Length == choice.Length)
                        {
                            MatchCollection matchCollection = regularExp.Matches(line);

                            if (matchCollection.Count > 0)
                            {
                                linenumber++;
                                Console.WriteLine(linenumber + " " + line);
                            }
                        }
                    }
                    sr.Close();
                }
                }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
