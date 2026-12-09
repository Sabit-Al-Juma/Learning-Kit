class Car  //superclass
{
    public string Type;
    public string Color;
    public int numOfWheels;
    public int numOfSeats;

    
    public Car(string Type,string Color,int numOfWheels,int numOfSeats)
    {
        this.Type = Type;
        this.Color = Color;
        this.numOfWheels = numOfWheels; ;
        this.numOfSeats = numOfSeats;
    }
    

    public void Drive()
    {
        Console.WriteLine("Im Driving");
    }

}

    class Bus: Car //baseClass or subclass of Car
{
    public int Vara;
    public Bus(string Type, string Color, int numOfWheels, int numOfSeats, int Vara)
        : base(Type, Color, numOfWheels, numOfSeats)
    {
        this.Vara = Vara;
    }
}

class Rickshaw : Car //baseClass or subclass of Car
{
    public Rickshaw(string Type, string Color, int numOfWheels, int numOfSeats)
        :base(Type, Color, numOfWheels, numOfSeats)
    {

    }
    public double weightCapacity;
}

class Program
{
    static void BusChalao(Bus myBus)
    {
        myBus.Drive();
    }


    static void Main(string[] args)
    {
        Bus LocalBus = new Bus("VictorClassic","Yellow",20,10,5);
        LocalBus.Type = "Bus";
        BusChalao(LocalBus);
        //LocalBus.Drive();

        //Track MonstarTrack = new Track();
        //MonstarTrack.weightCapacity = 100.23;
        //MonstarTrack.Drive();

        Rickshaw Motorola = new Rickshaw("Tesla", "Silver", 3, 2);
        Motorola.Type = "Rickshaw";


    }
}