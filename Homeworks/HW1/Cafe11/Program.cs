#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

enum OrderStatus { New, Completed, Cancelled }

class Product
{
    public string Name { get; }
    public string Category { get; }
    public decimal Price { get; }
    public string Details { get; }

    public Product(string name, string category, decimal price, string details = "")
    {
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Цена должна быть больше нуля.");

        Name = name;
        Category = category;
        Price = price;
        Details = details;
    }

    public string Prepare() {
        switch (Category.ToLowerInvariant()) 
        {
            case "кофе": return $"Варим кофе: {Name}";
            case "чай": return $"Завариваем чай: {Name}";
            case "выпечка" or "десерт" or "десерты": return $"Подаём: {Name}";
            default: return $"Готовим: {Name}";
        }
    }

    public override string ToString()
    {
        string info = string.IsNullOrEmpty(Details) ? Category : $"{Category}, {Details}";
        return $"{Name} ({info}) — {Price:0.00} руб.";
    }
}

abstract class ProductList
{
    protected readonly List<Product> _items = new();

    public int Count{ get{ return _items.Count;}} 
    public bool IsEmpty { get{ return _items.Count == 0;}} 
    protected abstract string Title { get; }

    public Product? Get(int number)
    {
         return number >= 1 && number <= _items.Count ? _items[number - 1] : null;
    }

    protected void PrintItems()
    {
        for (int i = 0; i < _items.Count; i++)
            Console.WriteLine($"  {i + 1}. {_items[i]}");
    }

    public virtual void Print()
    {
        Console.WriteLine($"\n    {Title}    ");
        if (IsEmpty)
            Console.WriteLine("  Список пуст.");
        else
            PrintItems();
    }
}

class Menu : ProductList
{
    protected override string Title { get{ return "МЕНЮ КАФЕ";}} 

    public void Add(Product product) { _items.Add(product);}

    public bool Remove(int number)
    {
        if (number < 1 || number > _items.Count) return false;
        _items.RemoveAt(number - 1);
        return true;
    }

    public override void Print()
    {
        Console.WriteLine($"\n    {Title} ({Count} поз.)    ");
        if (IsEmpty)
            Console.WriteLine("  Меню пока пустое.");
        else
            PrintItems();
    }
}

class Order : ProductList
{
    public int Id { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.New;
    public decimal Total 
    { 
        get{
            decimal sum = 0;
            foreach(Product p in _items)
            {
                sum += p.Price;
            }
            return sum;
            }
    }

    protected override string Title {get {return $"ЗАКАЗ №{Id}";}}

    public Order(int id) {Id = id;}

    public string StatusText
    {
        get
        {
            switch (Status)
            {
                case OrderStatus.New:
                    return "Новый";
                case OrderStatus.Completed:  
                    return "Выполнен";
                case OrderStatus.Cancelled: 
                    return "Отменён";
                default:
                    return Status.ToString();
                
            }
        }
        
    }

    public bool Add(Product product)
    {
        if (Status != OrderStatus.New) return false;
        _items.Add(product);
        return true;
    }

    public bool Confirm()
    {
        if (Status != OrderStatus.New || IsEmpty) return false;

        Console.WriteLine("\nПриготовление заказа:");
        foreach (Product item in _items)
            Console.WriteLine($"  • {item.Prepare()}");

        Status = OrderStatus.Completed;
        Console.WriteLine($"Заказ №{Id} готов и передан клиенту.");
        return true;
    }

    public bool Cancel()
    {
        if (Status != OrderStatus.New) return false;
        Status = OrderStatus.Cancelled;
        Console.WriteLine($"Заказ №{Id} отменён.");
        return true;
    }

    public override void Print()
    {
        base.Print();
        Console.WriteLine($"  Итого:  {Total:0.00} руб.");
        Console.WriteLine($"  Статус: {StatusText}");
    }
}

class Program
{
    private static readonly Menu _menu = new();
    private static readonly List<Order> _history = new();

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n    СИМУЛЯТОР КАФЕ  ");
            Console.WriteLine("1. Добавить позицию в меню");
            Console.WriteLine("2. Удалить позицию из меню");
            Console.WriteLine("3. Посмотреть меню");
            Console.WriteLine("4. Оформить заказ");
            Console.WriteLine("5. История заказов");
            Console.WriteLine("0. Выход");

            switch (ReadLine("Выберите действие: "))
            {
                case "1": AddProduct(); break;
                case "2": RemoveProduct(); break;
                case "3": Display(_menu); break;
                case "4": CreateOrder(); break;
                case "5": ShowHistory(); break;
                case "0" or null: return;
                default: Console.WriteLine("Неизвестная команда."); break;
            }
        }
    }

    static string? ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    static void Display(ProductList collection){ collection.Print();}

    static void AddProduct()
    {
        string name = ReadLine("Название: ") ?? "";
        string category = ReadLine("Категория (кофе, чай, выпечка и др.): ") ?? "";
        string priceRaw = (ReadLine("Цена: ") ?? "").Replace(',', '.');

        if (!decimal.TryParse(priceRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
        {
            Console.WriteLine("Ошибка: введите корректное число для цены.");
            return;
        }

        string details = ReadLine("Особенности (можно оставить пустым): ") ?? "";

        try
        {
            _menu.Add(new Product(name, category, price, details));
            Console.WriteLine("Позиция добавлена в меню.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static void RemoveProduct()
    {
        Display(_menu);
        if (_menu.IsEmpty) return;

        string? input = ReadLine("Номер позиции для удаления: ");
        if (int.TryParse(input, out int number) && _menu.Remove(number))
            Console.WriteLine("Позиция удалена.");
        else
            Console.WriteLine("Неверный номер позиции.");
    }

    static void CreateOrder()
    {
        if (_menu.IsEmpty)
        {
            Console.WriteLine("Меню пустое — сначала добавьте позиции.");
            return;
        }

        Order order = new(_history.Count + 1);
        Display(_menu);

        while (true)
        {
            string? input = ReadLine("Номер позиции (0 — завершить выбор): ");
            if (input == null) return;

            if (int.TryParse(input, out int number))
            {
                if (number == 0) break;
                if (_menu.Get(number) is Product product)
                {
                    order.Add(product);
                    Console.WriteLine($"  + {product.Name} (сумма: {order.Total:0.00} руб.)");
                    continue;
                }
            }
            Console.WriteLine("Неверный номер.");
        }

        if (order.IsEmpty)
        {
            Console.WriteLine("Заказ не создан: не выбрано ни одной позиции.");
            return;
        }

        Display(order);

        while (true)
        {
            string? choice = ReadLine("1 — подтвердить, 0 — отменить: ");
            if (choice == "1") { order.Confirm(); break; }
            if (choice == "0") { order.Cancel(); break; }
            if (choice == null) return;
        }

        _history.Add(order);
    }

    static void ShowHistory()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("\nИстория заказов пуста.");
            return;
        }

        Console.WriteLine($"\n    ИСТОРИЯ ЗАКАЗОВ ({_history.Count}) ");
        foreach (Order order in _history)
            Display(order);
    }
}
