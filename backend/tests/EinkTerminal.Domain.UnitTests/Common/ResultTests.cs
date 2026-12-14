using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.UnitTests.Common;

public sealed class ResultTests
{
    [Test]
    [DisplayName("A successful result carries its value")]
    public async Task ASuccessfulResultCarriesItsValue()
    {
        Result<int> result = 42;

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value).IsEqualTo(42);
    }

    [Test]
    [DisplayName("A failed result carries its error")]
    public async Task AFailedResultCarriesItsError()
    {
        Result<int> result = Error.NotFound("thing.not_found", "The thing was not found.");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.NotFound);
        await Assert.That(() => result.Value).Throws<InvalidOperationException>();
    }
}
