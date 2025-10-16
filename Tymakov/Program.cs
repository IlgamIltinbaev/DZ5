namespace Tymakov
{
    class Programm
    {
        static int CountOfVowelsAndConsonants(char[] Massive, out int count_consonants)
        {
            string Vowels = "aeiou";
            string Consonants = "qzwsxdcrfvtgbyhnjmklp";
            count_consonants = 0;
            int count_vomels = 0;
            foreach (char c in Massive)
            {
                if (Vowels.Contains(c))
                {
                    count_vomels++;
                }
                else if (Consonants.Contains(c))
                {
                    count_consonants++;
                }

            }
            return count_vomels;
        }
        static int[,] MultiplicationOfMassive2on2(int[,] first, int[,] second)
        {
            int[,] result = new int[2,2];
            for (int ry = 0; ry < 2; ry++)
            {
                for (int rx = 0; rx < 2; rx++)
                {
                    int num = 0;
                    int fx = 0;
                    int sy = 0;
                    do
                    {
                        num += first[fx,ry] * second[rx,sy];
                        fx++;
                        sy++;
                    }
                    while (fx < 2 & sy < 2);
                    result[rx, ry] = num;
                }
            }
            return result;
        }
        static void PrintMassive2on2(int[,] mas)
        {
            Console.WriteLine();
            for (int masy = 0; masy < 2; masy ++)
            {
                for (int masx = 0; masx < 2; masx++)
                {
                    Console.Write($"\t{mas[masx, masy]}");
                }
                Console.WriteLine("\n");
            }
        }
        static float[] MediumTempFromMassive(int[,] massive)
        {
            float[] result = new float[12];
            for (int i = 0; i < 12; i ++)
            {
                int sum = 0;
                for(int j = 0; j < 30; j++)
                {
                    sum += massive[i, j];
                }
                result[i] = sum / 30;
            }
            return result;
        }
        static int CountOfVowelsAndConsonantsToListT(List<char> Massive, out int count_consonants)
        {
            string Vowels = "aeiou";
            string Consonants = "qzwsxdcrfvtgbyhnjmklp";
            count_consonants = 0;
            int count_vomels = 0;
            foreach (char c in Massive)
            {
                if (Vowels.Contains(c))
                {
                    count_vomels++;
                }
                else if (Consonants.Contains(c))
                {
                    count_consonants++;
                }

            }
            return count_vomels;
        }
        static LinkedList<LinkedList<int>> MultiplicationOfLinkedList2on2(LinkedList<LinkedList<int>> first, LinkedList<LinkedList<int>> second)
        {   LinkedList<int>[] res_lines = new LinkedList<int>[2];
            for (int fy = 0; fy < 2; fy++)
            {
                LinkedList<int> res_line = new LinkedList<int>();
                for (int sx = 0; sx < 2; sx++)
                {
                    int fx = 0;
                    int sy = 0;
                    int num = 0;
                    do
                    {
                        num += first.ElementAt(fy).ElementAt(fx) * second.ElementAt(sy).ElementAt(sx);
                        fx++;
                        sy++;
                    }
                    while (fx < 2 & sy < 2);
                    res_line.AddLast(num);
                }
                res_lines[fy] = res_line;
            }
            LinkedList<LinkedList<int>> result = new LinkedList<LinkedList<int>>(res_lines);
            return result;
        }
        static void PrintLinkedList2on2(LinkedList<LinkedList<int>> mas)
        {
            Console.WriteLine();
            foreach (LinkedList<int> prim in mas)
            {
                foreach (int n in prim)
                {
                    Console.Write($"\t{n}");
                }
                Console.WriteLine("\n");
            }
        }
        static Dictionary<string,float> MediumTempFromDictionary(Dictionary<string, int[]> temps, string[] months)
        {
            Dictionary<string, float> result = new Dictionary<string, float>();
            int[] months_temps = new int[30];
            foreach (string n in months)
            {
                int count = 0;
                temps.TryGetValue(n, out months_temps);
                foreach(int num in months_temps)
                {
                    count += num;
                }
                result.Add(n,count/30);
            }
            return result;
        }

        static void Main(string[] args)
        {
            //Упражнение 6.1
            Console.WriteLine("\n\tУпражнение 6.1");
            char[] LettersFromTxt = File.ReadAllText(args[0]).ToLower().ToCharArray();
            int Count_Vowels = CountOfVowelsAndConsonants(LettersFromTxt, out int Count_Consonants);
            Console.WriteLine($"Кол-во гласных:{Count_Vowels}\n" +
                $"Кол-во согласных:{Count_Consonants}");
            
            //Упражнение 6.2
            Console.WriteLine("\n\tУпражнение 6.2");
            int[,] first_massive = new int[2, 2];
            int[,] second_massive = new int[2,2];
            Random ran_num = new Random();
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    first_massive[i, j] = ran_num.Next(1, 9);
                }
            }
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    second_massive[i, j] = ran_num.Next(1, 9);
                }
            }
            PrintMassive2on2(first_massive);
            PrintMassive2on2(second_massive);
            PrintMassive2on2(MultiplicationOfMassive2on2(first_massive, second_massive));
            
            //Упражнение 6.3
            Console.WriteLine("\n\tУпражнение 6.3");
            int[,] year_temps = new int[12, 30];
            Random ran_temp = new Random();
            for (int i = 0;i < 12; i++)
            {
                for(int j = 0;j < 30; j++)
                {
                    year_temps[i, j] = ran_temp.Next(-20,30);
                }
            }
            float[] sr_temp = MediumTempFromMassive(year_temps);
            Array.Sort(sr_temp);
            foreach (float n in sr_temp)
            {
                Console.Write($" {n} ");
            }

            //Домашнее задание 6.1
            Console.WriteLine("\n\n\tДомашнее задание 6.1");
            List<char> LettersFromTxtToListT = new List<char>();
            foreach (char n in File.ReadAllText(args[0]).ToLower())
            {
                LettersFromTxtToListT.Add(n);
            }
            Count_Vowels = CountOfVowelsAndConsonantsToListT(LettersFromTxtToListT, out Count_Consonants);
            Console.WriteLine($"Кол-во гласных:{Count_Vowels}\n" +
                $"Кол-во согласных:{Count_Consonants}");

            //Домашнее задание 6.2
            Console.WriteLine("\n\tДомашнее задание 6.2");
            LinkedList<int>[] lines = new LinkedList<int>[2];
            for (int j = 0; j < 2; j++)
            {
                int[] nums = new int[2];
                for (int i = 0; i < nums.Length; i++)
                {
                    nums[i] = ran_num.Next(1,9);
                }
                LinkedList<int> line = new LinkedList<int>(nums);
                lines[j] = line;
            }
            LinkedList<LinkedList<int>> first_linked_list = new LinkedList<LinkedList<int>>(lines);
            lines = new LinkedList<int>[2];
            for (int j = 0; j < 2; j++)
            {
                int[] nums = new int[2];
                for (int i = 0; i < nums.Length; i++)
                {
                    nums[i] = ran_num.Next(1, 9);
                }
                LinkedList<int> line = new LinkedList<int>(nums);
                lines[j] = line;
            }
            LinkedList<LinkedList<int>> second_linked_list = new LinkedList<LinkedList<int>>(lines);
            PrintLinkedList2on2(first_linked_list);
            PrintLinkedList2on2(second_linked_list);
            PrintLinkedList2on2(MultiplicationOfLinkedList2on2(first_linked_list, second_linked_list));

            //Домашнее задание 6.3
            Console.WriteLine("\n\tДомашнее задание 6.3");
            string[] months = 
                {"январь","февраль","март","апрель", 
                "май", "июнь", "июль", "август",
                "сентябрь", "октябрь", "ноябрь", "декабрь"};
            Dictionary<string, int[]> temps = new Dictionary<string, int[]>(){};
            for (int i = 0; i< 12; i++)
            {
                int[] temps_on_dict = new int[30];
                for (int j = 0; j < 30; j++)
                {
                    temps_on_dict[j] = ran_temp.Next(-20, 30);
                }
                temps.Add(months[i],temps_on_dict);
            }
            for(int n = 0; n < 12; n++)
            {
                MediumTempFromDictionary(temps, months).TryGetValue(months[n], out float temp);
                Console.WriteLine($"{months[n]} = {temp}"); ;
            }
        }
    }
}
