namespace EntityRuleEngine.Core;

public interface IEntity
{
    int Id { get; }
    string EntityType { get; }
}
