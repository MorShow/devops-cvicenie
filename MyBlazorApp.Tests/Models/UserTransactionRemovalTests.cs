using MyBlazorApp.DatabaseModel;
using Xunit;

namespace MyBlazorApp.Tests.Models;

public class UserTransactionRemovalTests
{
    [Fact]
    public void User_RemovingTransaction_IntentionalFailureDemo()
    {
        var user = new User();
        var transaction = new Transaction { Amount = -50m };
        user.Transactions.Add(transaction);

        user.Transactions.Remove(transaction);

        // Intentionally wrong to demonstrate a failing test: the actual count is 0.
        // Change the expected value to 0 to make this test pass.
        Assert.Equal(1, user.Transactions.Count);
    }
}
