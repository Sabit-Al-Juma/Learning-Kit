using System;

class Program
{
    static void Main(string[] args)
    {
        //int[][] JaggedArray = new int[4][];

        //JaggedArray[0] =new int [] { 1,2};
        //JaggedArray[1] =new int []  {3,4,5 };
        //JaggedArray[2] = new int[] { 6 };
        //JaggedArray[3] = new int[] { 7,8,9};

        int[][] JaggedArray = new int[4][]
        {
            new int[] {1,2,3},
            new int [] {2,3,4},
            new int [] {6},
            new int [] {7,8,9}
        };

        Console.WriteLine(JaggedArray[0][1]);
        Console.WriteLine(JaggedArray[3][2]);

        for(int i=0; i < JaggedArray.Length; i++)
        {
            for(int j = 0; j < JaggedArray[i].Length; j++)
            {
                Console.Write(JaggedArray[i][j]+" ");
            }
            Console.WriteLine();
        }
    }
}
