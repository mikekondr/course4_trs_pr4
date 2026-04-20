using System.IO.MemoryMappedFiles;

namespace ex_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int[] mas = new int[] { 1, 32, 45, 11, -5, 0, 78, 52 };
            //List<int> inputMas = new List<int>();
            List<string> inputMas = new List<string>();

            Console.WriteLine("Масив.");
            for (int i = 0; i < mas.Length; i++)
                Console.Write(mas[i] + " ");

            Console.WriteLine("\nЗіставлений у пам'яті файл з файлу на диску.");
            using (MemoryMappedFile mnf = MemoryMappedFile.CreateFromFile("a1.dta", FileMode.OpenOrCreate, "file", 1))
            {
                using (MemoryMappedViewStream stream = mnf.CreateViewStream())
                {
                    BinaryWriter writer = new BinaryWriter(stream);
                    foreach (int i in mas)
                        //writer.Write(i);
                        writer.Write($"{i}");
                    writer.Close();
                    Console.WriteLine("\nФайл на диску створений та закритий.");
                }

                using (MemoryMappedViewStream stream = mnf.CreateViewStream())
                {
                    BinaryReader reader = new BinaryReader(stream);
                    for (int i = 0; i < mas.Length; i++)
                        //inputMas.Add(reader.ReadInt32());
                        inputMas.Add(reader.ReadString());
                }

                foreach (var i in inputMas)
                    Console.Write(i + " ");
            }
        }
    }
}
