namespace ClinicDesctop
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
            button = new Button();
            toolTip1 = new ToolTip(components);
            SuspendLayout();
            // 
            // button
            // 
            button.BackColor = Color.FromArgb(255, 128, 0);
            button.Font = new Font("Brush Script MT", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button.Location = new Point(311, 86);
            button.Name = "button";
            button.Size = new Size(109, 63);
            button.TabIndex = 0;
            button.Text = "Кнопка";
            button.UseVisualStyleBackColor = false;
            button.Click += button_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button;
        private ToolTip toolTip1;
    }
}
