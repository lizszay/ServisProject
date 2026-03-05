using ServisProject.Models;

namespace ServisProject
{
    public partial class FormLogin : Form
    {
        public User CurrentUser { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
        }

        private void NtnLogin_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtEmail.Text) ||
                String.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show(
                    "Введите почту и телефон",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using (var db = new ServisDbContext())
            {
                var user = db.Users
                    .Where(w => w.Email == txtEmail.Text &&
                        w.Phone == txtPass.Text)
                    .FirstOrDefault();

                if (client != null)
                {
                    CurrentUser = client;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Невверный логин и/или пароль",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }
    }
}
