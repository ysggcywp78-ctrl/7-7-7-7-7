using System;
using System.IO;

// --- Специалисты: по одной обязанности на класс ---

class OrderValidator
{
    public bool Validate(string itemName, int quantity, out string error)
    {
        if (string.IsNullOrEmpty(itemName))
        {
            error = "Ошибка: Название товара не может быть пустым.";
            return false;
        }
        if (quantity <= 0)
        {
            error = "Ошибка: Количество должно быть больше нуля.";
            return false;
        }
        error = null;
        return true;
    }
}

class OrderRepository
{
    public void Save(string itemName, int quantity)
    {
        File.WriteAllText("order.txt", $"Товар: {itemName}, Количество: {quantity}");
        Console.WriteLine("Заказ сохранен в файл.");
    }
}

class NotificationService
{
    public void Notify()
    {
        Console.WriteLine("Отправка email-уведомления: 'Ваш заказ принят'.");
    }
}

// --- Оркестратор: только координация, сам ничего не делает ---

class OrderProcessor
{
    private readonly OrderValidator _validator;
    private readonly OrderRepository _repository;
    private readonly NotificationService _notifier;

    public OrderProcessor()
    {
        _validator = new OrderValidator();
        _repository = new OrderRepository();
        _notifier = new NotificationService();
    }

    public void ProcessOrder(string itemName, int quantity)
    {
        if (!_validator.Validate(itemName, quantity, out string error))
        {
            Console.WriteLine(error);
            return;
        }
        Console.WriteLine("Заказ прошел валидацию.");

        _repository.Save(itemName, quantity);
        _notifier.Notify();
    }
}

// --- Точка входа: ввод из консоли, вывод как в примере ---

class Program
{
    static void Main()
    {
        var processor = new OrderProcessor();

        Console.WriteLine("--- Обработка нового заказа ---");
        Console.Write("Введите название товара: ");
        string name = Console.ReadLine();
        Console.Write("Введите количество: ");
        int qty = int.Parse(Console.ReadLine());
        Console.WriteLine();
        processor.ProcessOrder(name, qty);

        Console.WriteLine();
        Console.WriteLine("--- Попытка обработки некорректного заказа ---");
        Console.Write("Введите название товара: ");
        name = Console.ReadLine();
        Console.Write("Введите количество: ");
        qty = int.Parse(Console.ReadLine());
        Console.WriteLine();
        processor.ProcessOrder(name, qty);
    }
}