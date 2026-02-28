public interface IObserver
{
    void Update(string stockName, double price);
}

public interface ISubject
{
    void Subscribe(string stockName, IObserver observer);
    void Unsubscribe(string stockName, IObserver observer);
    void Notify(string stockName, double price);
}

using System;
using System.Collections.Generic;

public class StockExchange : ISubject
{
    private Dictionary<string, List<IObserver>> observers =
        new Dictionary<string, List<IObserver>>();

    public void Subscribe(string stockName, IObserver observer)
    {
        if (!observers.ContainsKey(stockName))
        {
            observers[stockName] = new List<IObserver>();
        }

        observers[stockName].Add(observer);
        Console.WriteLine("Подписка оформлена на " + stockName);
    }

    public void Unsubscribe(string stockName, IObserver observer)
    {
        if (observers.ContainsKey(stockName))
        {
            observers[stockName].Remove(observer);
            Console.WriteLine("Отписка от " + stockName);
        }
    }

    public void Notify(string stockName, double price)
    {
        if (observers.ContainsKey(stockName))
        {
            foreach (var observer in observers[stockName])
            {
                observer.Update(stockName, price);
            }
        }
    }

    // Метод изменения цены
    public void ChangePrice(string stockName, double newPrice)
    {
        Console.WriteLine("Цена акции " + stockName + " изменилась: " + newPrice);
        Notify(stockName, newPrice);
    }
}

public class Trader : IObserver
{
    public string Name;

    public Trader(string name)
    {
        Name = name;
    }

    public void Update(string stockName, double price)
    {
        Console.WriteLine("Трейдер " + Name +
            " получил обновление: " + stockName +
            " = " + price);
    }
}

public class TradingRobot : IObserver
{
    public double BuyLimit;

    public TradingRobot(double buyLimit)
    {
        BuyLimit = buyLimit;
    }

    public void Update(string stockName, double price)
    {
        if (price < BuyLimit)
        {
            Console.WriteLine("Робот покупает " + stockName +
                " по цене " + price);
        }
        else
        {
            Console.WriteLine("Робот следит за " + stockName);
        }
    }
}

class Program
{
    static void Main()
    {
        StockExchange exchange = new StockExchange();

        Trader trader1 = new Trader("Ali");
        TradingRobot robot1 = new TradingRobot(100);

        exchange.Subscribe("AAPL", trader1);
        exchange.Subscribe("AAPL", robot1);

        exchange.ChangePrice("AAPL", 120);
        exchange.ChangePrice("AAPL", 80);

        exchange.Unsubscribe("AAPL", trader1);

        exchange.ChangePrice("AAPL", 70);
    }
}