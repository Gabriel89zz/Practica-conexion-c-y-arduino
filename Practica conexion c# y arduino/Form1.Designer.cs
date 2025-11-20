namespace Practica_conexion_c__y_arduino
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
            btnOn = new Button();
            btnOff = new Button();
            picEstado = new PictureBox();
            cmbPuertos = new ComboBox();
            btnConectar = new Button();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picEstado).BeginInit();
            SuspendLayout();
            // 
            // btnOn
            // 
            btnOn.Location = new Point(263, 278);
            btnOn.Name = "btnOn";
            btnOn.Size = new Size(80, 33);
            btnOn.TabIndex = 0;
            btnOn.Text = "On";
            btnOn.UseVisualStyleBackColor = true;
            btnOn.Click += btnOn_Click;
            // 
            // btnOff
            // 
            btnOff.Location = new Point(410, 278);
            btnOff.Name = "btnOff";
            btnOff.Size = new Size(80, 33);
            btnOff.TabIndex = 1;
            btnOff.Text = "Off";
            btnOff.UseVisualStyleBackColor = true;
            btnOff.Click += btnOff_Click;
            // 
            // picEstado
            // 
            picEstado.Location = new Point(252, 22);
            picEstado.Name = "picEstado";
            picEstado.Size = new Size(238, 224);
            picEstado.SizeMode = PictureBoxSizeMode.StretchImage;
            picEstado.TabIndex = 2;
            picEstado.TabStop = false;
            // 
            // cmbPuertos
            // 
            cmbPuertos.FormattingEnabled = true;
            cmbPuertos.Location = new Point(37, 37);
            cmbPuertos.Name = "cmbPuertos";
            cmbPuertos.Size = new Size(134, 23);
            cmbPuertos.TabIndex = 3;
            // 
            // btnConectar
            // 
            btnConectar.Location = new Point(54, 75);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(103, 30);
            btnConectar.TabIndex = 4;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = true;
            btnConectar.Click += btnConectar_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(282, 349);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(189, 23);
            textBox1.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(btnConectar);
            Controls.Add(cmbPuertos);
            Controls.Add(picEstado);
            Controls.Add(btnOff);
            Controls.Add(btnOn);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picEstado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOn;
        private Button btnOff;
        private PictureBox picEstado;
        private ComboBox cmbPuertos;
        private Button btnConectar;
        private TextBox textBox1;
    }
}
