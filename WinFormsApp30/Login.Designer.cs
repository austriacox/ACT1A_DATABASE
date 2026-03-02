namespace WinFormsApp30
{
    partial class Login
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
            txtusername = new TextBox();
            txtpassword = new TextBox();
            btnlogin = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 32);
            label1.Name = "label1";
            label1.Size = new Size(87, 21);
            label1.TabIndex = 0;
            label1.Text = "Username:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(29, 69);
            label2.Name = "label2";
            label2.Size = new Size(83, 21);
            label2.TabIndex = 1;
            label2.Text = "Password:";
            // 
            // txtusername
            // 
            txtusername.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            txtusername.Location = new Point(121, 33);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(218, 29);
            txtusername.TabIndex = 2;
            // 
            // txtpassword
            // 
            txtpassword.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            txtpassword.Location = new Point(121, 69);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(218, 29);
            txtpassword.TabIndex = 3;
            txtpassword.UseSystemPasswordChar = true;
            // 
            // btnlogin
            // 
            btnlogin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnlogin.Location = new Point(121, 104);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(218, 33);
            btnlogin.TabIndex = 4;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(363, 163);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtusername;
        private TextBox txtpassword;
        private Button btnlogin;
    }
}