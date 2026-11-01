using DormitoryApp.Models;
using DormitoryApp.Strategies;

namespace DormitoryApp.Services;

public class DocumentAnalyzer
{
    private IXmlSearchStrategy _strategy;

    public DocumentAnalyzer(IXmlSearchStrategy strategy) => _strategy = strategy;

    public void SetStrategy(IXmlSearchStrategy strategy) => _strategy = strategy;

    public string LastQuery => _strategy.LastQuery;

    public IReadOnlyList<Student> Analyze(string xmlPath, SearchCriteria criteria)
    {
        var result = _strategy.Search(xmlPath, criteria);
        ProtocolLogger.Instance.Log(EventType.Filtering,
            $"Параметри: {criteria.Describe()}. Спосіб: {_strategy.Name}. Знайдено записів: {result.Count}");
        return result;
    }
}
