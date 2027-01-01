using i4twins.Domain;

namespace i4twins.Application;

public class RuleEvaluationService
{
    public List<RuleResult> Evaluate(IList<SensorData> items, IReadOnlyList<Rule> rules)
    {
        items = items.OrderBy(x => x.Ts).ToList();
        var enabledRules = rules.Where(r => r.Enabled).ToArray();
        var results = new List< RuleResult>();

        foreach (var reading in items)
        {
            var applicableRules = enabledRules.Where(x => reading.DeviceId == x.DeviceId && reading.Metric==x.Metric).ToList();

            foreach (var rule in applicableRules)
            {
                if (rule.ThresholdMin.HasValue)
                    results.Add(new RuleResult
                    {
                        Operator = "less than",
                        ReadingId = reading.Id,
                        Passed = (rule.ThresholdMin.Value < reading.Value),
                        RuleName = rule.Name
                    });
                
                if (rule.ThresholdMax.HasValue)
                    results.Add(new RuleResult
                    {
                        Operator = "greater than",
                        ReadingId = reading.Id,
                        Passed = (rule.ThresholdMin.Value > reading.Value),
                        RuleName = rule.Name
                    });

                if (rule.DurationSeconds.HasValue)
                {

                }

            }
        }


        return results;
    }
}
public sealed record RuleResult
{
    public required long ReadingId { get; init; }
    public required string RuleName { get; init; }
    public required string Operator { get; init; }
    public required bool Passed { get; init; }
    public string? Reason { get; init; }
    public DateTimeOffset EvaluatedAt { get; init; }
}
