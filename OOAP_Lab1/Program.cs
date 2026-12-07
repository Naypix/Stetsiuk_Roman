using System;
using System.Collections.Generic;
using System.Text;

namespace OOAP_Lab1
{
    public interface IVolumeService
    {
        double GetVolume(Figure figure);
    }

    public abstract class Figure
    {
        public string Name { get; }

        protected Figure(string name)
        {
            Name = name;
            Console.WriteLine("Об'єкт створено");
        }

        public void PrintInfo(IVolumeService service)
        {
            Console.WriteLine($"{Name}: {GetParameters()}; об'єм = {service.GetVolume(this):F2}");
        }

        protected static double CheckPositive(double value)
        {
            if (value <= 0)
                throw new ArgumentException("Розмір має бути додатним");
            return value;
        }

        public abstract string GetParameters();
    }

    public class Cube : Figure
    {
        private double side;

        public Cube(double side) : base("Куб")
        {
            Side = side;
        }

        public double Side
        {
            get => side;
            set => side = CheckPositive(value);
        }

        public override string GetParameters() => $"ребро = {Side}";
    }

    public class Parallelepiped : Figure
    {
        private double length, width, height;

        public Parallelepiped(double length, double width, double height) : base("Паралелепіпед")
        {
            Length = length;
            Width = width;
            Height = height;
        }

        public double Length { get => length; set => length = CheckPositive(value); }
        public double Width { get => width; set => width = CheckPositive(value); }
        public double Height { get => height; set => height = CheckPositive(value); }

        public override string GetParameters() =>
            $"довжина = {Length}, ширина = {Width}, висота = {Height}";
    }

    public class Pyramid : Figure
    {
        private double baseSide, height;

        public Pyramid(double baseSide, double height) : base("Піраміда")
        {
            BaseSide = baseSide;
            Height = height;
        }

        public double BaseSide { get => baseSide; set => baseSide = CheckPositive(value); }
        public double Height { get => height; set => height = CheckPositive(value); }

        public override string GetParameters() =>
            $"сторона основи = {BaseSide}, висота = {Height}";
    }

    public class VolumeService : IVolumeService
    {
        public double GetVolume(Figure figure)
        {
            switch (figure)
            {
                case Cube c:
                    return Math.Pow(c.Side, 3);
                case Parallelepiped p:
                    return p.Length * p.Width * p.Height;
                case Pyramid p:
                    return p.BaseSide * p.BaseSide * p.Height / 3;
                default:
                    throw new NotSupportedException("Невідома фігура");
            }
        }
    }

    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            IVolumeService service = new VolumeService();

            Console.WriteLine("=== Створення фігур ===");
            var cube = new Cube(3);
            var box = new Parallelepiped(4, 2.5, 6);
            var pyramid = new Pyramid(5, 9);
            var figures = new List<Figure> { cube, box, pyramid };

            Console.WriteLine("\n=== Початкові дані ===");
            foreach (var f in figures)
                f.PrintInfo(service);

            cube.Side = 4;
            box.Height = 10;
            pyramid.BaseSide = 6;
            pyramid.Height = 12;

            Console.WriteLine("\n=== Після зміни розмірів ===");
            foreach (var f in figures)
                f.PrintInfo(service);

            Console.WriteLine("\n=== Перевірка некоректного значення ===");
            try
            {
                cube.Side = -2;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}
