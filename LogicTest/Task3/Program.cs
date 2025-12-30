using System.Diagnostics.Metrics;

namespace Task3
{



    class Program
    {
            public static int ArrSolution(int [] A)
        {
            int []count=new int [A.Length+1];
            int MissNum=1;
            int move=0;
            foreach (int i in A)count[i]++;
                
            for(int i = 1; i <= A.Length; i++)
                {
                    while (count[i]>1)
                    {
                        while (count[MissNum]>0 && MissNum < A.Length)
                        {
                            MissNum++;
                        }
                        if(MissNum>A.Length) break;

                        count[i]--;
                        count[MissNum]++;
                        move+=Math.Abs(MissNum-i);
                    }
                }
                return (move>1000000000)?-1:move;
        }
        
        static void Main(string [] a)
        {
            int [] A=[1,2,1];
            int [] A1={2,1,4,4};
            int [] A2={6,2,3,5,6,3};
            Console.WriteLine(ArrSolution(A));
            Console.WriteLine(ArrSolution(A1));
            Console.WriteLine(ArrSolution(A2));
            Console.ReadKey();
        }
    }
}