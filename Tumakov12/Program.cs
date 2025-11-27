using Tumakov12.Classes;
using Tumakov12.Enumes;

namespace Tumakov12
{
    internal class Program
    {
        private static void Main()
        {
            //Упр 12.1
            Console.WriteLine("Упражнение 12.1");
            var accA = new BankAccount(1, 1000, BankAccountType.Savings);
            var accB = new BankAccount(1, 1000, BankAccountType.Savings);
            var accC = new BankAccount(2, 500, BankAccountType.Current);
            Console.WriteLine($"{accA} == {accB} ? {accA == accB}");
            Console.WriteLine($"{accA} == {accC} ? {accA == accC}");

            //Упр 12.2
            Console.WriteLine("\nУпражнение 12.2");
            var r1 = new Rational(1, 3);
            var r2 = new Rational(2, 5);
            Console.WriteLine($"{r1} + {r2} = {r1 + r2}");
            Console.WriteLine($"{r1} - {r2} = {r1 - r2}");
            Console.WriteLine($"{r1} * {r2} = {r1 * r2}");
            Console.WriteLine($"{r1} / {r2} = {r1 / r2}");
            Console.WriteLine($"{r1} % {r2} = {r1 % r2}");
            Console.WriteLine($"{r1} > {r2} ? {r1 > r2}");
            Console.WriteLine($"++{r1} = {++r1}");
            Console.WriteLine($"--{r2} = {--r2}");
            Rational fromInt = 5;
            Rational fromFloat = 0.75f;
            Console.WriteLine($"Из int 5 => {fromInt}");
            Console.WriteLine($"Из float 0.75 => {fromFloat}");
            Console.WriteLine($"В float: {(float)fromFloat}, в int: {(int)fromFloat}");

            //ДЗ 12.1
            Console.WriteLine("\nДомашнее задание 12.1:");
            var c1 = new ComplexNumber(2, 3);
            var c2 = new ComplexNumber(1, -4);
            Console.WriteLine($"{c1} + {c2} = {c1 + c2}");
            Console.WriteLine($"{c1} - {c2} = {c1 - c2}");
            Console.WriteLine($"{c1} * {c2} = {c1 * c2}");
            Console.WriteLine($"{c1} == {c2}? {c1 == c2}");
            Console.WriteLine();

            //ДЗ 12.2
            Console.WriteLine("\nДомашнее задание 12.2");
            var shelf = new BookShelf(new[]
            {
                new Book("Сумерки", "Стефани Майер", "Аст"),
                new Book("Гарри Поттер", "Джоан Роулинг", "Росмэн"),
                new Book("Маленький принц", "Антуан де Сент-Экзюпери", "Эксмо"),
                new Book("Тюремный лекарь", "Линетт Нони", "Эксмо")
            });
            Console.WriteLine("По названию:");
            shelf.Sort(BookComparers.ByTitle);
            shelf.Print();
            Console.WriteLine("По автору:");
            shelf.Sort(BookComparers.ByAuthor);
            shelf.Print();
            Console.WriteLine("По издательству:");
            shelf.Sort(BookComparers.ByPublisher);
            shelf.Print();
        }
    }
}
