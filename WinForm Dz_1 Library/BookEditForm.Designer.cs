namespace WinForm_Dz_1_Library
{
    partial class BookEditForm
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
            label1 = new Label();
            txtTitle = new TextBox();
            label2 = new Label();
            cmbAuthor = new ComboBox();
            label3 = new Label();
            cmbGenre = new ComboBox();
            label4 = new Label();
            rbDiscountYes = new RadioButton();
            rbDiscountNo = new RadioButton();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 0;
            label1.Text = "Название:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(106, 17);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(250, 27);
            txtTitle.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 55);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 2;
            label2.Text = "Автор:";
            // 
            // cmbAuthor
            // 
            cmbAuthor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAuthor.FormattingEnabled = true;
            cmbAuthor.Location = new Point(106, 52);
            cmbAuthor.Name = "cmbAuthor";
            cmbAuthor.Size = new Size(250, 28);
            cmbAuthor.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 90);
            label3.Name = "label3";
            label3.Size = new Size(51, 20);
            label3.TabIndex = 4;
            label3.Text = "Жанр:";
            // 
            // cmbGenre
            // 
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.FormattingEnabled = true;
            cmbGenre.Location = new Point(106, 87);
            cmbGenre.Name = "cmbGenre";
            cmbGenre.Size = new Size(250, 28);
            cmbGenre.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 125);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 6;
            label4.Text = "Скидка:";
            // 
            // rbDiscountYes
            // 
            rbDiscountYes.AutoSize = true;
            rbDiscountYes.Location = new Point(90, 122);
            rbDiscountYes.Name = "rbDiscountYes";
            rbDiscountYes.Size = new Size(59, 24);
            rbDiscountYes.TabIndex = 7;
            rbDiscountYes.Text = "Есть";
            rbDiscountYes.UseVisualStyleBackColor = true;
            // 
            // rbDiscountNo
            // 
            rbDiscountNo.AutoSize = true;
            rbDiscountNo.Checked = true;
            rbDiscountNo.Location = new Point(160, 122);
            rbDiscountNo.Name = "rbDiscountNo";
            rbDiscountNo.Size = new Size(55, 24);
            rbDiscountNo.TabIndex = 8;
            rbDiscountNo.TabStop = true;
            rbDiscountNo.Text = "Нет";
            rbDiscountNo.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.DialogResult = DialogResult.OK;
            btnSave.Location = new Point(150, 170);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 9;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(260, 170);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // BookEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 253);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(rbDiscountNo);
            Controls.Add(rbDiscountYes);
            Controls.Add(label4);
            Controls.Add(cmbGenre);
            Controls.Add(label3);
            Controls.Add(cmbAuthor);
            Controls.Add(label2);
            Controls.Add(txtTitle);
            Controls.Add(label1);
            Name = "BookEditForm";
            Text = "BookEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTitle;
        private Label label2;
        private ComboBox cmbAuthor;
        private Label label3;
        private ComboBox cmbGenre;
        private Label label4;
        private RadioButton rbDiscountYes;
        private RadioButton rbDiscountNo;
        private Button btnSave;
        private Button btnCancel;
    }
}