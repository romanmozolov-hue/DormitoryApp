namespace DormitoryApp.Models;

public class XmlValues
{
    public string DormitoryName { get; set; } = "";
    public List<string> Faculties { get; set; } = new();
    public List<string> Departments { get; set; } = new();
    public List<string> Courses { get; set; } = new();
    public List<string> Hostels { get; set; } = new();
}
