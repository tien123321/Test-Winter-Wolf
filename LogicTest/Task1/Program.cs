namespace Task1
{
    class Program
    {
        public static string Solution(String S)
        {
            for(int i = 0; i < S.Length - 1; i++)
            {
                if (S[i] > S[i + 1])
                {
                    return S.Remove(i,1);
                }
            }
            return S.Remove(S.Length-1,1);
        }
        static void Main(String[] a)
        {
            String S1="acb";
            String S2="hot";
            String S3="codiliti";
            String S4="aaaa";

            Console.WriteLine("Tu sau xu li: "+ Solution(S1));
            Console.WriteLine("Tu sau xu li: "+ Solution(S2));
            Console.WriteLine("Tu sau xu li: "+ Solution(S3));
            Console.WriteLine("Tu sau xu li: "+ Solution(S4));
            Console.ReadKey();
        }
    }
}