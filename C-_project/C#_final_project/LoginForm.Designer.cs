namespace C__final_project
{
    partial class LoginForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblStorage = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.pnlSamples = new C__final_project.CardPanel();
            this.lblSamples = new System.Windows.Forms.Label();
            this.btnSample1 = new System.Windows.Forms.Button();
            this.btnSample2 = new System.Windows.Forms.Button();
            this.btnSample3 = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlSamples.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblStorage);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(440, 46);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(160, 8);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeader.Size = new System.Drawing.Size(265, 30);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "تسجيل الدخول - منظومة CRM";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStorage
            // 
            this.lblStorage.BackColor = System.Drawing.Color.FromArgb(6, 78, 59);
            this.lblStorage.ForeColor = System.Drawing.Color.FromArgb(110, 231, 183);
            this.lblStorage.Location = new System.Drawing.Point(15, 11);
            this.lblStorage.Name = "lblStorage";
            this.lblStorage.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStorage.Size = new System.Drawing.Size(110, 24);
            this.lblStorage.TabIndex = 1;
            this.lblStorage.Text = "ربط ملفات TXT";
            this.lblStorage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(30, 66);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTitle.Size = new System.Drawing.Size(380, 38);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "بوابة دخول الموظفين";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHint
            // 
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHint.Location = new System.Drawing.Point(30, 106);
            this.lblHint.Name = "lblHint";
            this.lblHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHint.Size = new System.Drawing.Size(380, 24);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "أدخل اسم الموظف والرقم الوظيفي للتحقق من ملف employees.txt";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(30, 146);
            this.lblName.Name = "lblName";
            this.lblName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblName.Size = new System.Drawing.Size(380, 22);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "اسم الموظف (Employee Name)";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.txtName.Location = new System.Drawing.Point(30, 170);
            this.txtName.Name = "txtName";
            this.txtName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtName.Size = new System.Drawing.Size(380, 27);
            this.txtName.TabIndex = 0;
            // 
            // lblId
            // 
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblId.Location = new System.Drawing.Point(30, 210);
            this.lblId.Name = "lblId";
            this.lblId.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblId.Size = new System.Drawing.Size(380, 22);
            this.lblId.TabIndex = 5;
            this.lblId.Text = "الرقم الوظيفي (Employee ID)";
            this.lblId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtId
            // 
            this.txtId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.txtId.Location = new System.Drawing.Point(30, 234);
            this.txtId.Name = "txtId";
            this.txtId.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtId.Size = new System.Drawing.Size(380, 27);
            this.txtId.TabIndex = 1;
            // 
            // pnlSamples
            // 
            this.pnlSamples.Controls.Add(this.lblSamples);
            this.pnlSamples.Controls.Add(this.btnSample1);
            this.pnlSamples.Controls.Add(this.btnSample2);
            this.pnlSamples.Controls.Add(this.btnSample3);
            this.pnlSamples.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlSamples.Location = new System.Drawing.Point(30, 280);
            this.pnlSamples.Name = "pnlSamples";
            this.pnlSamples.Size = new System.Drawing.Size(380, 76);
            this.pnlSamples.TabIndex = 7;
            // 
            // lblSamples
            // 
            this.lblSamples.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSamples.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSamples.Location = new System.Drawing.Point(10, 6);
            this.lblSamples.Name = "lblSamples";
            this.lblSamples.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSamples.Size = new System.Drawing.Size(360, 22);
            this.lblSamples.TabIndex = 0;
            this.lblSamples.Text = "بيانات تجريبية من ملف الموظفين:";
            this.lblSamples.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSample1
            // 
            this.btnSample1.FlatAppearance.BorderSize = 0;
            this.btnSample1.BackColor = System.Drawing.Color.White;
            this.btnSample1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSample1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSample1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSample1.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnSample1.Location = new System.Drawing.Point(254, 34);
            this.btnSample1.Name = "btnSample1";
            this.btnSample1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSample1.Size = new System.Drawing.Size(116, 30);
            this.btnSample1.TabIndex = 1;
            this.btnSample1.Text = "";
            this.btnSample1.UseVisualStyleBackColor = false;
            this.btnSample1.Click += new System.EventHandler(this.btnSample_Click);
            // 
            // btnSample2
            // 
            this.btnSample2.FlatAppearance.BorderSize = 0;
            this.btnSample2.BackColor = System.Drawing.Color.White;
            this.btnSample2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSample2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSample2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSample2.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnSample2.Location = new System.Drawing.Point(132, 34);
            this.btnSample2.Name = "btnSample2";
            this.btnSample2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSample2.Size = new System.Drawing.Size(116, 30);
            this.btnSample2.TabIndex = 2;
            this.btnSample2.Text = "";
            this.btnSample2.UseVisualStyleBackColor = false;
            this.btnSample2.Click += new System.EventHandler(this.btnSample_Click);
            // 
            // btnSample3
            // 
            this.btnSample3.FlatAppearance.BorderSize = 0;
            this.btnSample3.BackColor = System.Drawing.Color.White;
            this.btnSample3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSample3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSample3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSample3.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnSample3.Location = new System.Drawing.Point(10, 34);
            this.btnSample3.Name = "btnSample3";
            this.btnSample3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSample3.Size = new System.Drawing.Size(116, 30);
            this.btnSample3.TabIndex = 3;
            this.btnSample3.Text = "";
            this.btnSample3.UseVisualStyleBackColor = false;
            this.btnSample3.Click += new System.EventHandler(this.btnSample_Click);
            // 
            // lblError
            // 
            this.lblError.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.lblError.Location = new System.Drawing.Point(30, 366);
            this.lblError.Name = "lblError";
            this.lblError.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblError.Size = new System.Drawing.Size(380, 30);
            this.lblError.TabIndex = 8;
            this.lblError.Text = "اسم الموظف أو الرقم الوظيفي غير مطابق للسجل!";
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblError.Visible = false;
            // 
            // btnLogin
            // 
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(30, 406);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnLogin.Size = new System.Drawing.Size(380, 42);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "دخول إلى منظومة CRM";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // LoginForm
            // 
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.pnlSamples);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnLogin);
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(440, 470);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تسجيل الدخول - منظومة CRM";
            this.pnlSamples.ResumeLayout(false);
            this.pnlSamples.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblStorage;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private C__final_project.CardPanel pnlSamples;
        private System.Windows.Forms.Label lblSamples;
        private System.Windows.Forms.Button btnSample1;
        private System.Windows.Forms.Button btnSample2;
        private System.Windows.Forms.Button btnSample3;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
    }
}
