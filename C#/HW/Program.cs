using System;
using System.Reflection.Metadata.Ecma335;
class Program
{
    static int Func (int x) {
        int b = 200;
       int  m = 0;

        return m * x + b;
    }

    static void con(int y) {
        if (y > 100)
        {
            Console.WriteLine("Mark isnt into 100");
        }

        else if (y >= 90 && y == 100)
        {
            Console.WriteLine("A+");
        }
        else if (y >= 80 && y <= 89) {
            Console.WriteLine("B+");
        }
        else if(y >=70 && y <= 79)
        {
            Console.WriteLine("C+");
        }
        else if(y >=60 && y <= 69)
        {
            Console.WriteLine("B");
        }
        else
        {
            Console.WriteLine("Fail");
        }
    }

    static void Main(string[] args) {
        int fun = Func(80);
        
        Console.WriteLine("Straight Line: {0}",fun);
        con(101);
    }
}