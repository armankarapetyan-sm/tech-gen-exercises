using EntityRuleEngine.Core;
using EntityRuleEngine.Exceptions;

namespace EntityRuleEngine.Engine;

public class RuleEngine
{
    private Rule[] _rules;
    private int _count;

    public RuleEngine(int initialCapacity = 4)
    {
        if (initialCapacity <= 0)
        {
            initialCapacity = 4;
        }

        _rules = new Rule[initialCapacity];
        _count = 0;
    }

    public void AddRule(Rule rule)
    {
        if (_count == _rules.Length)
        {
            Array.Resize(ref _rules, _rules.Length * 2);
        }

        _rules[_count] = rule;
        _count++;
    }

    public void ValidateFailFast(IEntity entity)
    {
        for (int i = 0; i < _count; i++)
        {
            Rule rule = _rules[i];
            if (!rule.AppliesTo(entity))
            {
                continue;
            }

            try
            {
                rule.Check(entity);
            }
            catch (RuleViolationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new RuleViolationException(rule.Name, $"Unexpected rule error: {ex.Message}");
            }
        }
    }

    public void ValidateCollectAll(IEntity entity)
    {
        RuleViolationException[] violations = new RuleViolationException[_count];
        int violationCount = 0;

        for (int i = 0; i < _count; i++)
        {
            Rule rule = _rules[i];
            if (!rule.AppliesTo(entity))
            {
                continue;
            }

            try
            {
                rule.Check(entity);
            }
            catch (RuleViolationException ex)
            {
                if (violationCount == violations.Length)
                {
                    Array.Resize(ref violations, violations.Length * 2);
                }

                violations[violationCount] = ex;
                violationCount++;
            }
            catch (Exception ex)
            {
                if (violationCount == violations.Length)
                {
                    Array.Resize(ref violations, violations.Length * 2);
                }

                violations[violationCount] =
                    new RuleViolationException(rule.Name, $"Unexpected rule error: {ex.Message}");
                violationCount++;
            }
        }

        if (violationCount > 0)
        {
            RuleViolationException[] finalViolations = new RuleViolationException[violationCount];
            Array.Copy(violations, finalViolations, violationCount);
            throw new EntityValidationException(entity, finalViolations);
        }
    }
}
