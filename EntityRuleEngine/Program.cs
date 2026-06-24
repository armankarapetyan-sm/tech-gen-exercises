using EntityRuleEngine.Core;
using EntityRuleEngine.Engine;
using EntityRuleEngine.Entities;
using EntityRuleEngine.Processing;
using EntityRuleEngine.Setup;

namespace EntityRuleEngine;

public static class Program
{
    public static void Main(string[] args)
    {
        RuleEngine engine = new();
        RuleRegistry.RegisterRules(engine);

        IEntity[] entities =
        {
            new OrderEntity(1, "Arman", 120m, "AM", 2),
            new OrderEntity(2, "", 30m, "US", 0),
            new EmployeeEntity(100, "Nora", 900m, 12),
            new EmployeeEntity(101, "", 300m, 60)
        };

        Console.WriteLine("=== Fail-Fast Mode ===");
        ValidationRunner.ProcessEntitiesFailFast(engine, entities);

        Console.WriteLine();
        Console.WriteLine("=== Collect-All Mode ===");
        ValidationRunner.ProcessEntitiesCollectAll(engine, entities);
    }
}