using System;

namespace GC_LoadSimulation
{
    class Program
    {
        static void Main(string[] args)
        {
            GcSimulator simulator = new GcSimulator();

            while (true)
            {
                try
                {
                    Console.WriteLine("=== Контрольная точка №41: Симуляция нагрузки GC ===");
                    Console.WriteLine("1. Запустить симуляцию полностью (ShortLived, LongLived, HeavyLoh, GC.Collect)");
                    Console.WriteLine("2. Выход");
                    Console.Write("Выберите действие: ");
                    string? choice = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(choice) || choice.Trim().ToLower() == "stop" || choice == "2")
                    {
                        break;
                    }

                    if (choice == "1")
                    {
                        simulator.RunShortLived();
                        simulator.RunLongLived();
                        simulator.RunHeavyLoh();
                        simulator.RunForcedCollection();
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор. Попробуйте снова.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
    }
}