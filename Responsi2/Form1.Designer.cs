namespace Responsi2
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
            label2 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            tbNamaDev = new TextBox();
            tbProyek = new TextBox();
            tbFitur = new TextBox();
            tbBug = new TextBox();
            rbFreelance = new RadioButton();
            rbFullTime = new RadioButton();
            dataGridView1 = new DataGridView();
            btnInsert = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(320, 21);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "[App Title]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(259, 46);
            label2.Name = "label2";
            label2.Size = new Size(197, 15);
            label2.TabIndex = 1;
            label2.Text = "Developer Team Performace Tracker";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(41, 21);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(108, 23);
            textBox1.TabIndex = 2;
            textBox1.Text = "LOGO";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 79);
            label3.Name = "label3";
            label3.Size = new Size(101, 15);
            label3.TabIndex = 3;
            label3.Text = "DATA DEVELOPER";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 104);
            label4.Name = "label4";
            label4.Size = new Size(101, 15);
            label4.TabIndex = 4;
            label4.Text = "Nama Developer: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 129);
            label5.Name = "label5";
            label5.Size = new Size(75, 15);
            label5.TabIndex = 5;
            label5.Text = "Pilih Proyek: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 157);
            label6.Name = "label6";
            label6.Size = new Size(89, 15);
            label6.TabIndex = 6;
            label6.Text = "Status Kontrak: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(41, 186);
            label7.Name = "label7";
            label7.Size = new Size(83, 15);
            label7.TabIndex = 7;
            label7.Text = "DATA KINERJA";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(41, 212);
            label8.Name = "label8";
            label8.Size = new Size(72, 15);
            label8.TabIndex = 8;
            label8.Text = "Fitur Selesai:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(41, 239);
            label9.Name = "label9";
            label9.Size = new Size(72, 15);
            label9.TabIndex = 9;
            label9.Text = "Jumlah Bug:";
            // 
            // tbNamaDev
            // 
            tbNamaDev.Location = new Point(148, 101);
            tbNamaDev.Name = "tbNamaDev";
            tbNamaDev.Size = new Size(185, 23);
            tbNamaDev.TabIndex = 10;
            // 
            // tbProyek
            // 
            tbProyek.Location = new Point(148, 126);
            tbProyek.Name = "tbProyek";
            tbProyek.Size = new Size(185, 23);
            tbProyek.TabIndex = 11;
            // 
            // tbFitur
            // 
            tbFitur.Location = new Point(148, 209);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(185, 23);
            tbFitur.TabIndex = 12;
            // 
            // tbBug
            // 
            tbBug.Location = new Point(148, 236);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(185, 23);
            tbBug.TabIndex = 13;
            // 
            // rbFreelance
            // 
            rbFreelance.AutoSize = true;
            rbFreelance.Location = new Point(148, 153);
            rbFreelance.Name = "rbFreelance";
            rbFreelance.Size = new Size(75, 19);
            rbFreelance.TabIndex = 14;
            rbFreelance.TabStop = true;
            rbFreelance.Text = "Freelance";
            rbFreelance.UseVisualStyleBackColor = true;
            // 
            // rbFullTime
            // 
            rbFullTime.AutoSize = true;
            rbFullTime.Location = new Point(239, 153);
            rbFullTime.Name = "rbFullTime";
            rbFullTime.Size = new Size(74, 19);
            rbFullTime.TabIndex = 15;
            rbFullTime.TabStop = true;
            rbFullTime.Text = "Full Time";
            rbFullTime.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(24, 293);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(630, 150);
            dataGridView1.TabIndex = 16;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(478, 85);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(156, 39);
            btnInsert.TabIndex = 17;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(478, 209);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(156, 39);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(478, 145);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(156, 39);
            btnUpdate.TabIndex = 19;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(339, 212);
            label10.Name = "label10";
            label10.Size = new Size(135, 15);
            label10.TabIndex = 20;
            label10.Text = "(Jumlah fitur dikerjakan)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(339, 239);
            label11.Name = "label11";
            label11.Size = new Size(137, 15);
            label11.TabIndex = 21;
            label11.Text = "(Jumlah bug ditemukan)";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(41, 275);
            label12.Name = "label12";
            label12.Size = new Size(138, 15);
            label12.TabIndex = 22;
            label12.Text = "DAFTAR PERFORMA TIM";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(675, 465);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnInsert);
            Controls.Add(dataGridView1);
            Controls.Add(rbFullTime);
            Controls.Add(rbFreelance);
            Controls.Add(tbBug);
            Controls.Add(tbFitur);
            Controls.Add(tbProyek);
            Controls.Add(tbNamaDev);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += tbProyek_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox tbNamaDev;
        private TextBox tbProyek;
        private TextBox tbFitur;
        private TextBox tbBug;
        private RadioButton rbFreelance;
        private RadioButton rbFullTime;
        private DataGridView dataGridView1;
        private Button btnInsert;
        private Button btnDelete;
        private Button btnUpdate;
        private Label label10;
        private Label label11;
        private Label label12;
    }
}
