using Xunit;

public class StringHelper
{
    public bool IsPalindrome(string input)
    {
        var reversed = new string(input.Reverse().ToArray());
        return input == reversed;
    }
}

public class StringHelperTests
{
    [Theory]
    [InlineData("madam", true)]
    [InlineData("racecar", true)]
    [InlineData("hello", false)]
    [InlineData("abcba", true)]
    public void IsPalindrome_ShouldWorkForVariousInputs(string input, bool expected)
    {
        var helper = new StringHelper();
        var result = helper.IsPalindrome(input);
        Assert.Equal(expected, result);
    }
}
