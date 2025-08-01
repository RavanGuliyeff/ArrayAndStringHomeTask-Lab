using System;
using System.Diagnostics.Metrics;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ints = { 1, 2, 3 };

            CustomResize(ref ints, 3, 5, 6, 7);

            for (int i = 0; i < ints.Length; i++)
            {
                Console.WriteLine(ints[i]);
            }

            string sentence = "EverytHing  i neeD,    is a CuP   of CoFFee";

            Console.WriteLine(FixSentence(sentence));

        }


        //1. CustomResize methodu yaradılır.

        public static void CustomResize(ref int[] arr, params int[] values)
        {
            int newLength = arr.Length + values.Length;

            int[] newArray = new int[newLength];

            for (int i = 0; i < arr.Length; i++)
            {
                newArray[i] = arr[i];
            }

            for (int i = 0; i < values.Length; i++)
            {
                newArray[arr.Length + i] = values[i];
            }

            arr = newArray;
        }

//        2. Istifadeci terefinden bir cumle daxil olunur cumleni duzgun formata getiren method yazin.Cumlenin ortalarinda yalniz bir boshluq olmalidir ve her soz boyuk herfle bashlamali diger herfleri kicik olmalidir.Yaddasha mumkun qeder qenaet etmeye clashin. Meselen:
//input: "        EverytHing  i neeD,    is a CuP   of       CoFFee    "
//output: "Everything I Need, Is A Cup Of Coffee"


        public static string FixSentence(string sentence)
        {
            string[] words = sentence.Split(' ');

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    sb.Append(Char.ToUpper(words[i][0]));

                    for (int j = 1; j < words[i].Length; j++)
                    {
                        sb.Append(Char.ToLower(words[i][j]));
                    }

                    sb.Append(' ');
                }
            }
            return sb.ToString(); //indiki vəziyyətdə problem yaratmır amma stringin sonundaki boşluğu silmək lazım gəlsə .TrimEnd() istifadə edilə bilər

        }
    }
}
