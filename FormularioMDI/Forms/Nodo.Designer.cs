namespace FormularioMDI.Forms
{
    partial class Nodo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtTitulo = new TextBox();
            txtAutor = new TextBox();
            txtEditorial = new TextBox();
            txtIsbn = new TextBox();
            btnPortada = new Button();
            btnSave = new Button();
            openFileDialog1 = new OpenFileDialog();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.Controls.Add(pictureBox1, 1, 0);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 2);
            tableLayoutPanel1.Controls.Add(label3, 0, 4);
            tableLayoutPanel1.Controls.Add(label4, 0, 6);
            tableLayoutPanel1.Controls.Add(txtTitulo, 0, 1);
            tableLayoutPanel1.Controls.Add(txtAutor, 0, 3);
            tableLayoutPanel1.Controls.Add(txtEditorial, 0, 5);
            tableLayoutPanel1.Controls.Add(txtIsbn, 0, 7);
            tableLayoutPanel1.Controls.Add(btnPortada, 0, 8);
            tableLayoutPanel1.Controls.Add(btnSave, 0, 9);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 10;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Size = new Size(705, 449);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(214, 3);
            pictureBox1.Name = "pictureBox1";
            tableLayoutPanel1.SetRowSpan(pictureBox1, 10);
            pictureBox1.Size = new Size(488, 443);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Verdana", 12F);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(205, 44);
            label1.TabIndex = 1;
            label1.Text = "Titulo";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Verdana", 12F);
            label2.Location = new Point(3, 88);
            label2.Name = "label2";
            label2.Size = new Size(205, 44);
            label2.TabIndex = 2;
            label2.Text = "Autor";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Verdana", 12F);
            label3.Location = new Point(3, 176);
            label3.Name = "label3";
            label3.Size = new Size(205, 44);
            label3.TabIndex = 3;
            label3.Text = "Editorial";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Verdana", 12F);
            label4.Location = new Point(3, 264);
            label4.Name = "label4";
            label4.Size = new Size(205, 44);
            label4.TabIndex = 4;
            label4.Text = "ISBN";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTitulo
            // 
            txtTitulo.Dock = DockStyle.Fill;
            txtTitulo.Font = new Font("Verdana", 12F);
            txtTitulo.Location = new Point(3, 47);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(205, 27);
            txtTitulo.TabIndex = 6;
            // 
            // txtAutor
            // 
            txtAutor.Dock = DockStyle.Fill;
            txtAutor.Font = new Font("Verdana", 12F);
            txtAutor.Location = new Point(3, 135);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(205, 27);
            txtAutor.TabIndex = 7;
            // 
            // txtEditorial
            // 
            txtEditorial.Dock = DockStyle.Fill;
            txtEditorial.Font = new Font("Verdana", 12F);
            txtEditorial.Location = new Point(3, 223);
            txtEditorial.Name = "txtEditorial";
            txtEditorial.Size = new Size(205, 27);
            txtEditorial.TabIndex = 8;
            // 
            // txtIsbn
            // 
            txtIsbn.Dock = DockStyle.Fill;
            txtIsbn.Font = new Font("Verdana", 12F);
            txtIsbn.Location = new Point(3, 311);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(205, 27);
            txtIsbn.TabIndex = 9;
            // 
            // btnPortada
            // 
            btnPortada.Dock = DockStyle.Fill;
            btnPortada.Font = new Font("Verdana", 9.75F);
            btnPortada.Location = new Point(3, 355);
            btnPortada.Name = "btnPortada";
            btnPortada.Size = new Size(205, 38);
            btnPortada.TabIndex = 10;
            btnPortada.Text = "Agregar portada";
            btnPortada.UseVisualStyleBackColor = true;
            btnPortada.Click += btnPortada_Click;
            // 
            // btnSave
            // 
            btnSave.Dock = DockStyle.Fill;
            btnSave.Font = new Font("Verdana", 9.75F);
            btnSave.Location = new Point(3, 399);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(205, 47);
            btnSave.TabIndex = 11;
            btnSave.Text = "Guardar libro";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "JPEG Files (*.jpg)|*.jpg|PNG Files (*.png)|*.png|BMP Files (*.bmp)|*.bmp|All files (*.*)|*.*";
            openFileDialog1.Title = "Seleccione un archivo de portada";
            // 
            // Nodo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 449);
            Controls.Add(tableLayoutPanel1);
            Name = "Nodo";
            Text = "Nodo";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtTitulo;
        private TextBox txtAutor;
        private TextBox txtEditorial;
        private TextBox txtIsbn;
        private Button btnPortada;
        private OpenFileDialog openFileDialog1;
        private Button btnSave;
    }
}