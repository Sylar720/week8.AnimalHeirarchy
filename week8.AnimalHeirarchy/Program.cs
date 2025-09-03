using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week8.AnimalHeirarchy
{
    internal class Program
    {
        public class Animal
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public Animal(string name, int age) 
            { 
                Name = name;
                Age = age;
            }
            public virtual void Speak()
            {
                Console.WriteLine("The animal makes a sound.");
            }
        }
        public class Dog : Animal
        { 
            public Dog(string name, int age) : base(name, age) { }
            public override void Speak()
            {
                Console.WriteLine($"{Name} said: Woof! Woof! It is {Age} years old.");
            }
        }
        public class Cat : Animal
        {
            public Cat(string name, int age) : base(name, age) { }
            public override void Speak()
            {
                Console.WriteLine($"{Name} said: Meow! Meow! It is {Age} years old.");
            }
        }
        public class Bird : Animal
        {
            public Bird(string name, int age) : base(name, age) { }
            public override void Speak()
            {
                Console.WriteLine($"{Name} said: Chirp! Chirp! It is {Age} years old.");
            }
        }
        static void Main(string[] args)
        {
            Animal myDog = new Dog("Buddy", 3);
            Animal myCat = new Cat("Updawg", 5);
            Animal myBird = new Bird("Tweeter", 98172);
            myDog.Speak(); // Output: Woof! Woof!
            myCat.Speak(); // Output: Meow! Meow!
            myBird.Speak(); // Output: Chirp! Chirp!
            Console.ReadLine();
        }
    }
}
