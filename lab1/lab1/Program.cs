using System;
using ClassLibrary1;
class Program
{
    static void Main()
    {

        Console.WriteLine($"Константа класса (public): {C1.PUBLIC_VARIABLE}");

        Console.WriteLine("Конструктор по умолчанию");
        var a = new C1();
        Console.WriteLine($"Public_field (a): {a.Public_field}");
        a.Public_field = 100;
        Console.WriteLine($"Public_field после set (a): {a.Public_field}");
        a.Public_method();

        Console.WriteLine("\nКопирующий конструктор");
        var b = new C1(a);
        Console.WriteLine($"Public_field (b, копия a): {b.Public_field}");
        b.Public_method();

        Console.WriteLine("\nКонструктор с параметром");
        var c = new C1(42);
        Console.WriteLine($"Public_field (c): {c.Public_field}");
        c.Public_method();

        Console.WriteLine("\nДемонстрация protected через наследника");
        var child = new C1_child();
        child.SetProtectedField(555);
        child.CallProtectedMethod();


        Console.WriteLine("\n=== Демонстрация класса C2 ===\n");

        C2 obj1 = new C2();
        Console.WriteLine($"Конструктор по умолчанию:");
        Console.WriteLine($"Public_field = {obj1.Public_field}");
        Console.WriteLine($"Property = {obj1.Property}\n");

        C2 obj2 = new C2(42);
        Console.WriteLine($"Конструктор с параметром:");
        Console.WriteLine($"Public_field = {obj2.Public_field}");
        Console.WriteLine($"Property = {obj2.Property}\n");

        C2 obj3 = new C2(obj2);
        Console.WriteLine($"Копирующий конструктор:");
        Console.WriteLine($"Public_field = {obj3.Public_field}");
        Console.WriteLine($"Property = {obj3.Property}\n");

        obj1.Public_method();

        obj2.PropertyChanged += (sender, message) =>
        {
            Console.WriteLine($"СОБЫТИЕ ПОЛУЧЕНО! Sender: {sender}, Message: {message}");
            return true;
        };

        obj2.Method();


        obj1[0] = 10;
        obj1[1] = 20;

        Console.WriteLine($"{obj1[0]}, {obj1[1]}\n");

        obj1.Property = "Новое значение";
        Console.WriteLine($"obj1.Property = {obj1.Property}\n");


        Console.WriteLine("\n=== Демонстрация работы класса Car ===\n");

        Car car1 = new Car();
        Console.WriteLine("Создан car1 (конструктор без параметров):");
        Console.WriteLine($"Name = {car1.Name}");
        Console.WriteLine($"Description = {car1.Description}\n");

        Car car2 = new Car(1, "BMW", 4);
        Console.WriteLine("Создан car2 (конструктор с параметрами):");
        Console.WriteLine($"Name = {car2.Name}");
        Console.WriteLine($"Description = {car2.Description}\n");

        Console.WriteLine("== Метод Move() ==");
        car1.Move();
        car2.Move();
        Console.WriteLine();

        car1.Method();
        Console.WriteLine();

        car1.Property = "Установка свойства в car";
        Console.WriteLine($"Property = {car1.Property}\n");

        car1[0] = 100;
        car1[1] = 120;
        Console.WriteLine($"car1[0] = {car1[0]}, car1[1] = {car1[1]}\n");

        Console.WriteLine("Унаследованные поля и свойства");
        Console.WriteLine($"car2.Name = {car2.Name}");
        Console.WriteLine($"car2.Description = {car2.Description}\n");

        car2.ShowInfo();

        Console.WriteLine("\n=== Конец демонстрации ===");

        MyStatic.DisplayMessage();
    }
}
