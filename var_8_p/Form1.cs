using System.IO.MemoryMappedFiles;

namespace var_8_p
{
    public partial class Form1 : Form
    {
        private MemoryMappedFile mmf;

        private EventWaitHandle dataReady;
        private EventWaitHandle dataProcessed;

        enum Direction
        {
            Up = 0,
            Down = 1,
            Left = 2,
            Right = 3
        }

        public Form1()
        {
            InitializeComponent();
            try
            {
                mmf = MemoryMappedFile.OpenExisting("App_Data");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Програма не призначена для безпосереднього запуску.",
                    "ПОМИЛКА", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Environment.Exit(0);
            }

            
            dataReady = new EventWaitHandle(false, EventResetMode.AutoReset, "App_DataReadyEvent");
            dataProcessed = new EventWaitHandle(false, EventResetMode.AutoReset, "App_DataProcessedEvent");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            new Thread(BackgroundTask)
            {
                IsBackground = true

            }.Start();
        }

        private void BackgroundTask()
        {
            while (true)
            {
                dataReady.WaitOne();
                using (MemoryMappedViewStream stream = mmf.CreateViewStream())
                {
                    BinaryReader reader = new BinaryReader(stream);
                    string data = reader.ReadString();
                    string[] parts = data.Split(',');
                    Direction direction = Enum.Parse<Direction>(parts[0]);
                    int l = int.Parse(parts[1]);

                    Invoke(new Action(() =>
                    {
                        switch (direction)
                        {
                            case Direction.Up:
                                panel.Top -= l;
                                break;
                            case Direction.Down:
                                panel.Top += l;
                                break;
                            case Direction.Left:
                                panel.Left -= l;
                                break;
                            case Direction.Right:
                                panel.Left += l;
                                break;
                        }
                    }));
                }
                dataProcessed.Set();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            dataReady?.Dispose();
            dataProcessed?.Dispose();
            mmf?.Dispose();
        }
    }
}
