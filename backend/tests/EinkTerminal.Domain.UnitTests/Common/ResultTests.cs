using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.UnitTests.Common;

public sealed class ResultTests
{
    [Test]
    public async Task A_successful_result_carries_its_value()
    {
        Result<int> result = 42;

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value).IsEqualTo(42);
    }

    [Test]
    public async Task A_failed_result_carries_its_error()
    {
        Result<int> result = Error.NotFound("thing.not_found", "The thing was not found.");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.NotFound);
        await Assert.That(() => result.Value).Throws<InvalidOperationException>();
    }
}
