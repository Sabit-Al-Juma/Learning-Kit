using System;
public abstract class Machine
{
    public abstract void Electronics();

    public abstract void plumbers();
    public void stand()
    {
        Console.WriteLine("Machine is Standing");
    }
}
public class  Elec: Machine
{
    public override void Electronics()
    {
        Console.WriteLine("Washing Machine");
    }
    public override void plumbers()
    {
        Console.WriteLine("Plumbing System");
    }


}
class Program
{
    public static void Main(string[] args)
    {
        Machine a = new Elec();
        a.Electronics();
        a.plumbers();
        a.stand();
    }
}