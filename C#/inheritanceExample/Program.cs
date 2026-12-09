using System;
class Gari
{
    public string Type;
    public string Color;
    public int NumOfSeats;
    public int numOfWheels;

    public Gari(string Type,string Color,int NumOfSeats,int numOfWheels)
    {
        this.Type = Type;
        this.Color = Color;
        this.NumOfSeats = NumOfSeats;
        this.numOfWheels = numOfWheels;
    }
    public void IDrive()
    {
        Console.WriteLine("Car Type: "+Type+" Car Color: "+Color+" Car Seats: "+NumOfSeats+" Total Wheels: "+numOfWheels);
    }
}
class DriverInfo : Gari
{
    public string driverName;
    public int driverID;

    public DriverInfo(string Type, string Color, int NumOfSeats, int numOfWheels,string driverName,int driverID)
        : base(Type, Color, NumOfSeats, numOfWheels)
    {
        this.driverName = driverName;
        this.driverID = driverID;
    }

    public void ShowInfo()
    {
        IDrive();
        Console.WriteLine("DriverName: " + driverName + "driver ID: " + driverID);
    }
}

class Program
{
    static void Main(string[] args)
    {
        
        Console.Write("Enter Car Type: ");
        string type = Console.ReadLine();

        Console.Write("Enter Car Color: ");
        string color = Console.ReadLine();

        Console.Write("Enter Num OF Seats: ");
        int Seats = int.Parse(Console.ReadLine());

        Console.Write("Enter Num Of Wheels: ");
        int Wheels = int.Parse(Console.ReadLine());

        Console.Write("Enter Driver Name: ");
        string DName = Console.ReadLine();

        Console.Write("Enter Driver Id: ");
        int ID = int.Parse(Console.ReadLine());

        Gari s1 = new Gari(type,color,Seats,Wheels);
        s1.IDrive();

        DriverInfo s2 = new DriverInfo(type, color, Seats, Wheels, DName, ID);
        s2.ShowInfo();
        
    }
}
