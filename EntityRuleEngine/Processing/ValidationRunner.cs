using EntityRuleEngine.Core;
using EntityRuleEngine.Engine;
using EntityRuleEngine.Exceptions;

namespace EntityRuleEngine.Processing;

public static class ValidationRunner
{
    public static void ProcessEntitiesFailFast(RuleEngine engine, IEntity[] entities)
    {
        for (int i = 0; i < entities.Length; i++)
        {
            IEntity entity = entities[i];
            try
            {
                engine.ValidateFailFast(entity);
                Console.WriteLine($"{entity.EntityType} #{entity.Id}: VALID");
            }
            catch (RuleViolationException ex)
            {
                Console.WriteLine($"{entity.EntityType} #{entity.Id}: INVALID ({ex.RuleName}) - {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"{entity.EntityType} #{entity.Id}: validation finished.");
            }
        }
    }

    public static void ProcessEntitiesCollectAll(RuleEngine engine, IEntity[] entities)
    {
        for (int i = 0; i < entities.Length; i++)
        {
            IEntity entity = entities[i];
            try
            {
                engine.ValidateCollectAll(entity);
                Console.WriteLine($"{entity.EntityType} #{entity.Id}: VALID");
            }
            catch (EntityValidationException ex)
            {
                Console.WriteLine($"{entity.EntityType} #{entity.Id}: INVALID ({ex.Violations.Length} issues)");
                for (int j = 0; j < ex.Violations.Length; j++)
                {
                    RuleViolationException violation = ex.Violations[j];
                    Console.WriteLine($"  - [{violation.RuleName}] {violation.Message}");
                }
            }
            finally
            {
                Console.WriteLine($"{entity.EntityType} #{entity.Id}: validation finished.");
            }
        }
    }
}
