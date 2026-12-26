using System;

namespace C__final_project
{
    public class Employee
    {
        public string Name { get; set; }
        public string Id { get; set; }
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Type { get; set; }
        public string Stage { get; set; }
        public string Status { get; set; }
        public string Source { get; set; }
        public DateTime RegisteredOn { get; set; }
        public string Notes { get; set; }

        public Customer WithStage(string stage)
        {
            Customer copy = (Customer)MemberwiseClone();
            copy.Stage = stage;
            return copy;
        }
    }

    public class Interaction
    {
        public int CustomerId { get; set; }
        public DateTime Time { get; set; }
        public string Type { get; set; }
        public string Notes { get; set; }
        public string Employee { get; set; }
    }

    public class EmployeeTask
    {
        public string Title { get; set; }
        public string Employee { get; set; }
        public string Due { get; set; }
        public bool Done { get; set; }
    }

    public class LogEntry
    {
        public DateTime Time { get; set; }
        public string Employee { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
    }

    /// <summary>The fixed values shown in the lists.</summary>
    public static class Choices
    {
        public const string Lead = "عميل محتمل";
        public const string Contacted = "تم التواصل";
        public const string OfferSent = "إرسال العرض";
        public const string Closed = "تم الإغلاق";
        public const string Active = "نشط";
        public const string Inactive = "غير نشط";

        public static readonly string[] Types = { Lead, "دائم", "شركة" };
        public static readonly string[] Stages = { Lead, Contacted, OfferSent, Closed };
        public static readonly string[] Sources = { "فيسبوك", "توصية", "الموقع", "اتصال مباشر" };
        public static readonly string[] InteractionTypes = { "اتصال هاتفي", "بريد إلكتروني", "اجتماع مباشر", "رسالة واتساب" };
    }
}
