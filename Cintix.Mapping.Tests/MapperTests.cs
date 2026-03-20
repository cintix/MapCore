using Xunit;
using FluentAssertions;
using Cintix.Mapping;


public class MapperTests
{
    public MapperTests()
    {
        MapCore.StrictMode = true;
    }

    [Fact]
    public void Should_map_simple_object()
    {
        // Arrange
        var source = new TestSource { Name = "Mix", Age = 42 };
        MapCore.Validate<TestSource, TestDest>();

        // Act
        var result = MapCore.Map<TestSource, TestDest>(source);

        // Assert
        result.Name.Should().Be("Mix");
        result.Age.Should().Be(42);
    }

    [Fact]
    public void Should_fail_on_missing_property()
    {
        // Arrange
        void Act() => MapCore.Validate<BadSource, TestDest>();

        // Act
        var ex = (Action)Act;

        // Assert
        ex.Should().Throw<System.InvalidOperationException>();
    }
}

public class TestSource { public string Name { get; set; } public int Age { get; set; } }
public class TestDest { public string Name { get; set; } public int Age { get; set; } }
public class BadSource { public string Name { get; set; } }