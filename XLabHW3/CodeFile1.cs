#nullable disable

using System;

namespace XLabHW3
{
    public class Person
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int Damage { get; set; }

        public Person() // Конструктор по умолчанию
        {
            Name = "Incognito";
            Health = 100;
            Damage = 10;
        }

        public Person(string name, int health, int damage) // Конструктор с параметрами
        {
            Name = name;
            Health = health;
            Damage = damage;
        }

        public virtual void TakeDamage(int damage) //получаем урона
        {
            if (damage < 0) return;

            Health -= damage;
            Console.WriteLine($"{Name} take {damage} damage. Current Health: {Health}");

            if (Health <= 0)
            {
                Console.WriteLine($"{Name} is dead!");
            }
        }

        public virtual void Attack(Person target) // Наносим урон
        {
            if (target.Health <= 0)
            {
                Console.WriteLine($"{target.Name} is already dead!");
                return;
            }
            Console.WriteLine($"{Name} attacks {target.Name} and deal {Damage} damage!");
            target.TakeDamage(Damage);
        }

        public virtual void DisplayInfo() // Выводим информацию
        {
            string status = Health > 0 ? "Alive" : "Dead";
            Console.WriteLine($"=== {Name} ===");
            Console.WriteLine($"Health: {Health}");
            Console.WriteLine($"Damage: {Damage}");
            Console.WriteLine($"Status: {status}");
        }
    }

    public class CharacterMercenary : Person
    {
        public CharacterMercenary(string name) : base(name, 150, 15) { }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Class: Mersenary");
        }
    }

    public class BattleDrone : Person
    {
        public BattleDrone(string name) : base(name, 80, 20) { }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Class: Battle Drone");
        }
    }

    public class HardLuckGambler : Person
    {
        public HardLuckGambler(string name) : base(name, 100, 18) { }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Class: Hard Luck Gambler");
        }
    }

    public class Character : Person
    {
        public Character(string name) : base(name, 150, 25) { }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Class: Bounty Hunter");
        }
    }
}