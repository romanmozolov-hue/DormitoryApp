using DormitoryApp.Models;

namespace DormitoryApp.Strategies;

public interface IXmlSearchStrategy
{
    string Name { get; }

    string LastQuery { get; }

    IReadOnlyList<Student> Search(string xmlPath, SearchCriteria criteria);
}
