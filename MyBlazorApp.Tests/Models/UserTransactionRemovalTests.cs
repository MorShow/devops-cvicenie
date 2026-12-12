using MyBlazorApp.DatabaseModel;
using Xunit;

namespace MyBlazorApp.Tests.Models;

public class UserTransactionRemovalTests
{
    [Fact]
    public void User_RemovingTransaction_ShouldRemoveOnlySelectedTransaction()
    {
        var user = new User();
        var transactionToRemove = new Transaction { Id = 1, Amount = -50m };
        var transactionToKeep = new Transaction { Id = 2, Amount = 100m };
        user.Transactions.Add(transactionToRemove);
        user.Transactions.Add(transactionToKeep);

        var removed = user.Transactions.Remove(transactionToRemove);

        Assert.True(removed);
        Assert.DoesNotContain(transactionToRemove, user.Transactions);
        Assert.Same(transactionToKeep, Assert.Single(user.Transactions));
    }
}
