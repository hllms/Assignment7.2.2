namespace Assignment7._2._2
{
    internal class Program
    {
        static void ReverseOrder(string word)
        {
            string vowels = "aeiouAEIOU";
            char[] charArray = word.ToCharArray();

            Console.WriteLine($"Your original string is {word}");
            for (int i = 0; i < charArray.Length / 2; i++) 
            {
                if (vowels.Contains(charArray[i]))
                {
                    for (int j = charArray.Length -1; j > i; j--)
                    {
                        if (vowels.Contains(charArray[j]))
                        {
                            char temp = charArray[i];
                            charArray[i] = charArray[j];
                            charArray[j] = temp;
                            break;
                        }
                    }
                }
            }
            string result = new string(charArray);
            Console.WriteLine($"Vowels reversed: {result}");
        }
        static void Main(string[] args)
        {
            ReverseOrder("Hello");
        }
    }
}
