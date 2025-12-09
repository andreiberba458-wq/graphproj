namespace graphmap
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
            label1 = new Label();
            Proceed = new Button();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Consolas", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(206, 35);
            label1.Name = "label1";
            label1.Size = new Size(496, 218);
            label1.TabIndex = 0;
            label1.Text = "WELCOME \r\nTO \r\n\r\nVALENZUELANO!";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Proceed
            // 
            Proceed.BackColor = Color.FromArgb(255, 255, 128);
            Proceed.Font = new Font("Sitka Banner", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Proceed.Location = new Point(353, 308);
            Proceed.Name = "Proceed";
            Proceed.Size = new Size(188, 44);
            Proceed.TabIndex = 1;
            Proceed.Text = "PROCEED";
            Proceed.UseVisualStyleBackColor = false;
            Proceed.Click += Proceed_Click;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Consolas", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(340, 142);
            label2.Name = "label2";
            label2.Size = new Size(218, 38);
            label2.TabIndex = 2;
            label2.Text = "JOB FINDER";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = Properties.Resources.Valenzuela_Seal_svg;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 97);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Gemini_Generated_Image_qc2vchqc2vchqc2v;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(897, 491);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(Proceed);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button Proceed;
        private Label label2;
        private PictureBox pictureBox1;
    }
}
