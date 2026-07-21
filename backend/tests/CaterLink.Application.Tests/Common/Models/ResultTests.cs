using CaterLink.Application.Common.Models;
using FluentAssertions;

namespace CaterLink.Application.Tests.Common.Models;

public class ResultTests
{
    [Fact]
    public void Success_ShouldHaveNoErrors()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Failure_ShouldContainProvidedError()
    {
        var result = Result.Failure("Something went wrong.");

        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().ContainSingle().Which.Should().Be("Something went wrong.");
    }

    [Fact]
    public void GenericSuccess_ShouldExposeValue()
    {
        var result = Result<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void GenericFailure_ShouldNotExposeValue()
    {
        var result = Result<int>.Failure("invalid");

        result.IsFailure.Should().BeTrue();
        result.Value.Should().Be(0);
    }
}
