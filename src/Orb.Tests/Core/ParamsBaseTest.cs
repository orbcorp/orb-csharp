using Orb.Core;
using Orb.Exceptions;

namespace Orb.Tests.Core;

public class ParamsBaseTest
{
    [Theory]
    [InlineData("a@b+c", "a@b+c")]
    [InlineData("a/b?c#d", "a%2Fb%3Fc%23d")]
    [InlineData("100%", "100%25")]
    [InlineData("a%2Fb c", "a%2Fb%20c")]
    [InlineData(".\n", ".%0A")]
    public void EscapePathParam_Works(string value, string expected) =>
        Assert.Equal(expected, ParamsBase.EscapePathParam(value));

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData("%2e%2E")]
    public void EscapePathParam_RejectsDotSegments(string value) =>
        Assert.Throws<OrbInvalidDataException>(() => ParamsBase.EscapePathParam(value));
}
