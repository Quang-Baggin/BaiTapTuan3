namespace BTTuan03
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
            LVsp = new ListView();
            ho = new ColumnHeader();
            ten = new ColumnHeader();
            sdt = new ColumnHeader();
            txtHo = new TextBox();
            txtTen = new TextBox();
            txtSDT = new TextBox();
            btnAdd = new Button();
            btnAlter = new Button();
            btnDelete = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // LVsp
            // 
            LVsp.Columns.AddRange(new ColumnHeader[] { ho, ten, sdt });
            LVsp.GridLines = true;
            LVsp.Location = new Point(46, 62);
            LVsp.Name = "LVsp";
            LVsp.Size = new Size(265, 418);
            LVsp.TabIndex = 0;
            LVsp.UseCompatibleStateImageBehavior = false;
            LVsp.View = View.Details;
            LVsp.SelectedIndexChanged += LVsp_SelectedIndexChanged;
            // 
            // ho
            // 
            ho.Text = "Last name";
            ho.Width = 100;
            // 
            // ten
            // 
            ten.Text = "Full Name";
            ten.Width = 100;
            // 
            // sdt
            // 
            sdt.Text = "Phone";
            sdt.Width = 100;
            // 
            // txtHo
            // 
            txtHo.Location = new Point(550, 99);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(288, 31);
            txtHo.TabIndex = 1;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(550, 204);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(288, 31);
            txtTen.TabIndex = 2;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(550, 319);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(288, 31);
            txtSDT.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(391, 445);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnAlter
            // 
            btnAlter.Location = new Point(588, 445);
            btnAlter.Name = "btnAlter";
            btnAlter.Size = new Size(112, 34);
            btnAlter.TabIndex = 5;
            btnAlter.Text = "Sửa";
            btnAlter.UseVisualStyleBackColor = true;
            btnAlter.Click += btnAlter_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(748, 446);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(407, 105);
            label1.Name = "label1";
            label1.Size = new Size(96, 25);
            label1.TabIndex = 7;
            label1.Text = "Last name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(407, 207);
            label2.Name = "label2";
            label2.Size = new Size(68, 25);
            label2.TabIndex = 8;
            label2.Text = "Name: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(407, 325);
            label3.Name = "label3";
            label3.Size = new Size(71, 25);
            label3.TabIndex = 9;
            label3.Text = "Phone: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(872, 584);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDelete);
            Controls.Add(btnAlter);
            Controls.Add(btnAdd);
            Controls.Add(txtSDT);
            Controls.Add(txtTen);
            Controls.Add(txtHo);
            Controls.Add(LVsp);
            Name = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView LVsp;
        private ColumnHeader ho;
        private ColumnHeader ten;
        private ColumnHeader sdt;
        private TextBox txtHo;
        private TextBox txtTen;
        private TextBox txtSDT;
        private Button btnAdd;
        private Button btnAlter;
        private Button btnDelete;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
