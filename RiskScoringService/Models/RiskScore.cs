namespace RiskScoringService.Models;

public class RiskScore
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public int Score { get; set; }
}
