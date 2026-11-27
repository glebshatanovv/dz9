using System;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;

enum Color
{
    red,
    blue,
    green,
    yellow,
    purple,
    black
}

abstract class Figure
{
    protected Color color;
    protected bool visiable;

    public Figure(Color color, bool visiable = true)
    {
        this.color = color;
        this.visiable = visiable;
    }

    public abstract void MoveHorizontally(double dx);
    public abstract void MoveVertically(double dy);

    public virtual void ChangeColor(Color color) // virtual позоволяет дочерним классам переопределять метод
    {
        this.color = color;
    }

    public void SetVisiable(bool visiable)
    {
        this.visiable = visiable;
    }

    public bool CheckVisiable()
    {
        return this.visiable;
    }

    public virtual void Show()
    {
        Console.WriteLine("Цвет" + color);
        Console.WriteLine("Видиомсть" + (visiable ? "Видимая" : "Невидимая"));
    }

    public void Menu()
    {
        int choice;
        do
        {
            Console.WriteLine("\n===== МЕНЮ ФИГУРЫ =====");
            Console.WriteLine("1. Переместить по горизонтали");
            Console.WriteLine("2. Переместить по вертикали");
            Console.WriteLine("3. Изменить цвет");
            Console.WriteLine("4. Изменить видимость");
            Console.WriteLine("5. Проверить видимость");
            Console.WriteLine("6. Вывести информацию");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Введите смещение: ");
                    double dx = Convert.ToDouble(Console.ReadLine());
                    MoveHorizontally(dx);
                    break;

                case 2:
                    Console.Write("Введите смещение: ");
                    double dy = Convert.ToDouble(Console.ReadLine());
                    MoveVertically(dy);
                    break;

                case 3:
                    Console.WriteLine("Выберите цвет:");
                    Console.WriteLine("0 - Красный");
                    Console.WriteLine("1 - Зеленый");
                    Console.WriteLine("2 - Синий");
                    Console.WriteLine("3 - Желтый");
                    Console.WriteLine("4 - Черный");
                    Console.WriteLine("5 - Белый");

                    int c = Convert.ToInt32(Console.ReadLine());

                    if (Enum.IsDefined(typeof(Color), c))
                    {
                        ChangeColor((Color)c);
                    }
                    else
                    {
                        Console.WriteLine("Неверный цвет!");
                    }

                    break;

                case 4:
                    Console.Write("1 - Видимая, 0 - Невидимая: ");
                    int v = Convert.ToInt32(Console.ReadLine());

                    if (v == 0 || v == 1)
                        CheckVisiable();
                    else
                        Console.WriteLine("Неверное значение!");
                    break;

                case 5:
                    Console.WriteLine(CheckVisiable()
                        ? "Фигура видимая"
                        : "Фигура невидимая");
                    break;

                case 6:
                    Show();
                    break;

                case 0:
                    Console.WriteLine("Выход из меню.");
                    break;

                default:
                    Console.WriteLine("Неверный пункт меню!");
                    break;
            }
        } while (choice != 0);
    }
}

class Point : Figure
{
    protected double x;
    protected double y;

    public Point(double x = 0, double y = 0, Color color = Color.black, bool visiable = true) : base(color, visiable)
    {
        this.x = x;
        this.y = y;
    }

    public override void MoveHorizontally(double dx)
    {
        x += dx;
    }

    public override void MoveVertically(double dy)
    {
        y += dy;
    }

    public void Move(double dx, double dy)
    {
        x += dx;
        y += dy;
    }

    public override void Show()
    {
        Console.WriteLine("\n---ТОЧКА---");
        base.Show();
        Console.WriteLine("Координата х:" + x);
        Console.WriteLine("Координата y:" + y);
    }
}

class Circle : Point
{
    private double radius;

    public Circle(double x, double y, double radius, Color color = Color.black, bool visiable = true)
        : base(x, y, color, visiable)
    {
        this.radius = radius;
    }

    public double Area()
    {
        return Math.PI * radius * radius;
    }

    public override void Show()
    {
        Console.WriteLine("\n---ОКРУЖНОСТЬ---");
        base.Show();
        Console.WriteLine("Радиус:" + radius);
    }
}

class Rectangle : Point
    {
        private double width;
        private double height;

        public Rectangle(double x, double y, double width, double height, Color color = Color.black, bool visiable = true) : base(x, y, color, visiable)
        {
            this.width = width;
            this.height = height;
        }

        public double Area()
        {
            return width * height;
        }

        public override void Show()
        {
            Console.WriteLine("/n---ПРЯМОУГОЛЬНИК");
            base.Show();
            Console.WriteLine("Ширина:" + width);
            Console.WriteLine("Высота:" + height);
            Console.WriteLine("Площадь:" + Area);
        }
    }


class Program
{
    static void Main()
    {
        int choice;

        Console.WriteLine("Выберите фигуру:");
        Console.WriteLine("1. Точка");
        Console.WriteLine("2. Окружность");
        Console.WriteLine("3. Прямоугогльник");

        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Point p = new Point(1, 1, Color.black);
                p.Menu();
                break;
            case 2:
                Circle c = new Circle(1, 1, 1, Color.black);
                c.Menu();
                break;
            case 3:
                Rectangle r = new Rectangle(1, 1, 1, 1, Color.black, true);
                r.Menu();
                break;
        }
    }
}

            
