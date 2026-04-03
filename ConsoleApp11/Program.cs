using System;
using System.Collections.Generic;

class Wrapper<T>
{
    private readonly T _value;
    public const string TypeName = "Wrapper";

    public Wrapper(T value)
    {
        _value = value;
    }

    public T GetValueOrDefault(T defaultValue)
    {
        if (_value == null)
            return defaultValue;
        if (EqualityComparer<T>.Default.Equals(_value, default(T)))
            return defaultValue;
        return _value;
    }

    public override string ToString()
    {
        return $"{TypeName}: {(_value == null ? "null" : _value.ToString())}";
    }
}

class Entity
{
    public readonly Guid Id;

    public Entity()
    {
        Id = Guid.NewGuid();
    }

    public virtual string Description => $"Entity {Id}";
}

class NamedEntity : Entity
{
    public readonly string Name;

    public NamedEntity(string name)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Name cannot be null or empty");
        Name = name;
    }

    public override string Description
    {
        get
        {
            if (Name == null)
                return base.Description;
            return $"Named entity \"{Name}\" (Id: {Id})";
        }
    }
}

abstract class Shape
{
    public const double Pi = 3.1415926535;
    public readonly string Color;

    protected Shape(string color)
    {
        Color = color;
    }

    public abstract double GetArea();

    public static void PrintInfo<T>(T shape) where T : Shape
    {
        Console.WriteLine($"Color: {shape.Color}, Area: {shape.GetArea():F2}");
    }
}

class Circle : Shape
{
    public readonly double Radius;

    public Circle(string color, double radius) : base(color)
    {
        Radius = radius;
    }

    public override double GetArea() => Pi * Radius * Radius;
}

class Rectangle : Shape
{
    public readonly double Width;
    public readonly double Height;

    public Rectangle(string color, double width, double height) : base(color)
    {
        Width = width;
        Height = height;
    }

    public override double GetArea() => Width * Height;
}

class Employee
{
    public readonly string FullName;
    public readonly decimal BaseSalary;

    public Employee(string fullName, decimal baseSalary)
    {
        FullName = fullName;
        BaseSalary = baseSalary;
    }

    public virtual decimal CalculateSalary() => BaseSalary;
}

class Manager : Employee
{
    public readonly decimal Bonus;

    public Manager(string fullName, decimal baseSalary, decimal bonus) : base(fullName, baseSalary)
    {
        Bonus = bonus;
    }

    public override decimal CalculateSalary() => BaseSalary + Bonus;
}

class Intern : Employee
{
    public Manager? Mentor;

    public Intern(string fullName, decimal baseSalary, Manager? mentor = null) : base(fullName, baseSalary)
    {
        Mentor = mentor;
    }

    public override decimal CalculateSalary()
    {
        if (Mentor != null)
            return BaseSalary + 0.1m * Mentor.CalculateSalary();
        return BaseSalary;
    }
}

abstract class Message
{
    public const string DefaultAuthor = "System";
    public readonly string Text;

    protected Message(string text)
    {
        Text = text;
    }

    public abstract string GetFormattedText();
}

class EmailMessage : Message
{
    public readonly string Recipient;

    public EmailMessage(string text, string recipient) : base(text)
    {
        Recipient = recipient;
    }

    public override string GetFormattedText() => $"[Email to {Recipient}] {Text}";
}

class SmsMessage : Message
{
    public readonly string PhoneNumber;

    public SmsMessage(string text, string phoneNumber) : base(text)
    {
        PhoneNumber = phoneNumber;
    }

    public override string GetFormattedText() => $"[SMS to {PhoneNumber}] {Text}";
}

class MessageProcessor<T> where T : Message
{
    private readonly List<T> _messages = new List<T>();

    public void AddMessage(T message)
    {
        if (message == null)
            throw new ArgumentNullException(nameof(message));
        _messages.Add(message);
    }

    public void ProcessAll()
    {
        foreach (var msg in _messages)
        {
            string formatted = msg?.GetFormattedText() ?? "Null message";
            Console.WriteLine(formatted);
        }
    }
}

abstract class Vehicle
{
    public const int MinSpeed = 0;
    public readonly int MaxSpeed;

    protected Vehicle(int maxSpeed)
    {
        MaxSpeed = maxSpeed;
    }

    public abstract string GetInfo();
}

class Car : Vehicle
{
    public string FuelType;

    public Car(int maxSpeed, string fuelType) : base(maxSpeed)
    {
        FuelType = fuelType;
    }

    public override string GetInfo() => $"Car, max speed: {MaxSpeed}, fuel: {FuelType}";
}

class Bicycle : Vehicle
{
    public bool HasGears;

    public Bicycle(int maxSpeed, bool hasGears) : base(maxSpeed)
    {
        HasGears = hasGears;
    }

    public override string GetInfo() => $"Bicycle, max speed: {MaxSpeed}, gears: {(HasGears ? "yes" : "no")}";
}

static class VehicleHelper
{
    public static T GetFaster<T>(T a, T b) where T : Vehicle
    {
        if (a.MaxSpeed >= b.MaxSpeed)
            return a;
        return b;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задача 1: Wrapper ===");
        var intWrapper = new Wrapper<int?>(5);
        var nullIntWrapper = new Wrapper<int?>(null);
        var stringWrapper = new Wrapper<string>("Hello");
        var nullStringWrapper = new Wrapper<string>(null);

        Console.WriteLine(intWrapper);
        Console.WriteLine(nullIntWrapper);
        Console.WriteLine(stringWrapper);
        Console.WriteLine(nullStringWrapper);
        Console.WriteLine($"Default for null int: {nullIntWrapper.GetValueOrDefault(10)}");
        Console.WriteLine($"Default for null string: {nullStringWrapper.GetValueOrDefault("default")}");

        Console.WriteLine("\n=== Задача 2: NamedEntity ===");
        var namedEntity = new NamedEntity("Alice");
        Console.WriteLine(namedEntity.Description);

        Console.WriteLine("\n=== Задача 3: Shape ===");
        var circle = new Circle("Red", 5);
        var rectangle = new Rectangle("Blue", 4, 6);
        Shape.PrintInfo(circle);
        Shape.PrintInfo(rectangle);

        Console.WriteLine("\n=== Задача 4: Employees ===");
        var emp = new Employee("Иван Иванов", 3000);
        var mgr = new Manager("Антон Посадский", 5000, 2000);
        var intern = new Intern("Матвей Корешков", 1500, mgr);
        var internNoMentor = new Intern("Алексей Посадский", 1600);

        Employee[] employees = { emp, mgr, intern, internNoMentor };
        foreach (var e in employees)
        {
            Console.WriteLine($"{e.FullName}: {e.CalculateSalary()} rub");
        }

        Console.WriteLine("\n=== Задача 5: MessageProcessor ===");
        var emailProc = new MessageProcessor<EmailMessage>();
        var smsProc = new MessageProcessor<SmsMessage>();

        emailProc.AddMessage(new EmailMessage("Привет", "jake@gmail.com"));
        emailProc.AddMessage(new EmailMessage("Встреча в 4", "team@gmail.com"));
        smsProc.AddMessage(new SmsMessage("Ваш код 1234", "+79778641111"));

        Console.WriteLine("Email messages:");
        emailProc.ProcessAll();
        Console.WriteLine("SMS messages:");
        smsProc.ProcessAll();

        Console.WriteLine("\n=== Задача 6: VehicleHelper ===");
        Car car = new Car(200, "Petrol");
        Bicycle bike = new Bicycle(40, true);

        Vehicle faster = VehicleHelper.GetFaster<Vehicle>(car, bike);
        Console.WriteLine($"Более быстрый транспорт {faster.GetInfo()}");

        Car car2 = new Car(180, "Diesel");
        Car fasterCar = VehicleHelper.GetFaster<Car>(car, car2);
        Console.WriteLine($"Более быстрый автомобиль {fasterCar.GetInfo()}");
    }
}