using System.Text;

namespace OldPhoneKeypad;

/// <summary>
/// Provides functionality to convert old mobile phone keypad input sequences into text.
/// Simulates the multi-tap text input method used on traditional mobile phones.
/// </summary>
public static class PhoneKeypadConverter
{
    /// <summary>
    /// Mapping of keypad numbers to their corresponding letters.
    /// Each key can produce multiple characters based on the number of consecutive presses.
    /// </summary>
    private static readonly Dictionary<char, string> KeypadMapping = new()
    {
        { '2', "ABC" },
        { '3', "DEF" },
        { '4', "GHI" },
        { '5', "JKL" },
        { '6', "MNO" },
        { '7', "PQRS" },
        { '8', "TUV" },
        { '9', "WXYZ" }
    };

    /// <summary>
    /// Converts old phone keypad input into the corresponding text output.
    /// </summary>
    /// <param name="input">
    /// The keypad input string containing:
    /// - Digits 2-9: Letter keys (press multiple times to cycle through letters)
    /// - Space: Separator to distinguish between consecutive presses of the same key
    /// - *: Backspace (removes the last character)
    /// - #: Send/End marker (must be at the end of input)
    /// </param>
    /// <returns>The decoded text string</returns>
    /// <exception cref="ArgumentException">Thrown when input is null, empty, or doesn't end with '#'</exception>
    /// <exception cref="InvalidOperationException">Thrown when input contains invalid characters or sequences</exception>
    /// <example>
    /// <code>
    /// OldPhonePad("33#") => "E"
    /// OldPhonePad("227*#") => "B" 
    /// OldPhonePad("4433555 555666#") => "HELLO"
    /// </code>
    /// </example>
    public static string OldPhonePad(string input)
    {
        ValidateInput(input);
        
        // Remove the trailing '#' for processing
        var processableInput = input[..^1];
        var result = new StringBuilder();
        var tokens = TokenizeInput(processableInput);
        
        foreach (var token in tokens)
        {
            ProcessToken(token, result);
        }
        
        return result.ToString();
    }

    /// <summary>
    /// Validates the input string to ensure it meets the expected format.
    /// </summary>
    private static void ValidateInput(string input)
    {
        if (string.IsNullOrEmpty(input))
            throw new ArgumentException("Input cannot be null or empty.", nameof(input));
            
        if (!input.EndsWith('#'))
            throw new ArgumentException("Input must end with '#' (send key).", nameof(input));
            
        if (input.Length == 1)
            throw new ArgumentException("Input must contain more than just the '#' character.", nameof(input));
    }

    /// <summary>
    /// Tokenizes the input string into processable segments.
    /// Splits on spaces, key changes, and handles backspace operations.
    /// </summary>
    private static List<string> TokenizeInput(string input)
    {
        var tokens = new List<string>();
        var currentToken = new StringBuilder();
        char? lastKey = null;
        
        foreach (char c in input)
        {
            if (c == ' ')
            {
                if (currentToken.Length > 0)
                {
                    tokens.Add(currentToken.ToString());
                    currentToken.Clear();
                    lastKey = null;
                }
            }
            else if (c == '*')
            {
                if (currentToken.Length > 0)
                {
                    tokens.Add(currentToken.ToString());
                    currentToken.Clear();
                }
                tokens.Add("*");
                lastKey = null;
            }
            else if (KeypadMapping.ContainsKey(c))
            {
                // If this is a different key than the last one, start a new token
                if (lastKey.HasValue && lastKey != c)
                {
                    tokens.Add(currentToken.ToString());
                    currentToken.Clear();
                }
                currentToken.Append(c);
                lastKey = c;
            }
            else
            {
                throw new InvalidOperationException($"Invalid character '{c}' in input.");
            }
        }
        
        if (currentToken.Length > 0)
        {
            tokens.Add(currentToken.ToString());
        }
        
        return tokens;
    }

    /// <summary>
    /// Processes a single token and updates the result accordingly.
    /// </summary>
    private static void ProcessToken(string token, StringBuilder result)
    {
        if (token == "*")
        {
            // Backspace: remove the last character if present
            if (result.Length > 0)
            {
                result.Length--;
            }
            return;
        }

        if (string.IsNullOrEmpty(token))
            return;

        // Validate that all characters in the token are the same and valid
        char key = token[0];
        
        if (!KeypadMapping.ContainsKey(key))
        {
            throw new InvalidOperationException($"Invalid key '{key}'. Only keys 2-9 are supported.");
        }

        // Ensure all characters in the token are the same
        if (token.Any(c => c != key))
        {
            throw new InvalidOperationException($"Invalid token '{token}'. All characters in a sequence must be the same key.");
        }

        int pressCount = token.Length;
        string availableChars = KeypadMapping[key];
        
        if (pressCount > availableChars.Length)
        {
            throw new InvalidOperationException($"Too many presses for key '{key}'. Maximum is {availableChars.Length}.");
        }

        // Get the character at the specified position (1-based indexing)
        char selectedChar = availableChars[pressCount - 1];
        result.Append(selectedChar);
    }
}