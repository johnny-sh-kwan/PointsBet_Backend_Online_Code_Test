using PointsBet_Backend_Online_Code_Test;

namespace TestProject1;

public class UnitTest1
{
    [Fact]
    public void StringFormatter_DefaultSeparator_HappyPath()
    {
        // Arrange
        string[] people = ["Jim", "Sarah", "Tim"];
        string quote = "'";
        var expected = "'Jim', 'Sarah', 'Tim'";

        // Act
        var result = StringFormatter.ToCommaSeparatedList(people, quote);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void StringFormatter_DefaultSeparator_EmptyList()
    {
        // Arrange
        string[] people = [];
        string quote = "'";
        var expected = "";

        // Act
        var result = StringFormatter.ToCommaSeparatedList(people, quote);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void StringFormatter_DefaultSeparator_EmptyQuote()
    {
        // Arrange
        string[] people = ["Jim", "Sarah", "Tim"];
        string quote = "";
        var expected = "Jim, Sarah, Tim";

        // Act
        var result = StringFormatter.ToCommaSeparatedList(people, quote);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void StringFormatter_CustomSeparator_HappyPath()
    {
        // Arrange
        string[] people = ["Jim", "Sarah", "Tim"];
        string quote = "#";
        var expected = "#Jim# || #Sarah# || #Tim#";

        // Act
        var result = StringFormatter.ToCommaSeparatedList(people, quote, " || ");

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void StringFormatter_CustomSeparator_EmptyList()
    {
        // Arrange
        string[] people = [];
        string quote = "'";
        var expected = "";

        // Act
        var result = StringFormatter.ToCommaSeparatedList(people, quote, " || ");

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void StringFormatter_CustomSeparator_EmptyQuote()
    {
        // Arrange
        string[] people = ["Jim", "Sarah", "Tim"];
        string quote = "";
        var expected = "Jim || Sarah || Tim";

        // Act
        var result = StringFormatter.ToCommaSeparatedList(people, quote, " || ");

        // Assert
        Assert.Equal(expected, result);
    }
}
