using System;
class Animal
{
    public virtual void AnimalType()
    {
        Console.WriteLine("Cow");
    }
}
class Dog: Animal
{
    public override void AnimalType()
    {
        Console.WriteLine("Doggy");
    }

}
class Cat: Animal
{
    public override void AnimalType()
    {
        Console.WriteLine("Cattoo");
    }
}


class program
{
    static void main(string[] args)
    {
        Animal animal = new Animal();
        Dog dog = new Dog();
        Cat catt = new Cat();

        animal.AnimalType();
        dog.AnimalType();
        catt.AnimalType();
    }
}