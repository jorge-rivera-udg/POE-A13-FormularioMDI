namespace FormularioMDI.Forms
{
    partial class Pila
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
            button1 = new Button();
            btnPeek = new Button();
            btnPop = new Button();
            btnPush = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            pictureBox2 = new PictureBox();
            lblResults = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            btnSave = new Button();
            pictureBox1 = new PictureBox();
            tableLayoutPanel5 = new TableLayoutPanel();
            btnLoad = new Button();
            Titulo = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtTitulo = new TextBox();
            txtAutor = new TextBox();
            txtEditorial = new TextBox();
            txtIsbn = new TextBox();
            dataGridView1 = new DataGridView();
            pilaTitulo = new DataGridViewTextBoxColumn();
            pilaPortada = new DataGridViewImageColumn();
            openFileDialog1 = new OpenFileDialog();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 2);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 1);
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
            flowLayoutPanel1.Controls.Add(button1);
            flowLayoutPanel1.Controls.Add(btnPeek);
            flowLayoutPanel1.Controls.Add(btnPop);
            flowLayoutPanel1.Controls.Add(btnPush);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(818, 50);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button1.Font = new Font("Verdana", 9.75F);
            button1.Location = new Point(726, 3);
            button1.Name = "button1";
            button1.Size = new Size(89, 26);
            button1.TabIndex = 0;
            button1.Text = "Limpiar pila";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnClear_Click;
            // 
            // btnPeek
            // 
            btnPeek.AutoSize = true;
            btnPeek.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPeek.Font = new Font("Verdana", 9.75F);
            btnPeek.Location = new Point(653, 3);
            btnPeek.Name = "btnPeek";
            btnPeek.Size = new Size(67, 26);
            btnPeek.TabIndex = 1;
            btnPeek.Text = "Mostrar";
            btnPeek.UseVisualStyleBackColor = true;
            btnPeek.Click += btnPeek_Click;
            // 
            // btnPop
            // 
            btnPop.AutoSize = true;
            btnPop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPop.Font = new Font("Verdana", 9.75F);
            btnPop.Location = new Point(581, 3);
            btnPop.Name = "btnPop";
            btnPop.Size = new Size(66, 26);
            btnPop.TabIndex = 2;
            btnPop.Text = "Eliminar";
            btnPop.UseVisualStyleBackColor = true;
            btnPop.Click += btnPop_Click;
            // 
            // btnPush
            // 
            btnPush.AutoSize = true;
            btnPush.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPush.Font = new Font("Verdana", 9.75F);
            btnPush.Location = new Point(506, 3);
            btnPush.Name = "btnPush";
            btnPush.Size = new Size(69, 26);
            btnPush.TabIndex = 3;
            btnPush.Text = "Insertar";
            btnPush.UseVisualStyleBackColor = true;
            btnPush.Click += btnPush_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel1.SetColumnSpan(tableLayoutPanel2, 2);
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel2.Controls.Add(pictureBox2, 1, 0);
            tableLayoutPanel2.Controls.Add(lblResults, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 451);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(818, 107);
            tableLayoutPanel2.TabIndex = 1;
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
            // lblResults
            // 
            lblResults.AutoSize = true;
            lblResults.Dock = DockStyle.Fill;
            lblResults.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResults.Location = new Point(3, 0);
            lblResults.Name = "lblResults";
            lblResults.Size = new Size(566, 107);
            lblResults.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
            tableLayoutPanel3.Controls.Add(tableLayoutPanel4, 0, 5);
            tableLayoutPanel3.Controls.Add(pictureBox1, 1, 4);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel5, 0, 4);
            tableLayoutPanel3.Controls.Add(Titulo, 0, 0);
            tableLayoutPanel3.Controls.Add(label2, 0, 1);
            tableLayoutPanel3.Controls.Add(label3, 0, 2);
            tableLayoutPanel3.Controls.Add(label4, 0, 3);
            tableLayoutPanel3.Controls.Add(txtTitulo, 1, 0);
            tableLayoutPanel3.Controls.Add(txtAutor, 1, 1);
            tableLayoutPanel3.Controls.Add(txtEditorial, 1, 2);
            tableLayoutPanel3.Controls.Add(txtIsbn, 1, 3);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 59);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 6;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel3.Size = new Size(406, 386);
            tableLayoutPanel3.TabIndex = 2;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 3;
            tableLayoutPanel3.SetColumnSpan(tableLayoutPanel4, 2);
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel4.Controls.Add(btnSave, 1, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 346);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel4.Size = new Size(400, 37);
            tableLayoutPanel4.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.Dock = DockStyle.Fill;
            btnSave.Location = new Point(135, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 31);
            btnSave.TabIndex = 0;
            btnSave.Text = "Guardar Libro";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(136, 231);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(267, 109);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.Controls.Add(btnLoad, 0, 1);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(3, 231);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            tableLayoutPanel5.Size = new Size(127, 109);
            tableLayoutPanel5.TabIndex = 2;
            // 
            // btnLoad
            // 
            btnLoad.Dock = DockStyle.Fill;
            btnLoad.Location = new Point(3, 38);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(121, 31);
            btnLoad.TabIndex = 0;
            btnLoad.Text = "Cargar imagen";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // Titulo
            // 
            Titulo.AutoSize = true;
            Titulo.Dock = DockStyle.Fill;
            Titulo.Font = new Font("Verdana", 9.75F);
            Titulo.Location = new Point(3, 0);
            Titulo.Name = "Titulo";
            Titulo.Size = new Size(127, 57);
            Titulo.TabIndex = 3;
            Titulo.Text = "Titulo";
            Titulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Verdana", 9.75F);
            label2.Location = new Point(3, 57);
            label2.Name = "label2";
            label2.Size = new Size(127, 57);
            label2.TabIndex = 4;
            label2.Text = "Autor";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Verdana", 9.75F);
            label3.Location = new Point(3, 114);
            label3.Name = "label3";
            label3.Size = new Size(127, 57);
            label3.TabIndex = 5;
            label3.Text = "Editorial";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Verdana", 9.75F);
            label4.Location = new Point(3, 171);
            label4.Name = "label4";
            label4.Size = new Size(127, 57);
            label4.TabIndex = 6;
            label4.Text = "ISBN";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtTitulo
            // 
            txtTitulo.Dock = DockStyle.Fill;
            txtTitulo.Font = new Font("Verdana", 9.75F);
            txtTitulo.Location = new Point(136, 3);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(267, 23);
            txtTitulo.TabIndex = 7;
            // 
            // txtAutor
            // 
            txtAutor.Dock = DockStyle.Fill;
            txtAutor.Font = new Font("Verdana", 9.75F);
            txtAutor.Location = new Point(136, 60);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(267, 23);
            txtAutor.TabIndex = 8;
            // 
            // txtEditorial
            // 
            txtEditorial.Dock = DockStyle.Fill;
            txtEditorial.Font = new Font("Verdana", 9.75F);
            txtEditorial.Location = new Point(136, 117);
            txtEditorial.Name = "txtEditorial";
            txtEditorial.Size = new Size(267, 23);
            txtEditorial.TabIndex = 9;
            // 
            // txtIsbn
            // 
            txtIsbn.Dock = DockStyle.Fill;
            txtIsbn.Font = new Font("Verdana", 9.75F);
            txtIsbn.Location = new Point(136, 174);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(267, 23);
            txtIsbn.TabIndex = 10;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { pilaTitulo, pilaPortada });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(415, 59);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(406, 386);
            dataGridView1.TabIndex = 3;
            // 
            // pilaTitulo
            // 
            pilaTitulo.HeaderText = "Titulo";
            pilaTitulo.Name = "pilaTitulo";
            // 
            // pilaPortada
            // 
            pilaPortada.HeaderText = "Portada";
            pilaPortada.Name = "pilaPortada";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Pila
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 561);
            Controls.Add(tableLayoutPanel1);
            Name = "Pila";
            Text = "Pila";
            tableLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private PictureBox pictureBox2;
        private Label lblResults;
        private Button button1;
        private Button btnPeek;
        private Button btnPop;
        private Button btnPush;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
        private Button btnSave;
        private PictureBox pictureBox1;
        private OpenFileDialog openFileDialog1;
        private TableLayoutPanel tableLayoutPanel5;
        private Button btnLoad;
        private Label Titulo;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtTitulo;
        private TextBox txtAutor;
        private TextBox txtEditorial;
        private TextBox txtIsbn;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn pilaTitulo;
        private DataGridViewImageColumn pilaPortada;
    }
}