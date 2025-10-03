using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace Parallel_Laboratory_Kontrol_1_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Использование: Program.exe <sourceDir> <numThreads>");
                return;
            }

            string sourceDir = args[0];
            int numThreads = int.Parse(args[1]);

            var filesQueue = new ConcurrentQueue<string>();
            EnqueueFiles(sourceDir, filesQueue);

            ParallelOptions options = new ParallelOptions { MaxDegreeOfParallelism = numThreads };
            Parallel.ForEach(filesQueue, options, file =>
            {
                string destFile = Path.Combine("Copy_" + sourceDir, file.Substring(sourceDir.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(destFile));
                File.Copy(file, destFile, true);
            });

            Console.WriteLine("Копирование завершено.");
        }

        static void EnqueueFiles(string dir, ConcurrentQueue<string> queue)
        {
            foreach (var file in Directory.GetFiles(dir))
                queue.Enqueue(file);
            foreach (var subDir in Directory.GetDirectories(dir))
                EnqueueFiles(subDir, queue);
        }
    }
}
