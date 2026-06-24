using EntityRuleEngine.Core;
using EntityRuleEngine.Engine;
using EntityRuleEngine.Entities;
using EntityRuleEngine.Exceptions;

namespace EntityRuleEngine.Setup;

public static class RuleRegistry
{
    public static void RegisterRules(RuleEngine engine)
    {
        engine.AddRule(new Rule(
            "OrderCustomerNameRequired",
            "Order",
            delegate(IEntity e)
            {
                OrderEntity o = (OrderEntity)e;
                if (string.IsNullOrWhiteSpace(o.CustomerName))
                {
                    throw new RuleViolationException("OrderCustomerNameRequired", "Customer name is required.");
                }
            }));

        engine.AddRule(new Rule(
            "OrderAmountRange",
            "Order",
            delegate(IEntity e)
            {
                OrderEntity o = (OrderEntity)e;
                if (o.Amount < 50m || o.Amount > 10000m)
                {
                    throw new RuleViolationException("OrderAmountRange", "Amount must be between 50 and 10000.");
                }
            }));

        engine.AddRule(new Rule(
            "EmployeeNameRequired",
            "Employee",
            delegate(IEntity e)
            {
                EmployeeEntity employee = (EmployeeEntity)e;
                if (string.IsNullOrWhiteSpace(employee.FullName))
                {
                    throw new RuleViolationException("EmployeeNameRequired", "Employee name is required.");
                }
            }));

        engine.AddRule(new Rule(
            "EmployeeSalaryRange",
            "Employee",
            delegate(IEntity e)
            {
                EmployeeEntity employee = (EmployeeEntity)e;
                if (employee.Salary < 500m || employee.Salary > 20000m)
                {
                    throw new RuleViolationException("EmployeeSalaryRange", "Salary must be between 500 and 20000.");
                }
            }));

        engine.AddRule(new Rule(
            "EmployeeVacationLimit",
            "Employee",
            delegate(IEntity e)
            {
                EmployeeEntity employee = (EmployeeEntity)e;
                if (employee.VacationDays < 0 || employee.VacationDays > 40)
                {
                    throw new RuleViolationException("EmployeeVacationLimit", "Vacation days must be 0..40.");
                }
            }));
    }
}
