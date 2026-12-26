using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace C__final_project
{
    /// <summary>
    /// Takes the place of a database: every list is kept in a text file with "|" between the values.
    /// A list changes only after its file was written, so a failed save loses nothing.
    /// </summary>
    public class CrmStore
    {
        private const char Separator = '|';
        private const string DateFormat = "yyyy-MM-dd";
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

        private static readonly string[] EmployeeHeader = { "Name", "Id" };
        private static readonly string[] CustomerHeader =
            { "Id", "Name", "Phone", "Email", "Type", "Stage", "Status", "Source", "RegisteredOn", "Notes" };
        private static readonly string[] InteractionHeader = { "CustomerId", "Time", "Type", "Notes", "Employee" };
        private static readonly string[] TaskHeader = { "Title", "Employee", "Due", "Done" };
        private static readonly string[] LogHeader = { "Time", "Employee", "Action", "Details" };

        public CrmStore(string folder)
        {
            Folder = folder;

            Employees = Load("employees.txt", EmployeeHeader, row => new Employee { Name = row[0], Id = row[1] });
            Customers = Load("customers.txt", CustomerHeader, row => new Customer
            {
                Id = int.Parse(row[0], CultureInfo.InvariantCulture),
                Name = row[1],
                Phone = row[2],
                Email = row[3],
                Type = row[4],
                Stage = row[5],
                Status = row[6],
                Source = row[7],
                RegisteredOn = DateTime.ParseExact(row[8], DateFormat, CultureInfo.InvariantCulture),
                Notes = row[9]
            });
            Interactions = Load("interactions.txt", InteractionHeader, row => new Interaction
            {
                CustomerId = int.Parse(row[0], CultureInfo.InvariantCulture),
                Time = ParseTime(row[1]),
                Type = row[2],
                Notes = row[3],
                Employee = row[4]
            });
            Tasks = Load("tasks.txt", TaskHeader, row => new EmployeeTask
            {
                Title = row[0],
                Employee = row[1],
                Due = row[2],
                Done = row[3] == "1"
            });
            Logs = Load("activity_log.txt", LogHeader, row => new LogEntry
            {
                Time = ParseTime(row[0]),
                Employee = row[1],
                Action = row[2],
                Details = row[3]
            });
        }

        public string Folder { get; private set; }

        public List<Employee> Employees { get; private set; }

        // Newest first
        public List<Customer> Customers { get; private set; }

        public List<Interaction> Interactions { get; private set; }

        public List<EmployeeTask> Tasks { get; private set; }

        public List<LogEntry> Logs { get; private set; }

        public int NextCustomerId
        {
            get { return Customers.Count == 0 ? 1001 : Customers.Max(c => c.Id) + 1; }
        }

        public Employee FindEmployee(string name, string id)
        {
            return Employees.FirstOrDefault(e =>
                e.Name == name.Trim() && string.Equals(e.Id, id.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public Customer FindCustomer(int id)
        {
            return Customers.FirstOrDefault(c => c.Id == id);
        }

        public Interaction LastInteraction(int customerId)
        {
            return Interactions.Where(i => i.CustomerId == customerId).OrderByDescending(i => i.Time).FirstOrDefault();
        }

        public void AddCustomer(Customer customer)
        {
            SaveCustomers(Prepend(customer, Customers));
        }

        public void UpdateCustomer(Customer customer)
        {
            SaveCustomers(Customers.Select(c => c.Id == customer.Id ? customer : c).ToList());
        }

        public void DeleteCustomer(int id)
        {
            SaveInteractions(Interactions.Where(i => i.CustomerId != id).ToList());
            SaveCustomers(Customers.Where(c => c.Id != id).ToList());
        }

        public void AddInteraction(Interaction interaction)
        {
            SaveInteractions(Prepend(interaction, Interactions));
        }

        public void AddTask(EmployeeTask task)
        {
            SaveTasks(Prepend(task, Tasks));
        }

        public void SetTaskDone(EmployeeTask task, bool done)
        {
            SaveTasks(Tasks.Select(t => t != task ? t : new EmployeeTask
            {
                Title = t.Title,
                Employee = t.Employee,
                Due = t.Due,
                Done = done
            }).ToList());
        }

        public void AddLog(string employee, string action, string details)
        {
            LogEntry entry = new LogEntry { Time = DateTime.Now, Employee = employee, Action = action, Details = details };
            List<LogEntry> logs = Prepend(entry, Logs);
            Write("activity_log.txt", LogHeader, logs.Select(l => new[] { FormatTime(l.Time), l.Employee, l.Action, l.Details }));
            Logs = logs;
        }

        public static string FormatDate(DateTime date)
        {
            return date.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        public static string FormatTime(DateTime time)
        {
            return time.ToString(TimeFormat, CultureInfo.InvariantCulture);
        }

        private void SaveCustomers(List<Customer> customers)
        {
            Write("customers.txt", CustomerHeader, customers.Select(c => new[]
            {
                c.Id.ToString(CultureInfo.InvariantCulture), c.Name, c.Phone, c.Email, c.Type,
                c.Stage, c.Status, c.Source, FormatDate(c.RegisteredOn), c.Notes
            }));
            Customers = customers;
        }

        private void SaveInteractions(List<Interaction> interactions)
        {
            Write("interactions.txt", InteractionHeader, interactions.Select(i => new[]
            {
                i.CustomerId.ToString(CultureInfo.InvariantCulture), FormatTime(i.Time), i.Type, i.Notes, i.Employee
            }));
            Interactions = interactions;
        }

        private void SaveTasks(List<EmployeeTask> tasks)
        {
            Write("tasks.txt", TaskHeader, tasks.Select(t => new[] { t.Title, t.Employee, t.Due, t.Done ? "1" : "0" }));
            Tasks = tasks;
        }

        private List<T> Load<T>(string file, string[] header, Func<string[], T> convert)
        {
            List<string[]> rows = TextTable.Read(Path.Combine(Folder, file), Separator).Skip(1).ToList();
            if (rows.Any(row => row.Length != header.Length))
            {
                throw new FormatException("Wrong number of values in a line of " + file);
            }
            return rows.Select(convert).ToList();
        }

        private void Write(string file, string[] header, IEnumerable<string[]> rows)
        {
            TextTable.Write(Path.Combine(Folder, file), new[] { header }.Concat(rows), Separator.ToString());
        }

        private static DateTime ParseTime(string text)
        {
            return DateTime.ParseExact(text, TimeFormat, CultureInfo.InvariantCulture);
        }

        private static List<T> Prepend<T>(T item, List<T> list)
        {
            return new[] { item }.Concat(list).ToList();
        }
    }
}
