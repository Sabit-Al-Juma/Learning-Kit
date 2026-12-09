//using System;
//class Person
//{
//    public string Name;
//    private string Id;
//    private int Age;

//    //public Person(string Name,string Id,int Age)
//    //{
//    //    this.Name = Name;
//    //    this.Id = Id;
//    //    this.Age = Age;

//    //}
//    public void addName()
//    {
//        Name = "Sabit Al Juma";
//    }
//    public void SetId(string id)
//    {
//        Id = id;
//    }
//    public void SetAge(int age)
//    {
//        Age = age;
//    }
//    public string GetId()
//    {
//        return Id;
//    }
//    public int GetAge()
//    {
//        return Age;
//    }
//    public void Display()
//    {
//        Console.WriteLine("Your Name: " + Name + " Your Age: " + Age + " Your Id: " + Id);
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        Person p1 = new Person();
//       // p1.Name="Anisul";
//        p1.SetAge(33);
//        p1.SetId("24-58209-2");
//        p1.GetAge();
//        p1.GetId();
//        p1.Display();

//    }
//}

class Rect
{
    int _height;
    int _width;
    public int Height
    {
        set
        {
            if (value < 1) { this._height = 1; }
            else { this._height = value; }
        }
        get { return _height; }
    }
    public int Width
    {
        set
        {
            if (value < 1) { this._width = 1; }
            else { this._width = value; }
        }
        get { return _width; }
    }
}

class Program
{
    static void Main()
    {
        Rect rect = new Rect();
        rect.Height = 0;
        Console.WriteLine(rect.Height);
    }
}



