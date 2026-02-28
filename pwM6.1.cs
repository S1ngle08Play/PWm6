public interface ICostCalculationStrategy
{
    double CalculateCost(double distance, int passengers, bool isBusinessClass);
}


public class PlaneStrategy : ICostCalculationStrategy
{
    public double CalculateCost(double distance, int passengers, bool isBusinessClass)
    {
        double price = distance * 0.5;

        if (isBusinessClass)
            price *= 1.5;

        return price * passengers;
    }
}


public class TrainStrategy : ICostCalculationStrategy
{
    public double CalculateCost(double distance, int passengers, bool isBusinessClass)
    {
        double price = distance * 0.3;

        if (isBusinessClass)
            price *= 1.2;

        return price * passengers;
    }
}


public class BusStrategy : ICostCalculationStrategy
{
    public double CalculateCost(double distance, int passengers, bool isBusinessClass)
    {
        double price = distance * 0.2;

        return price * passengers;
    }
}


public class TravelBookingContext
{
    private ICostCalculationStrategy strategy;

    public void SetStrategy(ICostCalculationStrategy strategy)
    {
        this.strategy = strategy;
    }

    public double Calculate(double distance, int passengers, bool isBusinessClass)
    {
        if (strategy == null)
        {
            Console.WriteLine("Стратегия не выбрана!");
            return 0;
        }

        return strategy.CalculateCost(distance, passengers, isBusinessClass);
    }
}

class Program
{
    static void Main()
    {
        TravelBookingContext context = new TravelBookingContext();

        Console.WriteLine("Выберите транспорт: 1 - Самолет, 2 - Поезд, 3 - Автобус");
        int choice = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите расстояние:");
        double distance = double.Parse(Console.ReadLine());

        Console.WriteLine("Введите количество пассажиров:");
        int passengers = int.Parse(Console.ReadLine());

        Console.WriteLine("Бизнес класс? (true/false)");
        bool business = bool.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                context.SetStrategy(new PlaneStrategy());
                break;
            case 2:
                context.SetStrategy(new TrainStrategy());
                break;
            case 3:
                context.SetStrategy(new BusStrategy());
                break;
        }

        double result = context.Calculate(distance, passengers, business);

        Console.WriteLine("Стоимость поездки: " + result);
    }
}