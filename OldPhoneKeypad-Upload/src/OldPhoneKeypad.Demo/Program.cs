using OldPhoneKeypad;

namespace OldPhoneKeypad.Demo;

/// <summary>
/// Console application demonstrating the OldPhoneKeypad functionality.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Old Phone Keypad Text Converter Demo ===\n");
        
        // Display keypad mapping
        DisplayKeypadMapping();
        
        // Run provided examples
        RunProvidedExamples();
        
        // Interactive mode
        RunInteractiveMode();
    }
    
    private static void DisplayKeypadMapping()
    {
        Console.WriteLine("Keypad Mapping:");
        Console.WriteLine("2: ABC    3: DEF    4: GHI");
        Console.WriteLine("5: JKL    6: MNO    7: PQRS");
        Console.WriteLine("8: TUV    9: WXYZ");
        Console.WriteLine("*: Backspace    #: Send");
        Console.WriteLine("Space: Separator for same key sequences\n");
    }
    
    private static void RunProvidedExamples()
    {
        Console.WriteLine("=== Challenge Examples ===");
        
        var examples = new[]
        {
            ("33#", "E"),
            ("227*#", "B"),
            ("4433555 555666#", "HELLO"),
            ("8 88777444666*664#", "TURING") // Solving the mystery example
        };
        
        foreach (var (input, expected) in examples)
        {
            try
            {
                var result = PhoneKeypadConverter.OldPhonePad(input);
                var status = result == expected ? "✓" : "✗";
                Console.WriteLine($"{status} Input: \"{input}\" → Output: \"{result}\" (Expected: \"{expected}\")");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Input: \"{input}\" → Error: {ex.Message}");
            }
        }
        
        Console.WriteLine();
    }
    
    private static void RunInteractiveMode()
    {
        Console.WriteLine("=== Interactive Mode ===");
        Console.WriteLine("Enter keypad sequences (or 'quit' to exit):");
        Console.WriteLine("Example: 4433555 555666# → HELLO\n");
        
        while (true)
        {
            Console.Write("Input: ");
            var input = Console.ReadLine();
            
            if (string.IsNullOrEmpty(input) || input.ToLower() == "quit")
                break;
                
            try
            {
                var result = PhoneKeypadConverter.OldPhonePad(input);
                Console.WriteLine($"Output: \"{result}\"\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }
        
        Console.WriteLine("Thanks for trying the Old Phone Keypad converter!");
    }
}