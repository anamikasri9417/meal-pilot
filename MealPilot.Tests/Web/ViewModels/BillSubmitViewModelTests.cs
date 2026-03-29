using System.ComponentModel.DataAnnotations;
using MealPilot.Domain.Entities;
using MealPilot.Web.ViewModels;

namespace MealPilot.Tests.Web.ViewModels;

public class BillSubmitViewModelTests
{
    private static ValidationContext Ctx(BillSubmitViewModel m) => new(m);

    private static BillSubmitViewModel BaseValid()
    {
        return new BillSubmitViewModel
        {
            DateOfExpense = DateTime.Today,
            Amount        = 100m,
            VendorName    = "Cafeteria"
        };
    }

    [Fact]
    public void Validate_NoReceiptAndNoRetainedToken_YieldsReceiptError()
    {
        var m = BaseValid();
        var errors = m.Validate(Ctx(m)).ToList();
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(BillSubmitViewModel.Receipt)));
    }

    [Fact]
    public void Validate_RetainedTokenOnly_NoReceiptError()
    {
        var m = BaseValid();
        m.RetainedReceiptToken = "abcdabcdabcdabcdabcdabcdabcdabcd";
        var errors = m.Validate(Ctx(m)).Where(e => e.MemberNames.Contains(nameof(BillSubmitViewModel.Receipt))).ToList();
        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_FutureExpenseDate_Error()
    {
        var m = BaseValid();
        m.RetainedReceiptToken = "abcdabcdabcdabcdabcdabcdabcdabcd";
        m.DateOfExpense = DateTime.Today.AddDays(1);
        var errors = m.Validate(Ctx(m)).ToList();
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(BillSubmitViewModel.DateOfExpense)));
    }

    [Fact]
    public void Validate_ExpenseTooOld_Error()
    {
        var m = BaseValid();
        m.RetainedReceiptToken = "abcdabcdabcdabcdabcdabcdabcdabcd";
        m.DateOfExpense = DateTime.Today.AddDays(-(Bill.MaxBackDateDays + 1));
        var errors = m.Validate(Ctx(m)).ToList();
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(BillSubmitViewModel.DateOfExpense)));
    }
}
