using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace C__final_project
{
    /// <summary>
    /// The main window. This file has the customer panel, the search and the table;
    /// Form1.Pages.cs has the other tabs.
    /// </summary>
    public partial class Form1 : Form
    {
        private const string All = "الكل";

        private static readonly Color Blue = Color.FromArgb(37, 99, 235);
        private static readonly Color Green = Color.FromArgb(5, 150, 105);
        private static readonly Color Red = Color.FromArgb(225, 29, 72);
        private static readonly Color Amber = Color.FromArgb(217, 119, 6);
        private static readonly Color Purple = Color.FromArgb(147, 51, 234);
        private static readonly Color Gray = Color.FromArgb(100, 116, 139);
        private static readonly Color Border = Color.FromArgb(203, 213, 225);

        private readonly CrmStore store;
        private readonly Employee employee;

        // The customer in the details panel, or null for a new one
        private int? selectedId;
        private CardPanel activeCard;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(CrmStore store, Employee employee) : this()
        {
            this.store = store;
            this.employee = employee;

            cmbType.Items.AddRange(Choices.Types);
            cmbStage.Items.AddRange(Choices.Stages);
            cmbSource.Items.AddRange(Choices.Sources);
            cmbFilterType.Items.Add(All);
            cmbFilterType.Items.AddRange(Choices.Types);
            cmbFilterStatus.Items.AddRange(new object[] { All, Choices.Active, Choices.Inactive });
            cmbInteractionType.Items.AddRange(Choices.InteractionTypes);
            cmbInteractionType.SelectedIndex = 0;

            // A click anywhere on a card counts as a click on the card.
            foreach (CardPanel card in new[] { cardTotal, cardLeads, cardTasks, cardClosed })
            {
                foreach (Control part in card.Controls)
                {
                    CardPanel target = card;
                    part.Click += (sender, e) => card_Click(target, e);
                }
            }

            lblUser.Text = "المستخدم الحالي: " + employee.Name + " (" + employee.Id + ")";
            lblDate.Text = DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            ShowPage(btnTabCustomers);
            ResetFilters();
            if (store.Customers.Count > 0)
            {
                SelectCustomer(store.Customers[0].Id);
            }
            else
            {
                ClearFields();
            }

            Save(null, "تسجيل دخول", "دخول الموظف " + employee.Name + " بالرقم الوظيفي " + employee.Id);
        }

        /// <summary>True when the window was closed to let another employee log in.</summary>
        public bool SwitchEmployee { get; private set; }

        private static Color StageColor(string stage)
        {
            switch (stage)
            {
                case Choices.Lead: return Amber;
                case Choices.Contacted: return Blue;
                case Choices.OfferSent: return Purple;
                case Choices.Closed: return Green;
                default: return Gray;
            }
        }

        private static bool IsLead(Customer c)
        {
            return c.Type == Choices.Lead || c.Stage == Choices.Lead;
        }

        // ---------- Saving and messages ----------

        /// <summary>
        /// Runs a change, writes it to the activity log and refreshes the window.
        /// Tells the user when a file cannot be written.
        /// </summary>
        private bool Save(Action change, string action, string details)
        {
            bool saved = false;
            try
            {
                if (change != null)
                {
                    change();
                }
                store.AddLog(employee.Name, action, details);
                saved = true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                ShowMessage("تعذر حفظ الملف. أغلقه إذا كان مفتوحًا في برنامج آخر.", Red);
            }

            RefreshData();
            return saved;
        }

        private void ShowMessage(string text, Color color)
        {
            lblToast.Text = text;
            lblToast.BackColor = color;
            lblToast.Visible = true;
            lblToast.BringToFront();
            toastTimer.Stop();
            toastTimer.Start();
        }

        private void toastTimer_Tick(object sender, EventArgs e)
        {
            toastTimer.Stop();
            lblToast.Visible = false;
        }

        // ---------- Cards, search and table ----------

        private void RefreshData()
        {
            lblTotal.Text = store.Customers.Count.ToString();
            lblLeads.Text = store.Customers.Count(IsLead).ToString();
            lblTasks.Text = store.Tasks.Count(t => !t.Done).ToString();
            lblClosed.Text = store.Customers.Count(c => c.Stage == Choices.Closed).ToString();
            lblCount.Text = "عدد السجلات: " + store.Customers.Count + " عميل";

            ShowCustomers();
            ShowCurrentPage();
        }

        private List<Customer> FilteredCustomers()
        {
            string search = txtSearch.Text.Trim();
            return store.Customers.Where(c =>
                (Contains(c.Name, search) || Contains(c.Phone, search) || Contains(c.Email, search))
                && (cmbFilterType.Text == All || c.Type == cmbFilterType.Text)
                && (cmbFilterStatus.Text == All || c.Status == cmbFilterStatus.Text)
                && (activeCard != cardLeads || IsLead(c))
                && (activeCard != cardClosed || c.Stage == Choices.Closed)).ToList();
        }

        private static bool Contains(string text, string search)
        {
            return text.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void ShowCustomers()
        {
            gridCustomers.Rows.Clear();
            foreach (Customer c in FilteredCustomers())
            {
                Interaction last = store.LastInteraction(c.Id);
                int index = gridCustomers.Rows.Add(c.Id, c.Name, c.Phone, c.Email, c.Stage, c.Status,
                    last == null ? "لا يوجد" : CrmStore.FormatDate(last.Time));
                gridCustomers.Rows[index].Cells[colStage.Index].Style.ForeColor = StageColor(c.Stage);
                gridCustomers.Rows[index].Cells[colStatus.Index].Style.ForeColor = c.Status == Choices.Active ? Green : Red;
            }

            string filter = activeCard == cardLeads ? " - العملاء المحتملين"
                : activeCard == cardClosed ? " - الصفقات المغلقة" : "";
            lblRecords.Text = "قائمة السجلات والعملاء (Customer Records)" + filter;
            MarkSelectedRow();
        }

        private void MarkSelectedRow()
        {
            gridCustomers.ClearSelection();
            foreach (DataGridViewRow row in gridCustomers.Rows)
            {
                if ((int)row.Cells[colId.Index].Value == selectedId)
                {
                    row.Selected = true;
                }
            }
        }

        // The table selects its first row by itself when it first appears.
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            MarkSelectedRow();
        }

        private void SetActiveCard(CardPanel active)
        {
            activeCard = active;
            foreach (CardPanel card in new[] { cardTotal, cardLeads, cardTasks, cardClosed })
            {
                card.BorderColor = card == active ? Blue : Border;
                card.BackColor = card == active ? Color.FromArgb(239, 246, 255) : Color.White;
            }
        }

        private void card_Click(object sender, EventArgs e)
        {
            SetActiveCard((CardPanel)sender);
            ShowPage(activeCard == cardTasks ? btnTabTasks : btnTabCustomers);
            ShowCustomers();
        }

        private void filter_Changed(object sender, EventArgs e)
        {
            ShowCustomers();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowPage(btnTabCustomers);
            ShowCustomers();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFilters();
        }

        private void ResetFilters()
        {
            SetActiveCard(cardTotal);
            txtSearch.Clear();
            cmbFilterType.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndex = 0;
            RefreshData();
        }

        private void gridCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SelectCustomer((int)gridCustomers.Rows[e.RowIndex].Cells[colId.Index].Value);
            }
        }

        // ---------- Customer details ----------

        private void SelectCustomer(int id)
        {
            Customer c = store.FindCustomer(id);
            selectedId = id;
            txtCustomerId.Text = id.ToString();
            txtCustomerName.Text = c.Name;
            txtPhone.Text = c.Phone;
            txtEmail.Text = c.Email;
            cmbType.SelectedItem = c.Type;
            cmbStage.SelectedItem = c.Stage;
            cmbSource.SelectedItem = c.Source;
            radActive.Checked = c.Status == Choices.Active;
            radInactive.Checked = c.Status != Choices.Active;
            dtpRegistered.Value = c.RegisteredOn;
            txtNotes.Text = c.Notes;
            lblFormMode.Text = "محدد: " + id;
            MarkSelectedRow();
            ShowCurrentPage();
        }

        private void ClearFields()
        {
            selectedId = null;
            txtCustomerId.Text = "تلقائي";
            txtCustomerName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtNotes.Clear();
            cmbType.SelectedIndex = 0;
            cmbStage.SelectedIndex = 0;
            cmbSource.SelectedIndex = 0;
            radActive.Checked = true;
            dtpRegistered.Value = DateTime.Today;
            lblFormMode.Text = "عميل جديد";
            MarkSelectedRow();
            ShowCurrentPage();
        }

        /// <summary>Reads the panel into a customer, or returns null when a required field is empty.</summary>
        private Customer ReadFields(int id)
        {
            if (txtCustomerName.Text.Trim() == "" || txtPhone.Text.Trim() == "")
            {
                ShowMessage("يرجى إدخال اسم العميل ورقم الهاتف", Red);
                return null;
            }

            return new Customer
            {
                Id = id,
                Name = txtCustomerName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Type = cmbType.Text,
                Stage = cmbStage.Text,
                Status = radActive.Checked ? Choices.Active : Choices.Inactive,
                Source = cmbSource.Text,
                RegisteredOn = dtpRegistered.Value.Date,
                Notes = txtNotes.Text.Trim()
            };
        }

        private Customer SelectedCustomer()
        {
            Customer customer = selectedId.HasValue ? store.FindCustomer(selectedId.Value) : null;
            if (customer == null)
            {
                ShowMessage("اختر عميلًا من الجدول أولًا", Red);
            }
            return customer;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (selectedId.HasValue)
            {
                ShowMessage("هذا العميل موجود. اضغط مسح الحقول لإضافة عميل جديد.", Red);
                return;
            }

            Customer customer = ReadFields(store.NextCustomerId);
            if (customer != null && Save(() => store.AddCustomer(customer),
                "إضافة عميل", "إضافة العميل " + customer.Name + " بكود " + customer.Id))
            {
                SelectCustomer(customer.Id);
                ShowMessage("تمت إضافة العميل " + customer.Name, Green);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Customer old = SelectedCustomer();
            Customer customer = old == null ? null : ReadFields(old.Id);
            if (customer != null && Save(() => store.UpdateCustomer(customer),
                "تعديل عميل", "تعديل بيانات العميل " + customer.Name + " بكود " + customer.Id))
            {
                ShowMessage("تم حفظ التعديلات", Green);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Customer customer = SelectedCustomer();
            if (customer == null)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(this,
                "هل تريد حذف العميل " + customer.Name + " وسجل تفاعله؟", "CRM",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (answer == DialogResult.Yes && Save(() => store.DeleteCustomer(customer.Id),
                "حذف عميل", "حذف العميل " + customer.Name + " بكود " + customer.Id))
            {
                ClearFields();
                ShowMessage("تم حذف السجل", Gray);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Excel CSV (*.csv)|*.csv";
                dialog.FileName = "crm_customers.csv";
                if (dialog.ShowDialog(this) == DialogResult.OK
                    && Save(() => ExportCustomers(dialog.FileName),
                        "تصدير CSV", "تصدير " + FilteredCustomers().Count + " سجل عملاء"))
                {
                    ShowMessage("تم تصدير البيانات", Green);
                }
            }
        }

        /// <summary>Exports the customers that match the current search.</summary>
        private void ExportCustomers(string path)
        {
            List<string[]> rows = new List<string[]>();
            rows.Add(new[] { "الكود", "الاسم", "الهاتف", "البريد", "النوع", "المرحلة", "الحالة", "المصدر", "تاريخ التسجيل", "ملاحظات" });
            rows.AddRange(FilteredCustomers().Select(c => new[]
            {
                c.Id.ToString(), c.Name, c.Phone, c.Email, c.Type, c.Stage, c.Status, c.Source,
                CrmStore.FormatDate(c.RegisteredOn), c.Notes
            }));

            // Excel splits columns on the list separator of the Windows region.
            TextTable.Write(path, rows, CultureInfo.CurrentCulture.TextInfo.ListSeparator);
        }

        // ---------- Menu ----------

        private void menuOpenFolder_Click(object sender, EventArgs e)
        {
            Process.Start(store.Folder);
        }

        private void menuSwitchEmployee_Click(object sender, EventArgs e)
        {
            SwitchEmployee = true;
            Close();
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
