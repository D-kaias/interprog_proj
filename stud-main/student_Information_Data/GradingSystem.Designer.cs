namespace student_Information_Data
{
    partial class GradingSystem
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtName = new TextBox();
            txtSub1 = new TextBox();
            txtSub2 = new TextBox();
            txtSub3 = new TextBox();
            txtAve = new TextBox();
            txtRemarks = new TextBox();
            btnCompute = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 46);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Student Name :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(86, 100);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 1;
            label2.Text = "Subject 1:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(86, 138);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 2;
            label3.Text = "Subject 2:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(86, 176);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 3;
            label4.Text = "Subject 3:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(86, 214);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 4;
            label5.Text = "Average :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(86, 255);
            label6.Name = "label6";
            label6.Size = new Size(58, 15);
            label6.TabIndex = 5;
            label6.Text = "Remarks :";
            // 
            // txtName
            // 
            txtName.Location = new Point(220, 43);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 6;
            // 
            // txtSub1
            // 
            txtSub1.Location = new Point(220, 92);
            txtSub1.Name = "txtSub1";
            txtSub1.Size = new Size(100, 23);
            txtSub1.TabIndex = 7;
            // 
            // txtSub2
            // 
            txtSub2.Location = new Point(220, 135);
            txtSub2.Name = "txtSub2";
            txtSub2.Size = new Size(100, 23);
            txtSub2.TabIndex = 8;
            // 
            // txtSub3
            // 
            txtSub3.Location = new Point(220, 173);
            txtSub3.Name = "txtSub3";
            txtSub3.Size = new Size(100, 23);
            txtSub3.TabIndex = 9;
            // 
            // txtAve
            // 
            txtAve.Location = new Point(220, 211);
            txtAve.Name = "txtAve";
            txtAve.ReadOnly = true;
            txtAve.Size = new Size(100, 23);
            txtAve.TabIndex = 10;
            // 
            // txtRemarks
            // 
            txtRemarks.Location = new Point(220, 255);
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ReadOnly = true;
            txtRemarks.Size = new Size(100, 23);
            txtRemarks.TabIndex = 11;
            // 
            // btnCompute
            // 
            btnCompute.Location = new Point(104, 320);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(75, 23);
            btnCompute.TabIndex = 12;
            btnCompute.Text = "Compute";
            btnCompute.UseVisualStyleBackColor = true;
            btnCompute.Click += btnCompute_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(245, 320);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 13;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // GradingSystem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnCompute);
            Controls.Add(txtRemarks);
            Controls.Add(txtAve);
            Controls.Add(txtSub3);
            Controls.Add(txtSub2);
            Controls.Add(txtSub1);
            Controls.Add(txtName);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "GradingSystem";
            Text = "GradingSystem";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtName;
        private TextBox txtSub1;
        private TextBox txtSub2;
        private TextBox txtSub3;
        private TextBox txtAve;
        private TextBox txtRemarks;
        private Button btnCompute;
        private Button btnBack;
    }
}