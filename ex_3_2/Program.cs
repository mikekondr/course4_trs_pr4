using System.IO.MemoryMappedFiles;

namespace ex_3_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            try
            {
                using (MemoryMappedFile mmf = MemoryMappedFile.OpenExisting("procfile"))
                {
                    Console.WriteLine("\t\tПроцес В.");
                    Console.WriteLine("Відкривається м'ютекс.");
                    Mutex mutex = Mutex.OpenExisting("testmapmutex");
                    mutex.WaitOne();

                    Console.WriteLine("Непостійний зіставлений у пам'яті файл...");
                    using (MemoryMappedViewStream stream = mmf.CreateViewStream())
                    {
                        //спочатку прочитаємо дані, які записав процес А, щоб змістити курсор
                        BinaryReader reader = new BinaryReader(stream);
                        string procA = reader.ReadString();

                        BinaryWriter writer = new BinaryWriter(stream);
                        Console.WriteLine("Запис даних");
                        //writer.Write(false);
                        writer.Write("world!");
                    }
                    mutex.ReleaseMutex();
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Непостійний зіставлений у пам'яті файл не існує! Запустить процес А!");
                Console.ReadKey();
            }
        }
    }
}
