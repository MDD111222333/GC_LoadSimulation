// GcSimulator.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace GC_LoadSimulation
{
    public class GcSimulator
    {
        private List<byte[]> longLivedStorage = new List<byte[]>();
        private List<byte[]> heavyLohStorage = new List<byte[]>();

        public void RunShortLived()
        {
            int gen0Before = GC.CollectionCount(0);
            int gen1Before = GC.CollectionCount(1);
            int gen2Before = GC.CollectionCount(2);

            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < 300_000; i++)
            {
                byte[] temp = new byte[200];
            }
            sw.Stop();

            int gen0After = GC.CollectionCount(0);
            int gen1After = GC.CollectionCount(1);
            int gen2After = GC.CollectionCount(2);

            Console.WriteLine("--- Метод ShortLived() ---");
            Console.WriteLine($"Время выполнения: {sw.ElapsedMilliseconds} мс");
            Console.WriteLine($"Gen0 сборок: {gen0After - gen0Before}");
            Console.WriteLine($"Gen1 сборок: {gen1After - gen1Before}");
            Console.WriteLine($"Gen2 сборок: {gen2After - gen2Before}\n");
        }

        public void RunLongLived()
        {
            int gen0Before = GC.CollectionCount(0);
            int gen1Before = GC.CollectionCount(1);
            int gen2Before = GC.CollectionCount(2);

            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < 5_000; i++)
            {
                byte[] block = new byte[512];
                longLivedStorage.Add(block);
            }
            sw.Stop();

            int gen0After = GC.CollectionCount(0);
            int gen1After = GC.CollectionCount(1);
            int gen2After = GC.CollectionCount(2);

            Console.WriteLine("--- Метод LongLived() ---");
            Console.WriteLine($"Время выполнения: {sw.ElapsedMilliseconds} мс");
            Console.WriteLine($"Gen0 сборок: {gen0After - gen0Before}");
            Console.WriteLine($"Gen1 сборок: {gen1After - gen1Before}");
            Console.WriteLine($"Gen2 сборок: {gen2After - gen2Before}\n");
        }

        public void RunHeavyLoh()
        {
            int gen0Before = GC.CollectionCount(0);
            int gen1Before = GC.CollectionCount(1);
            int gen2Before = GC.CollectionCount(2);

            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < 20; i++)
            {
                byte[] lohBlock = new byte[100_000];
                heavyLohStorage.Add(lohBlock);
            }
            sw.Stop();

            int gen0After = GC.CollectionCount(0);
            int gen1After = GC.CollectionCount(1);
            int gen2After = GC.CollectionCount(2);

            Console.WriteLine("--- Метод HeavyLoh() ---");
            Console.WriteLine($"Время выполнения: {sw.ElapsedMilliseconds} мс");
            Console.WriteLine($"Gen0 сборок: {gen0After - gen0Before}");
            Console.WriteLine($"Gen1 сборок: {gen1After - gen1Before}");
            Console.WriteLine($"Gen2 сборок: {gen2After - gen2Before}\n");
        }

        public void RunForcedCollection()
        {
            Stopwatch sw = Stopwatch.StartNew();
            GC.Collect(2, GCCollectionMode.Forced, blocking: true);
            sw.Stop();

            Console.WriteLine("--- Принудительный сбор (GC.Collect) ---");
            Console.WriteLine($"Пауза блокирующего сбора: {sw.ElapsedMilliseconds} мс\n");
        }
    }
}