# Old Phone Keypad Text Converter

A production-ready C# implementation that simulates the text input functionality of old mobile phone keypads, converting multi-tap keypad sequences into readable text.

## Overview

This solution recreates the classic mobile phone text input experience where users pressed number keys multiple times to cycle through letters. For example, pressing "2" once gives "A", twice gives "B", and three times gives "C".

## Features

- **Multi-tap Input**: Convert keypad sequences to letters (2=A, 22=B, 222=C)
- **Space Separation**: Handle same-key sequences with space separators ("222 2" = "CA")
- **Backspace Support**: Remove characters using the asterisk (*) key
- **Input Validation**: Comprehensive error handling for invalid inputs
- **Production Ready**: Full test coverage, documentation, and robust error handling

## Quick Start

```csharp
using OldPhoneKeypad;

// Basic usage
string result = PhoneKeypadConverter.OldPhonePad("33#");        // Returns "E"
string hello = PhoneKeypadConverter.OldPhonePad("4433555 555666#"); // Returns "HELLO"
```

## Keypad Mapping

| Key | Letters | Example Usage |
|-----|---------|---------------|
| 2   | ABC     | 2="A", 22="B", 222="C" |
| 3   | DEF     | 3="D", 33="E", 333="F" |
| 4   | GHI     | 4="G", 44="H", 444="I" |
| 5   | JKL     | 5="J", 55="K", 555="L" |
| 6   | MNO     | 6="M", 66="N", 666="O" |
| 7   | PQRS    | 7="P", 77="Q", 777="R", 7777="S" |
| 8   | TUV     | 8="T", 88="U", 888="V" |
| 9   | WXYZ    | 9="W", 99="X", 999="Y", 9999="Z" |
| *   | Backspace | Removes the last character |
| #   | Send    | Marks the end of input (required) |

## Usage Examples

### Basic Letter Input
```csharp
PhoneKeypadConverter.OldPhonePad("2#");     // "A"
PhoneKeypadConverter.OldPhonePad("22#");    // "B" 
PhoneKeypadConverter.OldPhonePad("222#");   // "C"
```

### Same Key Sequences (Space Separated)
```csharp
PhoneKeypadConverter.OldPhonePad("222 2 22#");  // "CAB"
PhoneKeypadConverter.OldPhonePad("44 33#");     // "HE"
```

### Backspace Operations
```csharp
PhoneKeypadConverter.OldPhonePad("227*#");      // "B" (types "BA" then backspaces)
PhoneKeypadConverter.OldPhonePad("2233*#");     // "B" (types "BE" then backspaces)
```

### Complex Words
```csharp
PhoneKeypadConverter.OldPhonePad("4433555 555666#");  // "HELLO"
PhoneKeypadConverter.OldPhonePad("9 666 777 555 3#"); // "WORLD"
```

## Project Structure

```
OldPhoneKeypad/
├── src/
│   └── OldPhoneKeypad/
│       ├── PhoneKeypadConverter.cs    # Main implementation
│       └── OldPhoneKeypad.csproj      # Project file
├── tests/
│   └── OldPhoneKeypad.Tests/
│       ├── PhoneKeypadConverterTests.cs  # Comprehensive test suite
│       └── OldPhoneKeypad.Tests.csproj   # Test project file
├── OldPhoneKeypad.sln                 # Solution file
└── README.md                          # This file
```

## Building and Running

### Prerequisites
- .NET 8.0 SDK or later
- Any IDE that supports C# (Visual Studio, VS Code, Rider)

### Build the Solution
```bash
dotnet build
```

### Run Tests
```bash
dotnet test
```

### Run Tests with Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## API Reference

### PhoneKeypadConverter.OldPhonePad(string input)

Converts old phone keypad input into the corresponding text output.

**Parameters:**
- `input` (string): The keypad input sequence

**Returns:**
- `string`: The decoded text

**Exceptions:**
- `ArgumentException`: When input is null, empty, or doesn't end with '#'
- `InvalidOperationException`: When input contains invalid characters or sequences

**Input Format:**
- Digits 2-9: Letter keys (press multiple times to cycle through letters)
- Space: Separator to distinguish between consecutive presses of the same key
- *: Backspace (removes the last character)
- #: Send/End marker (must be at the end of input)

## Error Handling

The implementation includes comprehensive error handling:

- **Null/Empty Input**: Throws `ArgumentException`
- **Missing Send Key**: Input must end with '#'
- **Invalid Keys**: Only keys 2-9, *, space, and # are allowed
- **Too Many Presses**: Cannot exceed the number of letters on a key
- **Mixed Key Sequences**: All characters in a sequence must be the same key

## Testing

The solution includes extensive test coverage:

- **Basic Functionality**: All single character mappings
- **Complex Scenarios**: Multi-word inputs, corrections, full alphabet
- **Edge Cases**: Empty inputs, excessive backspaces, space handling
- **Error Conditions**: Invalid inputs, boundary conditions
- **Real-world Examples**: All provided challenge examples

Run the tests to verify functionality:
```bash
dotnet test --verbosity normal
```

## Design Decisions

### Architecture
- **Static Class**: Simple, stateless design appropriate for utility functions
- **Single Responsibility**: Each method has a clear, focused purpose
- **Immutable Operations**: No side effects, pure functions

### Error Handling Strategy
- **Fail Fast**: Validate inputs early and provide clear error messages
- **Specific Exceptions**: Use appropriate exception types for different error conditions
- **Defensive Programming**: Handle edge cases gracefully

### Performance Considerations
- **StringBuilder**: Efficient string building for result construction
- **Dictionary Lookup**: O(1) key mapping access
- **Single Pass Processing**: Tokenize and process in one iteration

## Contributing

This implementation follows C# coding standards and best practices:

- Comprehensive XML documentation
- Consistent naming conventions
- SOLID principles
- Extensive test coverage
- Clear separation of concerns

## License

This project is part of the Iron Software coding challenge.
