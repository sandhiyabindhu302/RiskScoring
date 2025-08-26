using NUnit.Framework;
using RiskScoringService.Models;
using RiskScoringService.Services;

namespace RiskScoringService.Tests;

public class RiskScoreServiceTests
{
    private RiskScoreService _service = null!;

    [SetUp]
    public void Setup() => _service = new RiskScoreService();

    [Test]
    public void Add_ShouldIncreaseCount()
    {
        var score = new RiskScore { Id = 1, Category = "Finance", Score = 85 };
        _service.Add(score);
        Assert.AreEqual(1, _service.GetAll().Count());
    }

    [Test]
    public void Get_ShouldReturnCorrectItem()
    {
        var score = new RiskScore { Id = 2, Category = "Health", Score = 70 };
        _service.Add(score);
        var result = _service.Get(2);
        Assert.IsNotNull(result);
        Assert.AreEqual("Health", result!.Category);
    }

    [Test]
    public void Update_ShouldModifyItem()
    {
        var score = new RiskScore { Id = 3, Category = "Tech", Score = 60 };
        _service.Add(score);
        var updated = new RiskScore { Id = 3, Category = "Tech", Score = 90 };
        var success = _service.Update(3, updated);
        Assert.IsTrue(success);
        Assert.AreEqual(90, _service.Get(3)!.Score);
    }

    [Test]
    public void Delete_ShouldRemoveItem()
    {
        var score = new RiskScore { Id = 4, Category = "Retail", Score = 50 };
        _service.Add(score);
        var success = _service.Delete(4);
        Assert.IsTrue(success);
        Assert.IsNull(_service.Get(4));
    }
}
