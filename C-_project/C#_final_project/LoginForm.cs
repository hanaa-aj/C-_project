using System;
using System.Windows.Forms;

namespace C__final_project
{
    public partial class LoginForm : Form
    {
        private readonly CrmStore store;

        public LoginForm()
        {
            InitializeComponent();
        }

        public LoginForm(CrmStore store) : this()
        {
            this.store = store;

            // Quick buttons for the demo: the first employees in employees.txt
            Button[] buttons = { btnSample1, btnSample2, btnSample3 };
            for (int i = 0; i < buttons.Length; i++)
            {
                bool used = i < store.Employees.Count;
                buttons[i].Visible = used;
                if (used)
                {
                    buttons[i].Tag = store.Employees[i];
                    buttons[i].Text = store.Employees[i].Name;
                }
            }
        }

        /// <summary>The employee who logged in.</summary>
        public Employee Employee { get; private set; }

        private void btnSample_Click(object sender, EventArgs e)
        {
            Employee sample = (Employee)((Button)sender).Tag;
            txtName.Text = sample.Name;
            txtId.Text = sample.Id;
            lblError.Visible = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Employee = store.FindEmployee(txtName.Text, txtId.Text);
            lblError.Visible = Employee == null;
            if (Employee != null)
            {
                DialogResult = DialogResult.OK;
            }
        }
    }
}
