namespace lab_03_mdi_NguyenChiCong
{
    partial class Quản_lí_khóa_học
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
            lblsotinchi = new Label();
            lblmakhoahoc = new Label();
            lbltenkhoahoc = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            numericUpDown1 = new NumericUpDown();
            btnThem = new Button();
            lbldskhoahoc = new Label();
            listBox1 = new ListBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // lblsotinchi
            // 
            lblsotinchi.AutoSize = true;
            lblsotinchi.Location = new Point(82, 199);
            lblsotinchi.Name = "lblsotinchi";
            lblsotinchi.Size = new Size(70, 15);
            lblsotinchi.TabIndex = 0;
            lblsotinchi.Text = "SỐ TÍN CHỈ:";
            lblsotinchi.Click += label1_Click;
            // 
            // lblmakhoahoc
            // 
            lblmakhoahoc.AutoSize = true;
            lblmakhoahoc.Location = new Point(82, 58);
            lblmakhoahoc.Name = "lblmakhoahoc";
            lblmakhoahoc.Size = new Size(94, 15);
            lblmakhoahoc.TabIndex = 0;
            lblmakhoahoc.Text = "MÃ KHÓA HỌC:";
            // 
            // lbltenkhoahoc
            // 
            lbltenkhoahoc.AutoSize = true;
            lbltenkhoahoc.Location = new Point(82, 129);
            lbltenkhoahoc.Name = "lbltenkhoahoc";
            lbltenkhoahoc.Size = new Size(97, 15);
            lbltenkhoahoc.TabIndex = 0;
            lbltenkhoahoc.Text = "TÊN KHÓA HỌC:";
            lbltenkhoahoc.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(211, 59);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(221, 23);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(211, 129);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(293, 23);
            textBox2.TabIndex = 1;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(181, 191);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 2;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Lime;
            btnThem.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThem.ForeColor = SystemColors.ButtonFace;
            btnThem.Location = new Point(346, 186);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(122, 41);
            btnThem.TabIndex = 3;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // lbldskhoahoc
            // 
            lbldskhoahoc.AutoSize = true;
            lbldskhoahoc.Location = new Point(82, 287);
            lbldskhoahoc.Name = "lbldskhoahoc";
            lbldskhoahoc.Size = new Size(140, 15);
            lbldskhoahoc.TabIndex = 4;
            lbldskhoahoc.Text = "DANH SÁCH KHÓA HỌC";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(95, 330);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(555, 154);
            listBox1.TabIndex = 5;
            // 
            // Quản_lí_khóa_học
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 506);
            Controls.Add(listBox1);
            Controls.Add(lbldskhoahoc);
            Controls.Add(btnThem);
            Controls.Add(numericUpDown1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblmakhoahoc);
            Controls.Add(lbltenkhoahoc);
            Controls.Add(lblsotinchi);
            Name = "Quản_lí_khóa_học";
            Text = "Quản_lí_khóa_học";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void label1_Click(object sender, EventArgs e) => throw new NotImplementedException();

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private NumericUpDown numericUpDown1;
        private Button btnThem;
        private Button button1;
        private Label lbldskhoahoc;
        private ListBox listBox1;
        private Label lblsotinchi;
        private Label lblmakhoahoc;
        private Label lbltenkhoahoc;
    }
}