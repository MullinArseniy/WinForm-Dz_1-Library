namespace WinForm_Dz_1_Library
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
            menuStrip1 = new MenuStrip();
            добавитьToolStripMenuItem = new ToolStripMenuItem();
            изменитьToolStripMenuItem = new ToolStripMenuItem();
            удалитьToolStripMenuItem = new ToolStripMenuItem();
            выйтиToolStripMenuItem = new ToolStripMenuItem();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            cmbGenreFilter = new ComboBox();
            label2 = new Label();
            cmbAuthorFilter = new ComboBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            rbDiscountNo = new RadioButton();
            rbDiscountYes = new RadioButton();
            label6 = new Label();
            txtGenre = new TextBox();
            label5 = new Label();
            txtAuthor = new TextBox();
            label4 = new Label();
            txtTitle = new TextBox();
            label3 = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { добавитьToolStripMenuItem, изменитьToolStripMenuItem, удалитьToolStripMenuItem, выйтиToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // добавитьToolStripMenuItem
            // 
            добавитьToolStripMenuItem.Name = "добавитьToolStripMenuItem";
            добавитьToolStripMenuItem.Size = new Size(90, 24);
            добавитьToolStripMenuItem.Text = "Добавить";
            // 
            // изменитьToolStripMenuItem
            // 
            изменитьToolStripMenuItem.Name = "изменитьToolStripMenuItem";
            изменитьToolStripMenuItem.Size = new Size(92, 24);
            изменитьToolStripMenuItem.Text = "Изменить";
            // 
            // удалитьToolStripMenuItem
            // 
            удалитьToolStripMenuItem.Name = "удалитьToolStripMenuItem";
            удалитьToolStripMenuItem.Size = new Size(79, 24);
            удалитьToolStripMenuItem.Text = "Удалить";
            // 
            // выйтиToolStripMenuItem
            // 
            выйтиToolStripMenuItem.Name = "выйтиToolStripMenuItem";
            выйтиToolStripMenuItem.Size = new Size(67, 24);
            выйтиToolStripMenuItem.Text = "Выйти";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Top;
            dataGridView1.Location = new Point(0, 28);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(800, 300);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbGenreFilter);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cmbAuthorFilter);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 328);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(800, 133);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Фильтры";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // cmbGenreFilter
            // 
            cmbGenreFilter.FormattingEnabled = true;
            cmbGenreFilter.Location = new Point(350, 22);
            cmbGenreFilter.Name = "cmbGenreFilter";
            cmbGenreFilter.Size = new Size(151, 28);
            cmbGenreFilter.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(300, 25);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 2;
            label2.Text = "Жанр:";
            // 
            // cmbAuthorFilter
            // 
            cmbAuthorFilter.FormattingEnabled = true;
            cmbAuthorFilter.Location = new Point(60, 22);
            cmbAuthorFilter.Name = "cmbAuthorFilter";
            cmbAuthorFilter.Size = new Size(151, 28);
            cmbAuthorFilter.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 25);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 0;
            label1.Text = "Автор";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbDiscountNo);
            groupBox2.Controls.Add(rbDiscountYes);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtGenre);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(txtAuthor);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtTitle);
            groupBox2.Controls.Add(label3);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 461);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(800, 0);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Информация о выбранной книге";
            // 
            // rbDiscountNo
            // 
            rbDiscountNo.AutoSize = true;
            rbDiscountNo.Checked = true;
            rbDiscountNo.Enabled = false;
            rbDiscountNo.Location = new Point(520, 23);
            rbDiscountNo.Name = "rbDiscountNo";
            rbDiscountNo.Size = new Size(55, 24);
            rbDiscountNo.TabIndex = 8;
            rbDiscountNo.TabStop = true;
            rbDiscountNo.Text = "Нет";
            rbDiscountNo.UseVisualStyleBackColor = true;
            // 
            // rbDiscountYes
            // 
            rbDiscountYes.AutoSize = true;
            rbDiscountYes.Enabled = false;
            rbDiscountYes.Location = new Point(460, 23);
            rbDiscountYes.Name = "rbDiscountYes";
            rbDiscountYes.Size = new Size(59, 24);
            rbDiscountYes.TabIndex = 7;
            rbDiscountYes.Text = "Есть";
            rbDiscountYes.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(400, 25);
            label6.Name = "label6";
            label6.Size = new Size(57, 20);
            label6.TabIndex = 6;
            label6.Text = "Скидка";
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(93, 82);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(300, 27);
            txtGenre.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 85);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 4;
            label5.Text = "Жанр";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(93, 52);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.ReadOnly = true;
            txtAuthor.Size = new Size(300, 27);
            txtAuthor.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 55);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 2;
            label4.Text = "Автор:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(93, 22);
            txtTitle.Name = "txtTitle";
            txtTitle.ReadOnly = true;
            txtTitle.Size = new Size(300, 27);
            txtTitle.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 25);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 0;
            label3.Text = "Название";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem добавитьToolStripMenuItem;
        private ToolStripMenuItem изменитьToolStripMenuItem;
        private ToolStripMenuItem удалитьToolStripMenuItem;
        private ToolStripMenuItem выйтиToolStripMenuItem;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Label label1;
        private ComboBox cmbGenreFilter;
        private Label label2;
        private ComboBox cmbAuthorFilter;
        private GroupBox groupBox2;
        private TextBox txtTitle;
        private Label label3;
        private TextBox txtAuthor;
        private Label label4;
        private RadioButton rbDiscountYes;
        private Label label6;
        private TextBox txtGenre;
        private Label label5;
        private RadioButton rbDiscountNo;
    }
}
