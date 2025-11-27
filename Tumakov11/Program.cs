using Tumakov11.Classes;
using Tumakov11.Enumes;

namespace Tumakov11
{
    internal class Program
    {
        private static void PrintAccount(int number)
        {
            var account = BankFactory.GetAccount(number);
            Console.WriteLine(account != null ? account.ToString() : "Счет не найден");
        }

        private static void PrintBuilding(int number)
        {
            var building = Creator.GetBuilding(number);
            if (building == null)
            {
                Console.WriteLine("Дом не найден");
                return;
            }
            Console.WriteLine(building);
            Console.WriteLine($"Высота этажа: {building.FloorHeight()}");
            Console.WriteLine($"Квартир на подъезд: {building.ApartmentsPerEntrance()}");
            Console.WriteLine($"Квартир на этаж: {building.ApartmentsPerFloor()}");
        }

        private static void Main()
        {
            //Упр 11.1
            Console.WriteLine("Упражнение 11.1");
            var acc1 = BankFactory.CreateAccount(AccountType.Current, 5000);
            var acc2 = BankFactory.CreateAccount();
            var acc3 = BankFactory.CreateAccount(AccountType.Savings);
            BankFactory.GetAccount(acc1)?.Take(1200);
            BankFactory.GetAccount(acc1)?.Put(300);
            PrintAccount(acc1);
            PrintAccount(acc2);
            PrintAccount(acc3);
            Console.WriteLine($"Закрываем счет {acc2}: {BankFactory.CloseAccount(acc2)}");

            //Упр 11.2
            Console.WriteLine("\nУпражнение 11.2");
            var acc4 = BankFactory.CreateAccount(AccountType.Current, 2500);
            var acc5 = BankFactory.CreateAccount(AccountType.Savings, 1000);
            PrintAccount(acc4);
            PrintAccount(acc5);

            //ДЗ 11.1
            Console.WriteLine("\nДомашнее задание 11.1");
            var b1 = Creator.CreateBuild();
            var b2 = Creator.CreateBuild(50, 16, 4, 256);
            var b3 = Creator.CreateBuild(18, 9);
            PrintBuilding(b1);
            PrintBuilding(b2);
            PrintBuilding(b3);
            Console.WriteLine($"Удаляем дом {b2}: {Creator.Remove(b2)}");
            var remainingBuildings = new List<int> { b1, b3 };

            //ДЗ 11.2
            Console.WriteLine("\nДомашнее задание 11.2");
            Console.WriteLine("Оставшиеся здания:");
            foreach (var number in remainingBuildings)
            {
                PrintBuilding(number);
            }
        }
    }
}
