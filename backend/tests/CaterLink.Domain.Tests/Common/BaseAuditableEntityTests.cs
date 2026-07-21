using CaterLink.Domain.Common;
using FluentAssertions;

namespace CaterLink.Domain.Tests.Common;

public class BaseAuditableEntityTests
{
    private sealed class TestEntity : BaseAuditableEntity
    {
    }

    [Fact]
    public void NewEntity_ShouldHaveNonEmptyId()
    {
        var entity = new TestEntity();

        entity.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void NewEntity_ShouldNotBeDeletedByDefault()
    {
        var entity = new TestEntity();

        entity.IsDeleted.Should().BeFalse();
        entity.DeletedAtUtc.Should().BeNull();
        entity.DeletedBy.Should().BeNull();
    }
}
