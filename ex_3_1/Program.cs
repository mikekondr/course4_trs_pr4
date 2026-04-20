using System.Diagnostics;
using System.IO.MemoryMappedFiles;

namespace ex_3_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using (MemoryMappedFile mmf = MemoryMappedFile.CreateNew("procfile", 10000))
            {
                bool mutexCreated;
                Console.WriteLine("\t\tПроцес А.");
                Console.WriteLine("Створюється м'ютекс...");
                Mutex mutex = new Mutex(true, "testmapmutex", out mutexCreated);

                Console.WriteLine("Непостійний зіставлений у пам'яті файл...");
                using (MemoryMappedViewStream stream = mmf.CreateViewStream())
                {
                    BinaryWriter writer = new BinaryWriter(stream);
                    Console.WriteLine("Запис даних");
                    //writer.Write(true);
                    writer.Write("Hello, ");
                }
                mutex.ReleaseMutex();

                Process procB = new Process();
                procB.StartInfo.FileName = @"ex_3_2.exe";
                procB.Start();
                Console.WriteLine("Запуск процесу B. Для продовження натисніть Enter...");
                Console.ReadLine();

                mutex.WaitOne();
                using (MemoryMappedViewStream stream = mmf.CreateViewStream())
                {
                    BinaryReader reader = new BinaryReader(stream);
                    //Console.WriteLine("Процес А передав: {0}", reader.ReadBoolean());
                    //Console.WriteLine("Процес В передав: {0}", reader.ReadBoolean());
                    Console.WriteLine("Процес А передав: {0}", reader.ReadString());
                    Console.WriteLine("Процес В передав: {0}", reader.ReadString());
                }
                mutex.ReleaseMutex();
            }
        }
    }
}
