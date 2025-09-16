using System;
using System.Collections.Generic;

// Инвойс СРП
class Item { public string Name; public double Price; }
class Invoice { public int Id; public List<Item> Items; public double TaxRate; }
class InvoiceCalculator { public double Total(Invoice i) { double sum = 0; i.Items.ForEach(x => sum += x.Price); return sum * (1 + i.TaxRate); } }
class InvoiceRepository { public void Save(Invoice i) => Console.WriteLine($"Invoice {i.Id} saved"); }

// Скидки ОСП
interface IDiscount { double Apply(double amount); }
class RegularDiscount : IDiscount { public double Apply(double a) => a; }
class SilverDiscount : IDiscount { public double Apply(double a) => a * 0.9; }
class GoldDiscount : IDiscount { public double Apply(double a) => a * 0.8; }

// работники айсипи
interface IWorkable { void Work(); }
interface IFeedable { void Eat(); }
interface ISleepable { void Sleep(); }
class HumanWorker : IWorkable, IFeedable, ISleepable
{ public void Work() => Console.WriteLine("Human works"); public void Eat() => Console.WriteLine("Human eats"); public void Sleep() => Console.WriteLine("Human sleeps"); }
class RobotWorker : IWorkable { public void Work() => Console.WriteLine("Robot works"); }

// уведомления дип
interface INotificationService { void Send(string msg); }
class EmailService : INotificationService { public void Send(string msg) => Console.WriteLine($"Email: {msg}"); }
class SmsService : INotificationService { public void Send(string msg) => Console.WriteLine($"SMS: {msg}"); }
class Notification { INotificationService _service; public Notification(INotificationService s) { _service = s; } public void SendMessage(string msg) => _service.Send(msg); }

// Мэйн
class Program
{
    static void Main()
    {
        // СРП
        var inv = new Invoice { Id = 1, Items = new List<Item> { new Item { Name = "Book", Price = 100 } }, TaxRate = 0.1 };
        var calc = new InvoiceCalculator();
        Console.WriteLine($"Invoice Total: {calc.Total(inv)}");
        new InvoiceRepository().Save(inv);

        // ОСП
        IDiscount discount = new SilverDiscount();
        Console.WriteLine($"Discounted amount: {discount.Apply(200)}");

        // Айсипи
        IWorkable human = new HumanWorker();
        human.Work();
        IWorkable robot = new RobotWorker();
        robot.Work();

        // Дип
        var notification = new Notification(new EmailService());
        notification.SendMessage("Order processed!");
    }
}


// Вывод

// Инвойс хранит данные , калькулятор считает сумму, репозиторий сохраняет.

// скидки через интерфейс не меняют уже сущест. код

// роботы используют нужный интерфейс

// дип зависим от абстракций