//using System;

//public abstract class Animal
//{
//    public string Name { get; set; }
//    protected Animal(string name)
//    {
//        Name = name;
//    }
//    public abstract string MakeSound();
//    public void sleep() => Console.WriteLine($"{Name} is sleeping");
//    public void Introduce() => Console.WriteLine($"I'm {Name}, i say {MakeSound()}");
//}

//public class Dog : Animal
//{
//    public Dog(string name) : base(name) { }
//    public override string MakeSound() => "Woof ";
//}
//public class Cat : Animal
//{
//    public Cat(string name) : base(name) { }
//    public override string MakeSound() => "Meow!";

//}

//class Program
//{
//    static void Main()
//    {
//        Animal animal1 = new Dog("buff");
//        animal1.Introduce();

//        Animal animal2 = new Cat("kitty");
//        animal2.Introduce();

//        Cat cat = new Cat("kittywfw");

//        Console.WriteLine(cat.MakeSound());



//    }
//}



