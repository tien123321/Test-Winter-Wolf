

namespace Task2
{
    class Program
    {
        public static int MatrixSolution(int[][] arr)
        {
            //Khai báo biến dài rộng
            int m= arr.Length;
            int n= arr[0].Length;
            int kq=int.MinValue;
            for(int i1 = 0; i1 < m; i1++)
            {
                for(int j1 = 0; j1 < n; j1++)
                {
                    for( int i2 = 0; i2 < m; i2++)
                    {
                        for (int j2 = 0; j2 < n; j2++)
                        {
                            if (i1 != i2 && j1 != j2)
                            {
                                int Tong=arr[i1][j1]+arr[i2][j2];
                                kq=Math.Max(kq,Tong);
                            }
                        }
                    }
                }
            }
            return kq;
        }        
        static void Main(String[] a)
        {
            int [][] A =
            {
                new int[]{1,4},
                new int[]{2,3}
            };
              int [][] A1 =
            {
                new int[]{15,1,5},
                new int[]{16,3,8},
                new int[]{2,6,4}
            };
                int [][] A2 =
            {
                new int[]{12,12},
                new int[]{12,12},
                new int[]{0,7}
            };
                  int [][] A3 =
            {
                new int[]{1,2,14},
                new int[]{8,3,15}
            };
            Console.WriteLine("    :"+ MatrixSolution(A));
            Console.WriteLine("    :"+ MatrixSolution(A1));
            Console.WriteLine("    :"+ MatrixSolution(A2));
            Console.WriteLine("    :"+ MatrixSolution(A3));
            Console.ReadKey();
        }
        }
}