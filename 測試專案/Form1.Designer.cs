namespace 測試專案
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
            button1 = new Button();
            label1 = new Label();
            baberStatusLab = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(445, 113);
            button1.Name = "button1";
            button1.Size = new Size(149, 66);
            button1.TabIndex = 0;
            button1.Text = "起床";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(116, 135);
            label1.Name = "label1";
            label1.Size = new Size(122, 23);
            label1.TabIndex = 1;
            label1.Text = "老闆當前狀態:";
            // 
            // baberStatusLab
            // 
            baberStatusLab.AutoSize = true;
            baberStatusLab.Location = new Point(290, 135);
            baberStatusLab.Name = "baberStatusLab";
            baberStatusLab.Size = new Size(63, 23);
            baberStatusLab.TabIndex = 1;
            baberStatusLab.Text = "Status";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(baberStatusLab);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label baberStatusLab;
    }
}
