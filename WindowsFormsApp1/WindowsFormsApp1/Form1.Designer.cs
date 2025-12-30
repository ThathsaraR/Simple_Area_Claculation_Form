namespace WindowsFormsApp1
{
    partial class Form1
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
            this.lbl_heig = new System.Windows.Forms.Label();
            this.lbl_wid = new System.Windows.Forms.Label();
            this.lbl_area = new System.Windows.Forms.Label();
            this.btn_cal = new System.Windows.Forms.Button();
            this.btn_reset = new System.Windows.Forms.Button();
            this.txt_heig = new System.Windows.Forms.TextBox();
            this.txt_wid = new System.Windows.Forms.TextBox();
            this.txt_area = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_heig
            // 
            this.lbl_heig.AutoSize = true;
            this.lbl_heig.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_heig.Location = new System.Drawing.Point(77, 71);
            this.lbl_heig.Name = "lbl_heig";
            this.lbl_heig.Size = new System.Drawing.Size(50, 18);
            this.lbl_heig.TabIndex = 0;
            this.lbl_heig.Text = "Height";
            // 
            // lbl_wid
            // 
            this.lbl_wid.AutoSize = true;
            this.lbl_wid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_wid.Location = new System.Drawing.Point(80, 126);
            this.lbl_wid.Name = "lbl_wid";
            this.lbl_wid.Size = new System.Drawing.Size(46, 18);
            this.lbl_wid.TabIndex = 1;
            this.lbl_wid.Text = "Width";
            // 
            // lbl_area
            // 
            this.lbl_area.AutoSize = true;
            this.lbl_area.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_area.Location = new System.Drawing.Point(83, 305);
            this.lbl_area.Name = "lbl_area";
            this.lbl_area.Size = new System.Drawing.Size(38, 18);
            this.lbl_area.TabIndex = 2;
            this.lbl_area.Text = "Area";
            // 
            // btn_cal
            // 
            this.btn_cal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cal.Location = new System.Drawing.Point(132, 217);
            this.btn_cal.Name = "btn_cal";
            this.btn_cal.Size = new System.Drawing.Size(99, 30);
            this.btn_cal.TabIndex = 3;
            this.btn_cal.Text = "Calculate";
            this.btn_cal.UseVisualStyleBackColor = true;
            this.btn_cal.Click += new System.EventHandler(this.btn_cal_Click);
            // 
            // btn_reset
            // 
            this.btn_reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_reset.Location = new System.Drawing.Point(260, 217);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(85, 30);
            this.btn_reset.TabIndex = 4;
            this.btn_reset.Text = "Reset";
            this.btn_reset.UseVisualStyleBackColor = true;
            this.btn_reset.Click += new System.EventHandler(this.lbl_reset_Click);
            // 
            // txt_heig
            // 
            this.txt_heig.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_heig.Location = new System.Drawing.Point(185, 64);
            this.txt_heig.Name = "txt_heig";
            this.txt_heig.Size = new System.Drawing.Size(213, 24);
            this.txt_heig.TabIndex = 5;
            // 
            // txt_wid
            // 
            this.txt_wid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_wid.Location = new System.Drawing.Point(185, 119);
            this.txt_wid.Name = "txt_wid";
            this.txt_wid.Size = new System.Drawing.Size(213, 24);
            this.txt_wid.TabIndex = 6;
            // 
            // txt_area
            // 
            this.txt_area.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_area.Location = new System.Drawing.Point(185, 305);
            this.txt_area.Name = "txt_area";
            this.txt_area.Size = new System.Drawing.Size(213, 24);
            this.txt_area.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(404, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(25, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "cm";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(404, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(25, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "cm";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(404, 310);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "cm2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_area);
            this.Controls.Add(this.txt_wid);
            this.Controls.Add(this.txt_heig);
            this.Controls.Add(this.btn_reset);
            this.Controls.Add(this.btn_cal);
            this.Controls.Add(this.lbl_area);
            this.Controls.Add(this.lbl_wid);
            this.Controls.Add(this.lbl_heig);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_heig;
        private System.Windows.Forms.Label lbl_wid;
        private System.Windows.Forms.Label lbl_area;
        private System.Windows.Forms.Button btn_cal;
        private System.Windows.Forms.Button btn_reset;
        private System.Windows.Forms.TextBox txt_heig;
        private System.Windows.Forms.TextBox txt_wid;
        private System.Windows.Forms.TextBox txt_area;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

