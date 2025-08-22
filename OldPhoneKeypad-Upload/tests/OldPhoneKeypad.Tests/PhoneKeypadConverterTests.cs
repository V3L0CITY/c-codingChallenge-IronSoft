using OldPhoneKeypad;
using Xunit;

namespace OldPhoneKeypad.Tests;

/// <summary>
/// Comprehensive test suite for the PhoneKeypadConverter class.
/// Tests cover basic functionality, edge cases, error conditions, and real-world scenarios.
/// </summary>
public class PhoneKeypadConverterTests
{
    #region Basic Functionality Tests

    [Theory]
    [InlineData("2#", "A")]
    [InlineData("22#", "B")]
    [InlineData("222#", "C")]
    [InlineData("3#", "D")]
    [InlineData("33#", "E")]
    [InlineData("333#", "F")]
    [InlineData("4#", "G")]
    [InlineData("44#", "H")]
    [InlineData("444#", "I")]
    [InlineData("5#", "J")]
    [InlineData("55#", "K")]
    [InlineData("555#", "L")]
    [InlineData("6#", "M")]
    [InlineData("66#", "N")]
    [InlineData("666#", "O")]
    [InlineData("7#", "P")]
    [InlineData("77#", "Q")]
    [InlineData("777#", "R")]
    [InlineData("7777#", "S")]
    [InlineData("8#", "T")]
    [InlineData("88#", "U")]
    [InlineData("888#", "V")]
    [InlineData("9#", "W")]
    [InlineData("99#", "X")]
    [InlineData("999#", "Y")]
    [InlineData("9999#", "Z")]
    public void OldPhonePad_SingleCharacter_ReturnsCorrectLetter(string input, string expected)
    {
        // Act
        var result = PhoneKeypadConverter.OldPhonePad(input);
        
        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void OldPhonePad_ProvidedExamples_ReturnsExpectedResults()
    {
        // Test all provided examples
        Assert.Equal("E", PhoneKeypadConverter.OldPhonePad("33#"));
        Assert.Equal("B", PhoneKeypadConverter.OldPhonePad("227*#"));
        Assert.Equal("HELLO", PhoneKeypadConverter.OldPhonePad("4433555 555666#"));
    }

    #endregion

    #region Space Separator Tests

    [Fact]
    public void OldPhonePad_SpaceSeparatedSameKey_ReturnsCorrectSequence()
    {
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("222 2 22#");
        
        // Assert
        Assert.Equal("CAB", result);
    }

    [Fact]
    public void OldPhonePad_MultipleSpaces_HandledCorrectly()
    {
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("22  33   44#");
        
        // Assert
        Assert.Equal("BEH", result);
    }

    [Fact]
    public void OldPhonePad_SpaceAtBeginning_HandledCorrectly()
    {
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad(" 22 33#");
        
        // Assert
        Assert.Equal("BE", result);
    }

    #endregion

    #region Backspace Tests

    [Fact]
    public void OldPhonePad_SingleBackspace_RemovesLastCharacter()
    {
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("2233*#");
        
        // Assert
        Assert.Equal("B", result);
    }

    [Fact]
    public void OldPhonePad_MultipleBackspaces_RemovesMultipleCharacters()
    {
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("222333444**#");
        
        // Assert
        Assert.Equal("C", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceOnEmptyString_DoesNothing()
    {
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("*#");
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceAfterSpace_RemovesCorrectCharacter()
    {
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("22 33*#");
        
        // Assert
        Assert.Equal("B", result);
    }

    #endregion

    #region Complex Scenarios

    [Fact]
    public void OldPhonePad_ComplexWord_ReturnsCorrectResult()
    {
        // Spelling "WORLD" = W(9) O(666) R(777) L(555) D(3)
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("9 666 777 555 3#");
        
        // Assert
        Assert.Equal("WORLD", result);
    }

    [Fact]
    public void OldPhonePad_WordWithBackspaceCorrection_ReturnsCorrectResult()
    {
        // Type "HELLO" but make a mistake and correct it
        // H(44) E(33) L(555) L(555) O(666) but type wrong letter and backspace
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("44 33 555 555 777*666#");
        
        // Assert
        Assert.Equal("HELLO", result);
    }

    [Fact]
    public void OldPhonePad_AllLettersOfAlphabet_ReturnsCorrectResult()
    {
        // Test a sequence that uses all letters A-Z
        var input = "2 22 222 3 33 333 4 44 444 5 55 555 6 66 666 7 77 777 7777 8 88 888 9 99 999 9999#";
        
        // Act
        var result = PhoneKeypadConverter.OldPhonePad(input);
        
        // Assert
        Assert.Equal("ABCDEFGHIJKLMNOPQRSTUVWXYZ", result);
    }

    #endregion

    #region Error Handling Tests

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void OldPhonePad_NullOrEmptyInput_ThrowsArgumentException(string input)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => PhoneKeypadConverter.OldPhonePad(input));
    }

    [Theory]
    [InlineData("22")]
    [InlineData("223")]
    [InlineData("22*")]
    public void OldPhonePad_InputWithoutSendKey_ThrowsArgumentException(string input)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => PhoneKeypadConverter.OldPhonePad(input));
        Assert.Contains("must end with '#'", exception.Message);
    }

    [Fact]
    public void OldPhonePad_OnlySendKey_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => PhoneKeypadConverter.OldPhonePad("#"));
        Assert.Contains("must contain more than just the '#'", exception.Message);
    }

    [Theory]
    [InlineData("1#")]
    [InlineData("0#")]
    [InlineData("a#")]
    [InlineData("!#")]
    public void OldPhonePad_InvalidKeys_ThrowsInvalidOperationException(string input)
    {
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => PhoneKeypadConverter.OldPhonePad(input));
    }

    [Theory]
    [InlineData("22222#")] // Too many presses for key 2 (only has ABC)
    [InlineData("77777#")] // Too many presses for key 7 (only has PQRS)
    [InlineData("99999#")] // Too many presses for key 9 (only has WXYZ)
    public void OldPhonePad_TooManyPresses_ThrowsInvalidOperationException(string input)
    {
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => PhoneKeypadConverter.OldPhonePad(input));
        Assert.Contains("Too many presses", exception.Message);
    }

    [Theory]
    [InlineData("23#", "AD")] // Mixed keys automatically split
    [InlineData("234#", "ADG")] // Multiple mixed keys automatically split
    public void OldPhonePad_MixedKeysInToken_AutomaticallySplit(string input, string expected)
    {
        // Act
        var result = PhoneKeypadConverter.OldPhonePad(input);
        
        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public void OldPhonePad_OnlyBackspaces_ReturnsEmptyString()
    {
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("***#");
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceMoreThanAvailable_ReturnsEmptyString()
    {
        // Type one character then backspace multiple times
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("2***#");
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_SpacesOnly_ReturnsEmptyString()
    {
        // Arrange & Act
        var result = PhoneKeypadConverter.OldPhonePad("   #");
        
        // Assert
        Assert.Equal("", result);
    }

    #endregion
}