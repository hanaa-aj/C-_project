using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace C__final_project
{
    // The tabs: sales pipeline, interactions, tasks, activity log and reports.
    public partial class Form1
    {
        private Button activeTab;

        private void tab_Click(object sender, EventArgs e)
        {
            ShowPage((Button)sender);
        }

        private void menuPage_Click(object sender, EventArgs e)
        {
            if (sender == menuCustomers) ShowPage(btnTabCustomers);
            else if (sender == menuPipeline) ShowPage(btnTabPipeline);
            else if (sender == menuInteractions) ShowPage(btnTabInteractions);
            else if (sender == menuTasks) ShowPage(btnTabTasks);
            else if (sender == menuLog) ShowPage(btnTabLog);
            else ShowPage(btnTabReports);
        }

        private void ShowPage(Button tab)
        {
            activeTab = tab;

            Dictionary<Button, Panel> pages = new Dictionary<Button, Panel>
            {
                { btnTabCustomers, pageCustomers },
                { btnTabPipeline, pagePipeline },
                { btnTabInteractions, pageInteractions },
                { btnTabTasks, pageTasks },
                { btnTabLog, pageLog },
                { btnTabReports, pageReports }
            };
            foreach (KeyValuePair<Button, Panel> page in pages)
            {
                bool active = page.Key == tab;
                page.Value.Visible = active;
                page.Key.BackColor = active ? Color.White : Color.FromArgb(226, 232, 240);
                page.Key.ForeColor = active ? Blue : Gray;
            }
            ShowCurrentPage();
        }

        private void ShowCurrentPage()
        {
            if (activeTab == btnTabPipeline) ShowPipeline();
            else if (activeTab == btnTabInteractions) ShowInteractions();
            else if (activeTab == btnTabTasks) ShowTasks();
            else if (activeTab == btnTabLog) ShowLog();
            else if (activeTab == btnTabReports) ShowReports();
        }

        /// <summary>Replaces the content of a scrolling list. Each item fills the width of the list.</summary>
        private static void FillList(Panel list, List<Control> items, string emptyText)
        {
            if (items.Count == 0)
            {
                items.Add(NewLabel(emptyText, 60, Gray, FontStyle.Regular, ContentAlignment.MiddleCenter));
            }

            list.SuspendLayout();
            foreach (Control old in list.Controls.Cast<Control>().ToList())
            {
                old.Dispose();
            }

            // Docked controls stack from the last one added, so add them in reverse order.
            for (int i = items.Count - 1; i >= 0; i--)
            {
                items[i].Dock = DockStyle.Top;
                list.Controls.Add(items[i]);
                if (i > 0)
                {
                    list.Controls.Add(new Panel { Height = 8, Dock = DockStyle.Top });
                }
            }
            list.ResumeLayout();
        }

        private static Label NewLabel(string text, int height, Color color, FontStyle style,
            ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            // Right to left turns "left" into the right side.
            return new Label
            {
                Text = text,
                Height = height,
                ForeColor = color,
                Font = new Font("Segoe UI", 9F, style),
                TextAlign = align,
                RightToLeft = RightToLeft.Yes,
                Dock = DockStyle.Top
            };
        }

        private static CardPanel NewCard(int height, params Control[] linesFromTop)
        {
            CardPanel card = new CardPanel { Height = height, Padding = new Padding(8, 5, 8, 6), BackColor = Color.White };
            card.Controls.AddRange(linesFromTop.Reverse().ToArray());
            return card;
        }

        // ---------- Sales pipeline ----------

        private void ShowPipeline()
        {
            Panel[] lists = { listStage1, listStage2, listStage3, listStage4 };
            Label[] titles = { lblStage1, lblStage2, lblStage3, lblStage4 };

            for (int i = 0; i < lists.Length; i++)
            {
                string stage = Choices.Stages[i];
                string next = i + 1 < Choices.Stages.Length ? Choices.Stages[i + 1] : null;
                List<Customer> customers = store.Customers.Where(c => c.Stage == stage).ToList();

                titles[i].Text = stage + " (" + customers.Count + ")";
                FillList(lists[i], customers.Select(c => PipelineCard(c, next)).ToList(), "لا يوجد عملاء في هذه المرحلة");
            }
        }

        private Control PipelineCard(Customer customer, string nextStage)
        {
            Control footer;
            if (nextStage == null)
            {
                footer = NewLabel("صفقة مكتملة", 26, Green, FontStyle.Bold, ContentAlignment.MiddleCenter);
            }
            else
            {
                Button move = new Button
                {
                    Text = "نقل إلى: " + nextStage,
                    Height = 28,
                    Dock = DockStyle.Top,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(241, 245, 249),
                    Cursor = Cursors.Hand,
                    RightToLeft = RightToLeft.Yes
                };
                move.FlatAppearance.BorderSize = 0;

                // The click rebuilds this list, so let the button finish its own click first.
                move.Click += (sender, e) => BeginInvoke(new Action(() => MoveToStage(customer, nextStage)));
                footer = move;
            }

            return NewCard(105,
                NewLabel(customer.Id + " - " + customer.Source, 18, Gray, FontStyle.Regular),
                NewLabel(customer.Name, 22, ForeColor, FontStyle.Bold),
                NewLabel(customer.Phone, 22, Gray, FontStyle.Regular),
                footer);
        }

        private void MoveToStage(Customer customer, string stage)
        {
            if (Save(() => store.UpdateCustomer(customer.WithStage(stage)),
                "تحديث مرحلة", "نقل العميل " + customer.Name + " إلى مرحلة " + stage))
            {
                if (selectedId == customer.Id)
                {
                    cmbStage.SelectedItem = stage;
                }
                ShowMessage("تم نقل العميل إلى " + stage, Green);
            }
        }

        // ---------- Interactions ----------

        private void ShowInteractions()
        {
            Customer customer = selectedId.HasValue ? store.FindCustomer(selectedId.Value) : null;
            lblInteractions.Text = "سجل التفاعل مع العميل: " + (customer == null ? All : customer.Name);

            // \u200E keeps the date readable from left to right inside the Arabic line.
            FillList(listInteractions, store.Interactions
                .Where(i => customer == null || i.CustomerId == customer.Id)
                .OrderByDescending(i => i.Time)
                .Select(i => (Control)NewCard(80,
                    NewLabel(i.Type + " - " + CustomerName(i.CustomerId), 22, Blue, FontStyle.Bold),
                    NewLabel(i.Notes, 22, ForeColor, FontStyle.Regular),
                    NewLabel("بواسطة: " + i.Employee + " | \u200E" + CrmStore.FormatTime(i.Time) + "\u200E", 20, Gray, FontStyle.Regular)))
                .ToList(), "لا توجد تفاعلات مسجلة لهذا العميل بعد");
        }

        private string CustomerName(int id)
        {
            Customer customer = store.FindCustomer(id);
            return customer == null ? "عميل غير موجود" : customer.Name;
        }

        private void btnSaveInteraction_Click(object sender, EventArgs e)
        {
            Customer customer = SelectedCustomer();
            if (customer == null)
            {
                return;
            }
            if (txtInteractionNotes.Text.Trim() == "")
            {
                ShowMessage("يرجى كتابة ملاحظات التواصل", Red);
                return;
            }

            Interaction interaction = new Interaction
            {
                CustomerId = customer.Id,
                Time = DateTime.Now,
                Type = cmbInteractionType.Text,
                Notes = txtInteractionNotes.Text.Trim(),
                Employee = employee.Name
            };
            if (Save(() => store.AddInteraction(interaction),
                "إضافة تفاعل", interaction.Type + " مع العميل " + customer.Name))
            {
                txtInteractionNotes.Clear();
                ShowMessage("تم حفظ التفاعل في السجل", Green);
            }
        }

        // ---------- Tasks ----------

        private void ShowTasks()
        {
            FillList(listTasks, store.Tasks.Select(TaskCard).ToList(), "لا توجد مهام");
        }

        private Control TaskCard(EmployeeTask task)
        {
            CheckBox title = new CheckBox
            {
                Text = task.Title,
                Checked = task.Done,
                Height = 26,
                Dock = DockStyle.Top,
                RightToLeft = RightToLeft.Yes,
                ForeColor = task.Done ? Gray : ForeColor,
                Font = new Font("Segoe UI", 9F, task.Done ? FontStyle.Strikeout : FontStyle.Bold)
            };
            // The change rebuilds this list, so let the check box finish its own click first.
            title.CheckedChanged += (sender, e) => BeginInvoke(new Action(() => SetTaskDone(task, title.Checked)));

            string status = task.Done ? "مكتملة" : "قيد الانتظار";
            return NewCard(62, title, NewLabel("المسؤول: " + task.Employee + " | الموعد: " + task.Due + " | " + status,
                22, task.Done ? Green : Amber, FontStyle.Regular));
        }

        private void SetTaskDone(EmployeeTask task, bool done)
        {
            Save(() => store.SetTaskDone(task, done),
                "تحديث مهمة", (done ? "إتمام المهمة: " : "إعادة فتح المهمة: ") + task.Title);
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            string title = txtNewTask.Text.Trim();
            if (title == "")
            {
                ShowMessage("اكتب عنوان المهمة", Red);
                return;
            }

            EmployeeTask task = new EmployeeTask { Title = title, Employee = employee.Name, Due = "اليوم" };
            if (Save(() => store.AddTask(task), "إضافة مهمة", title))
            {
                txtNewTask.Clear();
                ShowMessage("تمت إضافة المهمة", Green);
            }
        }

        // ---------- Activity log ----------

        private void ShowLog()
        {
            gridLog.Rows.Clear();
            foreach (LogEntry entry in store.Logs)
            {
                gridLog.Rows.Add(CrmStore.FormatTime(entry.Time), entry.Employee, entry.Action, entry.Details);
            }
            gridLog.ClearSelection();
        }

        // ---------- Reports ----------

        private void ShowReports()
        {
            Color[] sourceColors = { Blue, Green, Amber, Purple };
            chartSources.SetItems(Choices.Sources.Select((source, i) => new ChartItem
            {
                Label = source,
                Value = store.Customers.Count(c => c.Source == source),
                Color = sourceColors[i]
            }));
            chartStages.SetItems(Choices.Stages.Select(stage => new ChartItem
            {
                Label = stage,
                Value = store.Customers.Count(c => c.Stage == stage),
                Color = StageColor(stage)
            }));
        }
    }
}
