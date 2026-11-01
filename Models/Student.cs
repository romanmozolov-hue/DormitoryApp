using System.Globalization;

namespace DormitoryApp.Models;

public class Residence
{
    public string Hostel { get; set; } = "";
    public string Room { get; set; } = "";
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }

    public override string ToString() =>
        $"гуртожиток №{Hostel}, кімн. {Room}: {Format(CheckIn)} — {Format(CheckOut)}";

    private static string Format(DateTime? d) =>
        d.HasValue ? d.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : "…";
}

public class Student
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Faculty { get; set; } = "";
    public string Department { get; set; } = "";
    public int Course { get; set; }

    public Dictionary<string, string> Attributes { get; } = new();

    public List<Residence> Residences { get; } = new();
}
