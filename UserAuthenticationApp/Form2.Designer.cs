namespace UserAuthenticationApp
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNewUsername = new TextBox();
            txtNewPassword = new TextBox();
            btnCreate = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(276, 85);
            label1.Name = "label1";
            label1.Size = new Size(196, 44);
            label1.TabIndex = 1;
            label1.Text = "REGISTER";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(144, 176);
            label2.Name = "label2";
            label2.Size = new Size(137, 27);
            label2.TabIndex = 2;
            label2.Text = "Username:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(142, 246);
            label3.Name = "label3";
            label3.Size = new Size(139, 27);
            label3.TabIndex = 3;
            label3.Text = "PASSWORD:";
            // 
            // txtNewUsername
            // 
            txtNewUsername.BackColor = Color.LightPink;
            txtNewUsername.Location = new Point(298, 170);
            txtNewUsername.Multiline = true;
            txtNewUsername.Name = "txtNewUsername";
            txtNewUsername.Size = new Size(191, 33);
            txtNewUsername.TabIndex = 4;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = Color.LightPink;
            txtNewPassword.Location = new Point(298, 240);
            txtNewPassword.Multiline = true;
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(191, 33);
            txtNewPassword.TabIndex = 5;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.LightPink;
            btnCreate.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreate.Location = new Point(298, 348);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(191, 46);
            btnCreate.TabIndex = 7;
            btnCreate.Text = "Register";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(335, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(82, 70);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumVioletRed;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(btnCreate);
            Controls.Add(txtNewPassword);
            Controls.Add(txtNewUsername);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.White;
            Name = "RegisterForm";
            Text = "Register";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNewUsername;
        private TextBox txtNewPassword;
        private Button btnCreate;
        private PictureBox pictureBox1;
    }
}