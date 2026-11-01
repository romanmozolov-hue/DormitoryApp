using System.Globalization;

namespace DormitoryApp.Models;

public class SearchCriteria
{
    public string? FullName { get; set; }
    public string? Faculty { get; set; }
    public string? Department { get; set; }
    public int? Course { get; set; }
    public string? Hostel { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }

    public bool HasFullName => !string.IsNullOrWhiteSpace(FullName);
    public bool HasFaculty => !string.IsNullOrWhiteSpace(Faculty);
    public bool HasDepartment => !string.IsNullOrWhiteSpace(Department);
    public bool HasHostel => !string.IsNullOrWhiteSpace(Hostel);

    public bool HasResidenceFilter => HasHostel || DateFrom.HasValue || DateTo.HasValue;

    public bool IsEmpty =>
        !HasFullName && !HasFaculty && !HasDepartment && !Course.HasValue && !HasResidenceFilter;

    public bool ResidenceMatches(Residence r)
    {
        if (HasHostel && !string.Equals(r.Hostel, Hostel!.Trim(), StringComparison.Ordinal))
            return false;
        if (DateFrom.HasValue && (!r.CheckIn.HasValue || r.CheckIn.Value.Date < DateFrom.Value.Date))
            return false;
        if (DateTo.HasValue && (!r.CheckIn.HasValue || r.CheckIn.Value.Date > DateTo.Value.Date))
            return false;
        return true;
    }

    public bool Matches(Student s)
    {
        if (HasFullName && !s.FullName.Contains(FullName!.Trim(), StringComparison.OrdinalIgnoreCase))
            return false;
        if (HasFaculty && !string.Equals(s.Faculty, Faculty!.Trim(), StringComparison.Ordinal))
            return false;
        if (HasDepartment && !string.Equals(s.Department, Department!.Trim(), StringComparison.Ordinal))
            return false;
        if (Course.HasValue && s.Course != Course.Value)
            return false;
        if (HasResidenceFilter && !s.Residences.Any(ResidenceMatches))
            return false;
        return true;
    }

    public string Describe()
    {
        var parts = new List<string>();
        if (HasFullName) parts.Add($"«ПІБ» – {FullName!.Trim()}");
        if (HasFaculty) parts.Add($"«Факультет» – {Faculty!.Trim()}");
        if (HasDepartment) parts.Add($"«Кафедра» – {Department!.Trim()}");
        if (Course.HasValue) parts.Add($"«Курс» – {Course}");
        if (HasHostel) parts.Add($"«Гуртожиток» – {Hostel!.Trim()}");
        if (DateFrom.HasValue || DateTo.HasValue)
        {
            string f = DateFrom?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "…";
            string t = DateTo?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "…";
            parts.Add($"«Дата заселення» – {f}-{t}");
        }
        return parts.Count == 0 ? "без обмежень" : string.Join(", ", parts);
    }
}
