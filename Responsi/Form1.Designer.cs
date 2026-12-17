namespace Responsi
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
            txtNama = new TextBox();
            txtFitur = new TextBox();
            txtBug = new TextBox();
            cbProyek = new ComboBox();
            cbStatus = new ComboBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvDeveloper = new DataGridView();
            lblSelected = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvDeveloper).BeginInit();
            SuspendLayout();
            // 
            // txtNama
            // 
            txtNama.Location = new Point(166, 81);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(100, 23);
            txtNama.TabIndex = 0;
            // 
            // txtFitur
            // 
            txtFitur.Location = new Point(166, 196);
            txtFitur.Name = "txtFitur";
            txtFitur.Size = new Size(100, 23);
            txtFitur.TabIndex = 1;
            // 
            // txtBug
            // 
            txtBug.Location = new Point(166, 225);
            txtBug.Name = "txtBug";
            txtBug.Size = new Size(100, 23);
            txtBug.TabIndex = 2;
            // 
            // cbProyek
            // 
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(166, 110);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(121, 23);
            cbProyek.TabIndex = 3;
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(166, 139);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(121, 23);
            cbStatus.TabIndex = 4;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(36, 265);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(75, 23);
            btnInsert.TabIndex = 5;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(368, 265);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(695, 265);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvDeveloper
            // 
            dgvDeveloper.AllowUserToAddRows = false;
            dgvDeveloper.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeveloper.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeveloper.Location = new Point(27, 310);
            dgvDeveloper.Name = "dgvDeveloper";
            dgvDeveloper.ReadOnly = true;
            dgvDeveloper.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeveloper.Size = new Size(743, 128);
            dgvDeveloper.TabIndex = 8;
            dgvDeveloper.CellClick += dgvDeveloper_CellClick;
            // 
            // lblSelected
            // 
            lblSelected.AutoSize = true;
            lblSelected.Location = new Point(377, 9);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(56, 15);
            lblSelected.TabIndex = 9;
            lblSelected.Text = "Centsible";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(307, 24);
            label2.Name = "label2";
            label2.Size = new Size(202, 15);
            label2.TabIndex = 10;
            label2.Text = "Developer Team Performance Tracker";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 57);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 84);
            label4.Name = "label4";
            label4.Size = new Size(95, 15);
            label4.TabIndex = 12;
            label4.Text = "Nama Developer";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 113);
            label5.Name = "label5";
            label5.Size = new Size(69, 15);
            label5.TabIndex = 13;
            label5.Text = "Pilih Proyek";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(36, 142);
            label6.Name = "label6";
            label6.Size = new Size(83, 15);
            label6.TabIndex = 14;
            label6.Text = "Status Kontrak";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(36, 199);
            label7.Name = "label7";
            label7.Size = new Size(69, 15);
            label7.TabIndex = 15;
            label7.Text = "Fitur Selesai";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(36, 228);
            label8.Name = "label8";
            label8.Size = new Size(69, 15);
            label8.TabIndex = 16;
            label8.Text = "Jumlah Bug";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(36, 175);
            label9.Name = "label9";
            label9.Size = new Size(0, 15);
            label9.TabIndex = 17;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(272, 199);
            label10.Name = "label10";
            label10.Size = new Size(164, 15);
            label10.TabIndex = 18;
            label10.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(272, 228);
            label11.Name = "label11";
            label11.Size = new Size(163, 15);
            label11.TabIndex = 19;
            label11.Text = "(Jumlah bug yang dikerjakan)";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(36, 292);
            label12.Name = "label12";
            label12.Size = new Size(0, 15);
            label12.TabIndex = 20;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(27, 57);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(743, 110);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "DATA DEVELOPER";
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(27, 173);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(743, 86);
            groupBox2.TabIndex = 22;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATA KINERJA";
            // 
            // groupBox3
            // 
            groupBox3.Location = new Point(27, 294);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(743, 144);
            groupBox3.TabIndex = 23;
            groupBox3.TabStop = false;
            groupBox3.Text = "DATA PERFORMA TIM";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cbStatus);
            Controls.Add(cbProyek);
            Controls.Add(txtNama);
            Controls.Add(groupBox1);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblSelected);
            Controls.Add(dgvDeveloper);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(txtBug);
            Controls.Add(txtFitur);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDeveloper).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNama;
        private TextBox txtFitur;
        private TextBox txtBug;
        private ComboBox cbProyek;
        private ComboBox cbStatus;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvDeveloper;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label lblSelected;
    }
}
