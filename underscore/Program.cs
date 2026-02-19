/*
 * Лабораторна робота №6
 * Тема: Наслідування та Поліморфізм
 * Виконав: студент групи КН-22 Цимбалюк Роман Тарасович
 *
 * Цей файл містить реалізацію всіх трьох завдань:
 * 1. Транспортні засоби (Vehicle)
 * 2. Геометричні фігури (Shape) - Індивідуальний варіант
 * 3. Артефакти (Artifacts) - Виправлення поліморфізму
 */
// Implementation of Vehicle hierarchy
using System;
using System.Collections.Generic;

namespace Lab6_Tsymbalyuk
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=================================");
                Console.WriteLine("Оберіть завдання для запуску:");
                Console.WriteLine("1 - Завдання 1 (Транспорт)");
                Console.WriteLine("2 - Завдання 2 (Фігури - Варіант 1)");
                Console.WriteLine("3 - Завдання 3 (Артефакти - Fix)");
                Console.WriteLine("0 - Вихід");
                Console.WriteLine("=================================");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Task1_Vehicles.Run();
                        break;
                    case "2":
                        Task2_Shapes.Run();
                        break;
                    case "3":
                        Task3_Artifacts.Run();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }
    }

    // =========================================================
    // ЗАВДАННЯ №1: ТРАНСПОРТНІ ЗАСОБИ
    // =========================================================
    /*
     * Опис: 
     * - Абстрактний клас Vehicle
     * - Інтерфейс IRefuelable
     * - Поліморфізм у методі Move()
     */
    // Variant 1: Geometric Shapes
    public static class Task1_Vehicles
    {
        // Інтерфейс
        public interface IRefuelable
        {
            void Refill();
        }

        // Базовий клас
        public abstract class Vehicle
        {
            public string Brand { get; set; }
            public int Speed { get; set; }

            public Vehicle(string brand, int speed)
            {
                Brand = brand;
                Speed = speed;
            }

            public abstract void Move();
        }

        // Автомобіль
        public class Car : Vehicle, IRefuelable
        {
            public Car(string brand, int speed) : base(brand, speed) { }

            public override void Move()
            {
                Console.WriteLine($"🚗 {Brand} їде по трасі зі швидкістю {Speed} км/год.");
            }

            public void Refill()
            {
                Console.WriteLine($"⛽ {Brand} заправляється бензином.");
            }
        }

        // Велосипед
        public class Bicycle : Vehicle
        {
            public Bicycle(string brand, int speed) : base(brand, speed) { }

            public override void Move()
            {
                Console.WriteLine($"🚲 {Brand} їде по велодоріжці зі швидкістю {Speed} км/год.");
            }
        }

        // Літак
        public class Airplane : Vehicle, IRefuelable
        {
            public Airplane(string brand, int speed) : base(brand, speed) { }

            public override void Move()
            {
                Console.WriteLine($"✈️ {Brand} летить у небі зі швидкістю {Speed} км/год.");
            }

            public void Refill()
            {
                Console.WriteLine($"⛽ {Brand} заправляється авіапаливом.");
            }
        }

        public static void Run()
        {
            Console.WriteLine("\n--- ЗАПУСК ЗАВДАННЯ 1 ---");
            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("Toyota", 120),
                new Bicycle("Giant", 25),
                new Airplane("Boeing 747", 900),
                new Car("Tesla", 150)
            };

            foreach (var v in vehicles)
            {
                v.Move();
                // Перевірка на реалізацію інтерфейсу
                if (v is IRefuelable refuelable)
                {
                    refuelable.Refill();
                }
                Console.WriteLine("-");
            }
        }
    }

    // =========================================================
    // ЗАВДАННЯ №2: ГЕОМЕТРИЧНІ ФІГУРИ (ВАРІАНТ 1)
    // =========================================================
    /*
     * Опис: 
     * - Абстрактний клас Shape
     * - Розрахунок площі та периметра для різних фігур
     */
    // Fixed polymorphism issue
    public static class Task2_Shapes
    {
        public abstract class Shape
        {
            public abstract double GetArea();
            public abstract double GetPerimeter();
        }

        public class Circle : Shape
        {
            public double Radius { get; set; }
            public Circle(double radius) => Radius = radius;

            public override double GetArea() => Math.PI * Math.Pow(Radius, 2);
            public override double GetPerimeter() => 2 * Math.PI * Radius;
        }

        public class Rectangle : Shape
        {
            public double Width { get; set; }
            public double Height { get; set; }
            public Rectangle(double w, double h) { Width = w; Height = h; }

            public override double GetArea() => Width * Height;
            public override double GetPerimeter() => 2 * (Width + Height);
        }

        public class Triangle : Shape
        {
            public double A { get; set; }
            public double B { get; set; }
            public double C { get; set; }

            public Triangle(double a, double b, double c) { A = a; B = b; C = c; }

            public override double GetPerimeter() => A + B + C;
            public override double GetArea()
            {
                double p = GetPerimeter() / 2;
                return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
            }
        }

        public static void Run()
        {
            Console.WriteLine("\n--- ЗАПУСК ЗАВДАННЯ 2 ---");
            List<Shape> shapes = new List<Shape>
            {
                new Circle(5),
                new Rectangle(4, 6),
                new Triangle(3, 4, 5)
            };

            foreach (var shape in shapes)
            {
                Console.WriteLine($"Фігура: {shape.GetType().Name}");
                Console.WriteLine($"Площа: {shape.GetArea():F2}");
                Console.WriteLine($"Периметр: {shape.GetPerimeter():F2}");
                Console.WriteLine("-");
            }
        }
    }

    // =========================================================
    // ЗАВДАННЯ №3: АРТЕФАКТИ (ВИПРАВЛЕННЯ)
    // =========================================================
    /*
     * Опис: 
     * - Виправлено проблему статичного зв'язування.
     * - Додано ключові слова 'virtual' та 'override'.
     */
    public static class Task3_Artifacts
    {
        public class Artifact
        {
            public string Name { get; set; }
            public Artifact(string name) => Name = name;

            // FIX: Додано virtual
            public virtual void Activate()
            {
                Console.WriteLine("Artifact activated. No special effect.");
            }
        }

        public class MagicWand : Artifact
        {
            public MagicWand(string name) : base(name) { }

            // FIX: Додано override
            public override void Activate()
            {
                Console.WriteLine($"{Name} casts a powerful spell! ✨");
            }
        }

        public class AncientShield : Artifact
        {
            public AncientShield(string name) : base(name) { }

            // FIX: Додано override
            public override void Activate()
            {
                Console.WriteLine($"{Name} creates a protective barrier! 🛡️");
            }
        }

        public class HealingPotion : Artifact
        {
            public HealingPotion(string name) : base(name) { }

            // FIX: Додано override
            public override void Activate()
            {
                Console.WriteLine($"{Name} heals wounds. ❤️");
            }
        }

        public static void Run()
        {
            Console.WriteLine("\n--- ЗАПУСК ЗАВДАННЯ 3 ---");
            List<Artifact> inventory = new List<Artifact>
            {
                new Artifact("Rusty Dagger"),
                new MagicWand("Elder Wand"),
                new AncientShield("Aegis"),
                new HealingPotion("Red Vial")
            };

            foreach (var item in inventory)
            {
                // Завдяки поліморфізму викликається правильний метод
                item.Activate();
            }
        }
    }
}