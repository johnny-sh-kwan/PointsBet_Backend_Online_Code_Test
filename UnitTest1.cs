using PointsBet_Backend_Online_Code_Test;

namespace TestProject1;

public class UnitTest1
{
    [Fact]
    public void StringFormatter_FormatsStringCorrectly()
    {
        // Arrange
        string[] people = ["Jim", "Sarah", "Tim"];
        string quote = "!!";
        var expected = "!!Jim!!, !!Sarah!!, !!Tim!!";

        // Act
        var result = StringFormatter.ToCommaSepatatedList(people, quote);

        // Assert
        Assert.Equal(expected, result);
    }
}
