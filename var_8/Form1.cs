using System.Diagnostics;
using System.IO.MemoryMappedFiles;

namespace var_8
{
    public partial class Form1 : Form
    {
        private Process? child;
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

            mmf = MemoryMappedFile.CreateOrOpen("App_Data", 256);
            dataReady = new EventWaitHandle(false, EventResetMode.AutoReset, "App_DataReadyEvent");
            dataProcessed = new EventWaitHandle(false, EventResetMode.AutoReset, "App_DataProcessedEvent");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateChildProcess();
        }

        private void CreateChildProcess()
        {
            if (child == null || child.HasExited)
            {
                child = new Process();
                child.StartInfo.FileName = "var_8_p.exe";
                child.EnableRaisingEvents = true;
                child.Exited += Child_Exited;
                child.Start();

                btnChildStart.Enabled = false;
            }
        }

        private void Child_Exited(object? sender, EventArgs e)
        {
            child?.Dispose();
            child = null;
            Invoke(new Action(() => btnChildStart.Enabled = true));
        }

        private void btnChildStart_Click(object sender, EventArgs e)
        {
            CreateChildProcess();
        }

        private async Task SendEventToChild(Direction direction, int l)
        {
            if (child != null)
            {
                Enabled = false;

                using (MemoryMappedViewStream stream = mmf.CreateViewStream())
                using (BinaryWriter writer = new BinaryWriter(stream))
                {
                    writer.Write($"{direction},{l}");
                }
                dataReady.Set();
                await Task.Run(() => dataProcessed.WaitOne());
                Enabled = true;
            }
        }

        private void btnDirection_Click(object sender, EventArgs e)
        {
            if (sender is Control control)
            {
                switch (control.Name)
                {
                    case nameof(btnUp):
                        SendEventToChild(Direction.Up, (int)numL.Value);
                        break;
                    case nameof(btnDown):
                        SendEventToChild(Direction.Down, (int)numL.Value);
                        break;
                    case nameof(btnLeft):
                        SendEventToChild(Direction.Left, (int)numL.Value);
                        break;
                    case nameof(btnRight):
                        SendEventToChild(Direction.Right, (int)numL.Value);
                        break;
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (child != null && !child.HasExited)
            {
                child.Kill();
                child.Dispose();
            }
            mmf?.Dispose();
            dataReady?.Dispose();
            dataProcessed?.Dispose();
        }
    }
}
