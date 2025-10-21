using Common;
using WillyWindowApp.Dataaccess;

namespace WillyWindowApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void btLogin_Click(object sender, EventArgs e)
        {
            String userId = this.UserID.Text;
            String password = this.Password.Text;

            if(string.IsNullOrEmpty(userId))
            {
                MessageBox.Show("UserID is empty");
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password is empty");
                return;
            }

            //validate userId and password
            bool validLogin = LoginDAO.validateLogin(userId, password);
            if (validLogin == true)
            {
                Global.UserID = userId;
                MessageBox.Show("Valid Login");
                //close login window and open banking menu
                this.Close();
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Invalid Login");
            }
            //Open Bank Main Window and close current login window
         


            
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
