#nullable disable

using System;
using System.Collections.Generic;

namespace XLabHW3
{
    class Program
    {
        private static List<Person> enemies = new List<Person>();
        private static Random random = new Random();
        private static Character player;

        private static string[] mercenaryNames = { "Bron", "Ivan", "Stanly", "Giga", "Shaggy" }; // Возможные имена для наемников
        private static string[] droneNames = { "XT-500", "ZK-7", "Omega-X", "Terminus", "Cyclon" }; // Возможные названия дронов
        private static string[] gamblerNames = { "Mr.Seven", "Azarto", "Joker", "Chance", "Sun of Fortune" }; // Возможные названия гемблеров

        static void Main(string[] args)
        {
            Console.WriteLine("=== Bounty Rush ===");

            Console.Write("Tell us what's your name: "); // Создаем и ввод игрока
            string playerName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(playerName))
                playerName = "Bebop";

            player = new Character(playerName);

            Console.WriteLine($"\n Nice to meet you, {player.Name}!");
            Console.WriteLine($"Your stats: Health: {player.Health}, Damage: {player.Damage}");
            Console.WriteLine("\nPress any button to start new contract...");
            Console.ReadKey();
            Console.Clear();

            while (true)
            {
                DisplayMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddEnemyMercenary(); break;
                    case "2": AddEnemyDrone(); break;
                    case "3": AddEnemyGambler(); break;
                    case "4": DamageRandomEnemy(); break;
                    case "5": DamageSpecificEnemy(); break;
                    case "6": DisplayAllEnemies(); break;
                    case "7": DisplayPlayerInfo(); break;
                    case "q": return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }

                if (player.Health <= 0) // Проверяем, жив ли игрок
                {
                    Console.WriteLine("\n You are a dead man now...");
                    return;
                }

                Console.WriteLine("\nPress any button...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine($"=== Journal ===");
            Console.WriteLine($"Player: {player.Name} (HP: {player.Health})");
            Console.WriteLine($"Hostiles: {enemies.Count}");
            Console.WriteLine("1) Add Mersenary");
            Console.WriteLine("2) Add Battle Dron");
            Console.WriteLine("3) Add Hard Luck Gambler");
            Console.WriteLine("4) Make a shot to a random target (+25% damage)");
            Console.WriteLine("5) Make a worthy shot");
            Console.WriteLine("6) All Hostiles Info");
            Console.WriteLine("7) Your Status");
            Console.WriteLine("q) Leave this place");
            Console.Write("Make your choose: ");
        }

        static void AddEnemyMercenary() // Добавляем нового Наемника
        {
            string randomName = mercenaryNames[random.Next(mercenaryNames.Length)];
            var mercenary = new CharacterMercenary(randomName);
            enemies.Add(mercenary);
            Console.WriteLine($" New enemy ahead: Mersenary: {randomName}");
        }

        static void AddEnemyDrone() // Добавляем нового Боевого Вертолета
        {
            string randomName = droneNames[random.Next(droneNames.Length)];
            var drone = new BattleDrone(randomName);
            enemies.Add(drone);
            Console.WriteLine($"New enemy ahead: Battle Dron: {randomName}");
        }

        static void AddEnemyGambler() // Добавляем нового Неудачника
        {
            string randomName = gamblerNames[random.Next(gamblerNames.Length)];
            var gambler = new HardLuckGambler(randomName);
            enemies.Add(gambler);
            Console.WriteLine($"New enemy ahead: Hard Luck Gambler: {randomName}");
        }

        static void DamageRandomEnemy() // Случайный выстрел (+25% урона)
        {
            if (enemies.Count == 0)
            {
                Console.WriteLine("There are no enemies! That are you gonna shot at?");
                return;
            }

            int randomIndex = random.Next(enemies.Count);
            Person randomEnemy = enemies[randomIndex];
            int damage = (int)(player.Damage * 1.25); // Урон игрока +25%

            Console.WriteLine($"Shot to a random enemy: {randomEnemy.Name}");
            Console.WriteLine($"Take damage: {damage} (Damage {player.Damage} +25%)");

            randomEnemy.TakeDamage(damage);

            if (randomEnemy.Health > 0) // Ответный урон при атаке игрока
            {
                Console.WriteLine($"\n {randomEnemy.Name} is counterattacing!");
                player.TakeDamage(randomEnemy.Damage);
            }

            if (randomEnemy.Health <= 0)
            {
                enemies.RemoveAt(randomIndex);
                Console.WriteLine($" {randomEnemy.Name} is dead!");
            }
        }

        static void DamageSpecificEnemy()
        {
            if (enemies.Count == 0)
            {
                Console.WriteLine("There are no enemies! That are you gonna shot at?");
                return;
            }

            DisplayAllEnemies();

            Console.Write($"Choose enemy to attack (0-{enemies.Count - 1}): ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 0 && index < enemies.Count)
            {
                Person enemy = enemies[index];
                int damage = player.Damage;                 // Базовый урон игрока

                Console.WriteLine($"Targeting: {enemy.Name}");
                Console.WriteLine($"Damage dealt: {damage}");

                enemy.TakeDamage(damage);

                if (enemy.Health > 0)                 // Ответный урон
                {
                    Console.WriteLine($"\n{enemy.Name} is counterattacing!");
                    player.TakeDamage(enemy.Damage);
                }

                if (enemy.Health <= 0)
                {
                    enemies.RemoveAt(index);
                    Console.WriteLine($" {enemy.Name} is dead!");
                }
            }
            else
            {
                Console.WriteLine($"Try to choose a different enemy [Invalid Index] {enemies.Count - 1}");
            }
        }

        static void DisplayAllEnemies()
        {
            if (enemies.Count == 0)
            {
                Console.WriteLine("There is no one...just you");
                return;
            }

            Console.WriteLine($"\n=== Hostiles Info: ({enemies.Count}) ===");
            for (int i = 0; i < enemies.Count; i++)
            {
                Console.Write($"[{i}] ");
                enemies[i].DisplayInfo();
                Console.WriteLine("---");
            }
        }

        static void DisplayPlayerInfo()
        {
            Console.WriteLine($"\n=== Character's Status ===");
            player.DisplayInfo();
        }
    }
}
