namespace Cracktro_Csipai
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tnrAppTimer = new System.Windows.Forms.Timer(components);
            RnbowTimer = new System.Windows.Forms.Timer(components);
            ScanlineTimer = new System.Windows.Forms.Timer(components);
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // tnrAppTimer
            // 
            tnrAppTimer.Enabled = true;
            tnrAppTimer.Interval = 10;
            tnrAppTimer.Tick += tnrAppTimer_Tick;
            // 
            // RnbowTimer
            // 
            RnbowTimer.Enabled = true;
            RnbowTimer.Interval = 50;
            RnbowTimer.Tick += RnbowTimer_Tick;
            // 
            // ScanlineTimer
            // 
            ScanlineTimer.Enabled = true;
            ScanlineTimer.Interval = 5;
            ScanlineTimer.Tick += timer1_Tick;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-3, 332);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(205, 205);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(523, 332);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(205, 205);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 441);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Cracktro";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer tnrAppTimer;
        private System.Windows.Forms.Timer RnbowTimer;
        private System.Windows.Forms.Timer ScanlineTimer;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}
