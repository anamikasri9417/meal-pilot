namespace MealPilot.Web.Authorization;

public static class Policies
{
    public const string CanSubmitBills = "CanSubmitBills";
    public const string CanViewOwnBills = "CanViewOwnBills";
    public const string CanViewAllBills = "CanViewAllBills";
    public const string CanApproveBills = "CanApproveBills";
}

public static class Roles
{
    public const string Employee = "Employee";
    public const string Manager  = "Manager";
}
