using System;
class Student
{
    public int id;
    public string Name;

    int[] arr=new int[5];

    public void CountStd()
    {
        Console.WriteLine("Enter Student Number: ");
        for(int i = 0; i < arr.Length; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
    }
    public void showInfo()
    {
        for(int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine("Student "+i+" : " + arr[i]);
        }
    }
}
class Program
{
    static void Main(string[] args) {

        Student s1 = new Student();
        s1.CountStd();
        s1.showInfo();
    }
}
