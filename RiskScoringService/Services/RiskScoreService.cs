using RiskScoringService.Models;

namespace RiskScoringService.Services;

public class RiskScoreService
{
    private readonly List<RiskScore> _scores = new();

    public IEnumerable<RiskScore> GetAll() => _scores;

    public RiskScore? Get(int id) => _scores.FirstOrDefault(s => s.Id == id);

    public void Add(RiskScore score) => _scores.Add(score);

    public bool Update(int id, RiskScore updated)
    {
        var existing = Get(id);
        if (existing is null) return false;
        existing.Category = updated.Category;
        existing.Score = updated.Score;
        return true;
    }

    public bool Delete(int id)
    {
        var score = Get(id);
        if (score is null) return false;
        _scores.Remove(score);
        return true;
    }
}
