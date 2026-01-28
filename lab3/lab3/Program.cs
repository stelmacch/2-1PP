using Lec03LibN;
using PP03;
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа # 3");

            IFactory l1 = Lec03BLib.getL1();
            float hours = 4.0f;
            Employee employee1 = new Employee(l1.getA(25));
            Console.WriteLine(string.Format("Bonus-L1-A = {0}", employee1.calcBonus(hours)));
            Employee employee2 = new Employee(l1.getB(25, 1.1f));
            Console.WriteLine(string.Format("Bonus-L1-B = {0}", employee2.calcBonus(hours)));            
            Employee employee3 = new Employee(l1.getC(25, 1.1f, 5.0f));
            Console.WriteLine(string.Format("Bonus-L1-C = {0}", employee3.calcBonus(hours)));

            IFactory l2 = Lec03BLib.getL2(1.0f);
            Employee employee4 = new Employee(l2.getA(25));
            Console.WriteLine(string.Format("Bonus-L2-A = {0}", employee4.calcBonus(hours)));
            Employee employee5 = new Employee(l2.getB(25, 1.1f));
            Console.WriteLine(string.Format("Bonus-L2-B = {0}", employee5.calcBonus(hours)));
            Employee employee6 = new Employee(l2.getC(25, 1.1f, 5.0f));
            Console.WriteLine(string.Format("Bonus-L2-C = {0}", employee6.calcBonus(hours)));

            IFactory l3 = Lec03BLib.getL3(1.0f, 0.5f);
            Employee employee7 = new Employee(l3.getA(25));
            Console.WriteLine(string.Format("Bonus-L3-A = {0}", employee7.calcBonus(hours)));
            Employee employee8 = new Employee(l3.getB(25, 1.1f));
            Console.WriteLine(string.Format("Bonus-L3-B = {0}", employee8.calcBonus(hours)));
            Employee employee9 = new Employee(l3.getC(25, 1.1f, 0.5f));
            Console.WriteLine(string.Format("Bonus-L3-C = {0}", employee9.calcBonus(hours)));
        }
    }