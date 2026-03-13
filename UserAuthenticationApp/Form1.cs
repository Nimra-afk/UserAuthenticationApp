namespace UserAuthenticationApp
{
    public partial class Form1 : Form
    {
        public static string registeredUsername = "";
        public static string registeredPassword = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm register = new RegisterForm();
            register.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == registeredUsername &&
        txtPassword.Text == registeredPassword)
            {
                MessageBox.Show("Login Successful!");

                DashboardForm dashboard = new DashboardForm(txtUsername.Text);
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }
    }
    }

