using System;
class Student
{
    public string ID;
    public string Name;
    public string Dept;
    public string Section;
    public double CGPA;

    public Student(
        string ID,
        string Name,
        string Dept,
        string Section,
        double CGPA)
    {
        this.ID = ID;
        this.Name = Name;
        this.Dept = Dept;
        this.Section = Section;
        this.CGPA = CGPA;
    }
  public void AboutMe()
    {
        Console.WriteLine("I am "
            + Name
            + " My id is "
            + ID
            + " my dept is "
            + Dept);
    }

    public void PanicBeforeExam()
    {
        Console.Write("I AM HAVING A HEART ATTACK!");
    }
}

class Program
{
    static void Main()
    {
        Student student1 = new Student(
            "13-25401-3",
            "Zishan Ahmed Onik",
            "CS3", "DEPT", 2.00);

        student1.AboutMe();
    }
}