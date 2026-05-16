namespace DemoPrimer_KL
{
    partial class LoginForm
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
            loginbutton = new Button();
            login = new TextBox();
            pswd = new TextBox();
            loginbox = new Label();
            passwordbox = new Label();
            SuspendLayout();
            // 
            // loginbutton
            // 
            loginbutton.Location = new Point(188, 326);
            loginbutton.Name = "loginbutton";
            loginbutton.Size = new Size(129, 54);
            loginbutton.TabIndex = 0;
            loginbutton.Text = "login";
            loginbutton.UseVisualStyleBackColor = true;
            loginbutton.Click += loginbutton_Click;
            // 
            // login
            // 
            login.Location = new Point(139, 178);
            login.Name = "login";
            login.Size = new Size(246, 23);
            login.TabIndex = 1;
            // 
            // pswd
            // 
            pswd.Location = new Point(139, 236);
            pswd.Name = "pswd";
            pswd.Size = new Size(246, 23);
            pswd.TabIndex = 2;
            // 
            // loginbox
            // 
            loginbox.AutoSize = true;
            loginbox.Location = new Point(83, 181);
            loginbox.Name = "loginbox";
            loginbox.Size = new Size(34, 15);
            loginbox.TabIndex = 3;
            loginbox.Text = "login";
            // 
            // passwordbox
            // 
            passwordbox.AutoSize = true;
            passwordbox.Location = new Point(60, 239);
            passwordbox.Name = "passwordbox";
            passwordbox.Size = new Size(57, 15);
            passwordbox.TabIndex = 4;
            passwordbox.Text = "password";
            passwordbox.Click += passwordbox_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(528, 450);
            Controls.Add(passwordbox);
            Controls.Add(loginbox);
            Controls.Add(pswd);
            Controls.Add(login);
            Controls.Add(loginbutton);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginbutton;
        private TextBox login;
        private TextBox pswd;
        private Label loginbox;
        private Label passwordbox;
    }
}
