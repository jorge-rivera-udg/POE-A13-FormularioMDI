namespace FormularioMDI.Forms
{
    partial class Lista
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnClear = new Button();
            btnShow = new Button();
            btnSearch = new Button();
            btnDeleteEnd = new Button();
            btnDelete = new Button();
            btnInsertLast = new Button();
            btnInsert = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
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
            tableLayoutPanel3 = new TableLayoutPanel();
            pictureBox2 = new PictureBox();
            lblLibro = new Label();
            dataGridView1 = new DataGridView();
            Libro = new DataGridViewTextBoxColumn();
            Portada = new DataGridViewImageColumn();
            openFileDialog1 = new OpenFileDialog();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 2);
            tableLayoutPanel1.Controls.Add(dataGridView1, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(824, 561);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            tableLayoutPanel1.SetColumnSpan(flowLayoutPanel1, 2);
            flowLayoutPanel1.Controls.Add(btnClear);
            flowLayoutPanel1.Controls.Add(btnShow);
            flowLayoutPanel1.Controls.Add(btnSearch);
            flowLayoutPanel1.Controls.Add(btnDeleteEnd);
            flowLayoutPanel1.Controls.Add(btnDelete);
            flowLayoutPanel1.Controls.Add(btnInsertLast);
            flowLayoutPanel1.Controls.Add(btnInsert);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(818, 50);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.AutoSize = true;
            btnClear.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClear.Location = new Point(734, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(81, 25);
            btnClear.TabIndex = 4;
            btnClear.Text = "Limpiar lista";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnShow
            // 
            btnShow.AutoSize = true;
            btnShow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnShow.Location = new Point(625, 3);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(103, 25);
            btnShow.TabIndex = 0;
            btnShow.Text = "Mostrar primero";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnSearch
            // 
            btnSearch.AutoSize = true;
            btnSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSearch.Location = new Point(536, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(83, 25);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Buscar titulo";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDeleteEnd
            // 
            btnDeleteEnd.AutoSize = true;
            btnDeleteEnd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDeleteEnd.Location = new Point(453, 3);
            btnDeleteEnd.Name = "btnDeleteEnd";
            btnDeleteEnd.Size = new Size(77, 25);
            btnDeleteEnd.TabIndex = 6;
            btnDeleteEnd.Text = "Eliminar fin";
            btnDeleteEnd.UseVisualStyleBackColor = true;
            btnDeleteEnd.Click += btnDeleteEnd_Click;
            // 
            // btnDelete
            // 
            btnDelete.AutoSize = true;
            btnDelete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDelete.Location = new Point(355, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(92, 25);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Eliminar inicio";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnInsertLast
            // 
            btnInsertLast.AutoSize = true;
            btnInsertLast.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnInsertLast.Location = new Point(276, 3);
            btnInsertLast.Name = "btnInsertLast";
            btnInsertLast.Size = new Size(73, 25);
            btnInsertLast.TabIndex = 5;
            btnInsertLast.Text = "Insertar fin";
            btnInsertLast.UseVisualStyleBackColor = true;
            btnInsertLast.Click += btnInsertLast_Click;
            // 
            // btnInsert
            // 
            btnInsert.AutoSize = true;
            btnInsert.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnInsert.Location = new Point(182, 3);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(88, 25);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "Insertar inicio";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel2.Controls.Add(pictureBox1, 1, 4);
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(label2, 0, 1);
            tableLayoutPanel2.Controls.Add(label3, 0, 2);
            tableLayoutPanel2.Controls.Add(label4, 0, 3);
            tableLayoutPanel2.Controls.Add(txtTitulo, 1, 0);
            tableLayoutPanel2.Controls.Add(txtAutor, 1, 1);
            tableLayoutPanel2.Controls.Add(txtEditorial, 1, 2);
            tableLayoutPanel2.Controls.Add(txtIsbn, 1, 3);
            tableLayoutPanel2.Controls.Add(btnPortada, 0, 4);
            tableLayoutPanel2.Controls.Add(btnSave, 1, 5);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 59);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 6;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.Size = new Size(406, 386);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(124, 155);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(279, 148);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Verdana", 11.25F);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(115, 38);
            label1.TabIndex = 0;
            label1.Text = "Titulo";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Verdana", 11.25F);
            label2.Location = new Point(3, 38);
            label2.Name = "label2";
            label2.Size = new Size(115, 38);
            label2.TabIndex = 1;
            label2.Text = "Autor";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Verdana", 11.25F);
            label3.Location = new Point(3, 76);
            label3.Name = "label3";
            label3.Size = new Size(115, 38);
            label3.TabIndex = 2;
            label3.Text = "Editorial";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Verdana", 11.25F);
            label4.Location = new Point(3, 114);
            label4.Name = "label4";
            label4.Size = new Size(115, 38);
            label4.TabIndex = 3;
            label4.Text = "ISBN";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtTitulo
            // 
            txtTitulo.Dock = DockStyle.Fill;
            txtTitulo.Location = new Point(124, 3);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(279, 23);
            txtTitulo.TabIndex = 4;
            // 
            // txtAutor
            // 
            txtAutor.Dock = DockStyle.Fill;
            txtAutor.Location = new Point(124, 41);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(279, 23);
            txtAutor.TabIndex = 5;
            // 
            // txtEditorial
            // 
            txtEditorial.Dock = DockStyle.Fill;
            txtEditorial.Location = new Point(124, 79);
            txtEditorial.Name = "txtEditorial";
            txtEditorial.Size = new Size(279, 23);
            txtEditorial.TabIndex = 6;
            // 
            // txtIsbn
            // 
            txtIsbn.Dock = DockStyle.Fill;
            txtIsbn.Location = new Point(124, 117);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(279, 23);
            txtIsbn.TabIndex = 7;
            // 
            // btnPortada
            // 
            btnPortada.Location = new Point(3, 155);
            btnPortada.Name = "btnPortada";
            btnPortada.Size = new Size(115, 55);
            btnPortada.TabIndex = 8;
            btnPortada.Text = "seleccionar portada";
            btnPortada.UseVisualStyleBackColor = true;
            btnPortada.Click += btnPortada_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(124, 309);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(133, 40);
            btnSave.TabIndex = 9;
            btnSave.Text = "Guardar Libro";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel1.SetColumnSpan(tableLayoutPanel3, 2);
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel3.Controls.Add(pictureBox2, 1, 0);
            tableLayoutPanel3.Controls.Add(lblLibro, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 451);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(818, 107);
            tableLayoutPanel3.TabIndex = 3;
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Location = new Point(575, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(240, 101);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // lblLibro
            // 
            lblLibro.AutoSize = true;
            lblLibro.Dock = DockStyle.Fill;
            lblLibro.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLibro.Location = new Point(3, 0);
            lblLibro.Name = "lblLibro";
            lblLibro.Size = new Size(566, 107);
            lblLibro.TabIndex = 1;
            lblLibro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Libro, Portada });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(415, 59);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(406, 386);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Libro
            // 
            Libro.HeaderText = "Libro";
            Libro.Name = "Libro";
            // 
            // Portada
            // 
            Portada.HeaderText = "Portada";
            Portada.Name = "Portada";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "JPEG Files (*.jpg)|*.jpg|PNG Files (*.png)|*.png|BMP Files (*.bmp)|*.bmp|All files (*.*)|*.*";
            openFileDialog1.Title = "Seleccione una portada";
            // 
            // Lista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 561);
            Controls.Add(tableLayoutPanel1);
            Name = "Lista";
            Text = "Lista";
            tableLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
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
        private TableLayoutPanel tableLayoutPanel3;
        private PictureBox pictureBox2;
        private Label lblLibro;
        private OpenFileDialog openFileDialog1;
        private Button btnShow;
        private Button btnSearch;
        private Button btnDelete;
        private Button btnInsert;
        private DataGridView dataGridView1;
        private Button btnClear;
        private Button btnSave;
        private DataGridViewTextBoxColumn Libro;
        private DataGridViewImageColumn Portada;
        private Button btnInsertLast;
        private Button btnDeleteEnd;
    }
}