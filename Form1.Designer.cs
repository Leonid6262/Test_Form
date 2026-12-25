namespace Test_Form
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
            SuspendLayout();
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None; // Полностью отключаем пересчет координат
            FormBorderStyle = FormBorderStyle.FixedSingle; // Сначала задаем рамку Aero/Win11
            MaximizeBox = false;
            ClientSize = new Size(328, 236);
            Name = "Form1";
            Text = "Pulses test";
            ResumeLayout(false);


            //AutoScaleDimensions = new SizeF(8F, 16F);
            //AutoScaleMode = AutoScaleMode.Font;
            //ClientSize = new Size(328, 236);           
            //Name = "Form1";
            //Text = "Pulses test";
            //ResumeLayout(false);
            //FormBorderStyle = FormBorderStyle.FixedSingle;
            //MaximizeBox = false;
        }

        #endregion
    }
}
