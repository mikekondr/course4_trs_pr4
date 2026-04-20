using System.IO.MemoryMappedFiles;

namespace ex_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int[] mas = new int[] { 1, 32, 45, 11, 0, 78, 52 };
            //List<int> inputMas = new List<int>();
            List<string> inputMas = new List<string>();
            
            Console.WriteLine("Масив.");
            for (int i = 0; i < mas.Length; i++)
                Console.Write(mas[i] + " ");

            Console.WriteLine("\nНепостійний зіставлений у пам'яті файл");
            using (MemoryMappedFile mnf = MemoryMappedFile.CreateNew("n_file", 4096))
            {
                using (MemoryMappedViewStream stream = mnf.CreateViewStream())
                {
                    BinaryWriter writer = new BinaryWriter(stream);
                    foreach (int i in mas)
                        //writer.Write(i);
                        writer.Write($"{i}");
                    writer.Close();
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
