namespace Assignment_5._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = "fly me to the moon";
            //int spaceIndex = input.LastIndexOf(" ");
            //string lastWord = input.Substring(spaceIndex + 1);
            int length = LengthofLastWord(input);
            Console.WriteLine($"The last word is \"{input}\" with length {length}");
        }


        static int LengthofLastWord(string input)
        {
            //int count = 0;
            //for (int i = 0; i < s.Length; i++)
            //{
            //    count++;
            //}
            //return count;

            // 2nd attempt to improve time. 

            int length = 0;
            int i = input.Length - 1;

            while (i >= 0 && input[i] != ' ')
            {
                i--;
                length++;
            }
            return length;
        }


    }
}
