using System;

class Program
{
    static string[] dishes = { "Кофе", "Чай", "Круассан", "Сэндвич", "Салат", "Торт" };
    static int[] prices = { 150, 100, 200, 300, 250, 180 };

    static int[] stock = { 10, 10, 5, 5, 7, 4 };

    static int[] order = new int[10];
    static int orderCount = 0;

    static void Main()
    {
        Console.WriteLine("Добро пожаловать в Цифровое Кафе!\n");

        while (true)
        {
            ShowMenu();

            int choice = GetUserInput();

            if (choice == -1)
                break;

            AddToOrder(choice);

            Console.WriteLine("Желаете что-то еще? (y/n)");
            string answer = Console.ReadLine().ToLower();

            if (answer != "y")
                break;
        }

        PrintReceipt();
    }

    static void ShowMenu()
    {
        Console.WriteLine("МЕНЮ");

        for (int i = 0; i < dishes.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {dishes[i]} - {prices[i]} руб. (осталось: {stock[i]})");
        }

        Console.WriteLine("0. Завершить заказ");
    }

    static int GetUserInput()
    {
        while (true)
        {
            Console.Write("Ваш выбор: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                if (number == 0)
                    return -1;

                if (number >= 1 && number <= dishes.Length)
                    return number - 1;
            }

            Console.WriteLine("Некорректный ввод. Попробуйте снова.");
        }
    }

    static void AddToOrder(int index)
    {
        if (stock[index] <= 0)
        {
            Console.WriteLine("Извините, это блюдо закончилось.");
            return;
        }

        if (orderCount >= order.Length)
        {
            Console.WriteLine("Корзина заполнена!");
            return;
        }

        order[orderCount++] = index;
        stock[index]--;

        Console.WriteLine($"{dishes[index]} добавлен в заказ.");
    }

    static int CalculateTotal()
    {
        int total = 0;

        for (int i = 0; i < orderCount; i++)
        {
            total += prices[order[i]];
        }

        return total;
    }

    static void PrintReceipt()
    {
        Console.WriteLine("\nЧЕК");

        int total = 0;

        for (int i = 0; i < orderCount; i++)
        {
            int index = order[i];
            Console.WriteLine($"{dishes[index]} - {prices[index]} руб.");
            total += prices[index];
        }
        Console.Write("Введите промокод (или Enter): ");
        string promo = Console.ReadLine();

        if (promo == "SALE10")
        {
            Console.WriteLine("Промокод применен! Скидка 10%");
            total = (int)(total * 0.9);
        }

        Console.WriteLine($"Итого: {total} руб.");
        Console.WriteLine("Спасибо за заказ!");
    }
}
