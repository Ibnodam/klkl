namespace DemoPrimer_KL
{
    public partial class LoginForm : Form
    {
        DemkatestklContext loginklass = new DemkatestklContext();
        MainForm mainform = new MainForm();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void passwordbox_Click(object sender, EventArgs e)
        {

        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            if (loginklass.Logins.FirstOrDefault(l => l.Login1 == login.Text && l.Password == pswd.Text) != null)
            {
                mainform.Show();
            }
        }
    }
}
