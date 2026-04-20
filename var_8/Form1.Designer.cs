namespace var_8
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            numL = new NumericUpDown();
            btnUp = new Button();
            btnDown = new Button();
            btnRight = new Button();
            btnLeft = new Button();
            btnChildStart = new Button();
            ((System.ComponentModel.ISupportInitialize)numL).BeginInit();
            SuspendLayout();
            // 
            // numL
            // 
            numL.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            numL.Location = new Point(336, 200);
            numL.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numL.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numL.Name = "numL";
            numL.RightToLeft = RightToLeft.No;
            numL.Size = new Size(129, 39);
            numL.TabIndex = 0;
            numL.TextAlign = HorizontalAlignment.Center;
            numL.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnUp
            // 
            btnUp.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnUp.Location = new Point(325, 144);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(150, 46);
            btnUp.TabIndex = 1;
            btnUp.Text = "⇧⇧";
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnDirection_Click;
            // 
            // btnDown
            // 
            btnDown.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnDown.Location = new Point(325, 246);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(150, 46);
            btnDown.TabIndex = 2;
            btnDown.Text = "⇩⇩";
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDirection_Click;
            // 
            // btnRight
            // 
            btnRight.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnRight.Location = new Point(481, 196);
            btnRight.Name = "btnRight";
            btnRight.Size = new Size(150, 46);
            btnRight.TabIndex = 3;
            btnRight.Text = "⇨⇨";
            btnRight.UseVisualStyleBackColor = true;
            btnRight.Click += btnDirection_Click;
            // 
            // btnLeft
            // 
            btnLeft.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnLeft.Location = new Point(178, 196);
            btnLeft.Name = "btnLeft";
            btnLeft.Size = new Size(150, 46);
            btnLeft.TabIndex = 4;
            btnLeft.Text = "⇦⇦";
            btnLeft.UseVisualStyleBackColor = true;
            btnLeft.Click += btnDirection_Click;
            // 
            // btnChildStart
            // 
            btnChildStart.Location = new Point(638, 392);
            btnChildStart.Name = "btnChildStart";
            btnChildStart.Size = new Size(150, 46);
            btnChildStart.TabIndex = 5;
            btnChildStart.Text = "Запустити";
            btnChildStart.UseVisualStyleBackColor = true;
            btnChildStart.Click += btnChildStart_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnChildStart);
            Controls.Add(btnLeft);
            Controls.Add(btnRight);
            Controls.Add(btnDown);
            Controls.Add(btnUp);
            Controls.Add(numL);
            Name = "Form1";
            Text = "Main";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numL).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private NumericUpDown numL;
        private Button btnUp;
        private Button btnDown;
        private Button btnRight;
        private Button btnLeft;
        private Button btnChildStart;
    }
}
