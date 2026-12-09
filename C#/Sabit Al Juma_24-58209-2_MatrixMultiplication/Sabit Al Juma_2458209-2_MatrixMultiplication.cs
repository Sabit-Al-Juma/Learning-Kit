class Sabit_AlJuma_24_58209_2_MatrixMultiplication
{
    static void Main(string[] args)
    {
        double[][] MatrixA = new double[1000][];
        double[][] MatrixB = new double[1000][];
        double[][] MatrixC = new double[1000][];

        Random D = new Random();

        for (int i = 0; i < 1000; i++)
        {
            for (int j = 0; j < 1000; j++)
            {
                MatrixA[i][j] = D.NextDouble();
                MatrixB[i][j] = D.NextDouble();
            }
        }
        for (int i = 0; i < 1000; i++)
        {
            for (int j = 0; j < 1000; i++)
            {
                double sum = 0;

                for (int k = 0; k < 1000; k++)
                {
                    sum += MatrixA[i][k] * MatrixB[j][k];
                }
                MatrixC[i][j] = sum;

            }
        }
        Console.WriteLine("As Assignment requirements , The result stored in MatrixC");
    }
}
