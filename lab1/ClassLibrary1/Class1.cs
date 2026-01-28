namespace ClassLibrary1
{
    public class C1
    {
        private const int PRIVATE_VARIABLE = 1;
        public const int PUBLIC_VARIABLE = 10;
        protected const int PROTECTED_VARIABLE = 20;

        private int private_field;
        public int public_field;
        protected int protected_field;

        private int Private_field
        {
            get => private_field;
            set => private_field = value;
        }
        public int Public_field
        {
            get => public_field;
            set => public_field = value;
        }
        protected int Protected_field
        {
            get => protected_field;
            set => protected_field = value;
        }

        public C1()
        {
            Private_field = 7;
            Public_field = 7;
            Protected_field = 7;
        }

        public C1(C1 c1_object)
        {
            Private_field = c1_object.private_field;
            Public_field = c1_object.public_field;
            Protected_field = c1_object.protected_field;
        }

        public C1(int custom_value)
        {
            Private_field = custom_value;
            Public_field = custom_value;
            Protected_field = custom_value;
        }

        private void Private_method()
        {
            Console.WriteLine("Вызван приватный метод класса С1");
        }
        public void Public_method()
        {
            Console.WriteLine("Вызван публичный метод класса С1");
        }
        protected void Protected_method()
        {
            Console.WriteLine("Вызван защищенный метод класса С1");
        }
    }


    public class C1_child : C1
    {
        public void SetProtectedField(int v)
        {
            Protected_field = v;
            Console.WriteLine($"Значение protected поля теперь: {Protected_field}");
        }
        public void CallProtectedMethod() => Protected_method();
    }

    public delegate bool MyEventHandler(string sender, string message);

    interface T1
    {
        string Property { get; set; }
        void Method();

        event MyEventHandler PropertyChanged;

        int this[int index] { get; set; }
    }



    public class C2 : T1
    {
        private const int PRIVATE_VARIABLE = 1;
        public const int PUBLIC_VARIABLE = 10;
        protected const int PROTECTED_VARIABLE = 20;

        private int private_field;
        public int public_field;
        protected int protected_field;

        private int Private_field
        {
            get => private_field;
            set => private_field = value;
        }
        public int Public_field
        {
            get => public_field;
            set => public_field = value;
        }
        protected int Protected_field
        {
            get => protected_field;
            set => protected_field = value;
        }

        public C2()
        {
            Private_field = 7;
            Public_field = 7;
            Protected_field = 7;
            Property = "Ничего";
        }

        public C2(C2 c2_object)
        {
            Private_field = c2_object.private_field;
            Public_field = c2_object.public_field;
            Protected_field = c2_object.protected_field;
            Property = c2_object.Property;
        }

        public C2(int custom_value)
        {
            Private_field = custom_value;
            Public_field = custom_value;
            Protected_field = custom_value;
            Property = $"{custom_value}";
        }

        private void Private_method()
        {
            Console.WriteLine("Вызван приватный метод класса С2");
        }
        public void Public_method()
        {
            Console.WriteLine("Вызван публичный метод класса С2");
        }
        protected void Protected_method()
        {
            Console.WriteLine("Вызван защищенный метод класса С2");
        }

        public string Property { get; set; }

        private int[] numbers = new int[5];
        public int this[int index]
        {
            get => numbers[index];
            set => numbers[index] = value;
        }

        public event MyEventHandler PropertyChanged;

        public void Method()
        {
            Console.WriteLine("Реализация метода интерфейса T1 в классе C2");
            PropertyChanged?.Invoke("C2 объект", "Свойство изменено");
        }

    }


    public abstract class Vehicle
    {
        private int id;
        protected string type;
        public string Name { get; set; }
        public virtual string Description { get; set; }

        protected Vehicle()
        {
            id = 0;
            Name = "Vehicle";
            type = "Base";
            Description = "Абстрактный Vehicle";
        }

        protected Vehicle(int id, string name)
        {
            this.id = id;
            Name = name;
            Description = "Vehicle с параметрами";
        }

        public abstract void Move();

        public static void ShowVehicleInfo()
        {
            Console.WriteLine("Static метод класса Vehicle: базовый транспорт без конкретного типа.");
        }

    }
    public static class MyStatic
    {
        public static void DisplayMessage()
        {
            Console.WriteLine("Static класс");
        }
    }
    public class Car : Vehicle, T1
    {
        private int wheels;

        public Car() : this(0, "Car", 4)
        {
            
        }

        public Car(int id, string name, int wheels) : base(id, name)
        {
            this.wheels = wheels;
            Description = $"Автомобиль с {wheels} колёсами";
        }

        public override string Description
        {
            get => base.Description;
            set => base.Description = value;
        }

        public string Property { get; set; }

        private int[] speeds = new int[30];
        public int this[int index]
        {
            get => speeds[index];
            set => speeds[index] = value;
        }


        public event MyEventHandler PropertyChanged;

        public void Method()
        {
            Console.WriteLine("Реализация метода интерфейса T1 в классе Car");
            PropertyChanged?.Invoke("Car объект", "Свойство изменено");
        }
        public override void Move()
        {
            Console.WriteLine($"[Car] {Name} движется на {wheels} колёсах.");
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Тип (protected из Vehicle): {type}; Имя: {Name}; Описание: {Description}");
        }
    }

    internal class InternalHelper
    {
        public static void DisplayMessage()
        {
            Console.WriteLine("Это внутренний класс InternalHelper, доступный только внутри сборки.");
        }
    }
}

