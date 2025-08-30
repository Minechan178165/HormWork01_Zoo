using System;
using System.Collections.Generic;

namespace HormWork01_Zoo
{
    class Program
    {
        static void Main(string[] args)
        {
            RunZoo();
        }

        static void RunZoo()
        {
            List<Animal> zooName = new List<Animal>
            {
                new Dog("ポチ"),
                new Cat("タマ"),
                new Bird("Tweety")
            };


            foreach (var animal in zooName)
            {
                Console.WriteLine($"Animal: {animal.GetType().Name}," +
                    $" Name: {animal.GetName()}," +
                    $" Sound: {animal.MakeSound()}");
            }



        }
    }

    class Animal
    {
        //　名前プロパティ
        protected string? Name { get; set; }

        //protected Animal() { }

        //　鳴き声メソッド　仮想メソッド
        public virtual string MakeSound()
        {
            return "Some generic animal sound";
        }

        public string GetName()
        {
            return Name ?? "Unknown";
        }
    }

    class Dog : Animal
    {
        public Dog(string name)
        {
            Name = name;
        }

        public override string MakeSound()
        {
            return "Woof!";
        }
    }

    class Cat : Animal
    {
        public Cat(string name)
        {
            Name = name;
        }

        public override string MakeSound()
        {
            return "Meow!";
        }
    }

    class Bird : Animal
    {
        public Bird(string name)
        {
            Name = name;
        }

        public override string MakeSound()
        {
            return "Chirp!";
        }
    }
}