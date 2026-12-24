# PointersAndWorkaroundsVB

*__Not just a pointer library, but a full comprehensive library tailored for VB.NET__*.

> **Version 1.0.6** fixes a critical `DoWithStruct` issue and additional memory-safety and validation defects. Features introduced in 1.0.5 include mathematical extensions for `VBMath`, generic `Interaction.Switch` pattern matching, and the `Maybe<T>` and `Either<TLeft, TRight>` functional types. **Version 1.0.5 has a broken `DoWithStruct` implementation; upgrade to 1.0.6.**

This NuGet package provides VB.NET developers with C#-like features including safe pointer operations, **functional programming utilities**, **tuple deconstruction**, **workarounds for VB.NET limitations**, **parameter validation**, and additional mathematical helpers.

The library aims to bridge the gap between VB.NET and C# features, enabling VB.NET developers to make full use of **modern programming features** while maintaining the safety and simplicity of the VB.NET language.

## Requirements

- **[.NET 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)**, **[.NET 10.0](https://dotnet.microsoft.com/download/dotnet/10.0)** or later
- **VB.NET** projects
- **Unsafe code** permission (automatically enabled)

## Features

### 🔧 Pointer Operations
- **Safe pointer management** for VB.NET developers
- **Enhanced MemoryBlock class** with zero-initialization, span support, and array copying
- **Typed pointers** with bounds checking
- **Array pinning** to prevent GC movement
- **Memory block creation** from existing pointers

### 🧮 Functional Programming
- **Pattern matching** expressions
- **Generic `Interaction.Switch`** for evaluating predicates against output values
- **Function composition** and method chaining
- **Memoization** for expensive computations
- **Currying** and partial function application
- **Pipeline operators** for fluent APIs
- **`Maybe<T>`** for safer null handling
- **`Either<TLeft, TRight>`** for representing success or error values

### 📐 Mathematical Extensions
- **`Lerp`** and **`InverseLerp`** for linear interpolation
- **`Remap`** and **`Clamp`** for range calculations
- **`SmoothStep`** for smooth interpolation
- **`MoveTowards`** for step-limited value movement
- **Single- and double-precision overloads** for each helper

### 🔄 Workarounds
- **Value swapping** with reference parameters
- **Assignments with return values**
- **Type matching** utilities
- **Async iteration** with loop control
- **MakeAsyncEnumerable** for converting iterator functions to async enumerables
- **Safe array slicing** with bounds checking
- **Loop signal control** for fine-grained iteration control
- **`DoWith` extension method** to perform actions with a value (see [Quick Start → Workarounds](#workarounds); note that VB.NET Structure values must be **updated manually** in the callback)
- **`DoWithStruct` extension method** to update a structure value from inside an action

### ✅ Parameter Validation
- **Declarative validation** using attributes
- **Multiple validation rules** including null, empty, numeric, string validation
- **Custom constraints** like length ranges, value ranges, regex patterns
- **Built-in validators** for email, URL, and common patterns
- **Reflection-based validation** when explicitly invoked

### 📦 Tuple Deconstruction
- **Value tuple extensions** for VB.NET
- **Deconstruction helpers** for 2-5 element tuples
- **Type-safe tuple operations**

### 📐 Type Size Constants
- **`SizeOf` static class** provides compile-time constants for common CLI types
- **Cross-platform type size** calculations
- **Memory layout planning** and buffer calculations

## Installation

```bash
# Package Manager
Install-Package PointersAndWorkaroundsVB

# .NET CLI
dotnet add package PointersAndWorkaroundsVB

# Package Reference
<PackageReference Include="PointersAndWorkaroundsVB" Version="1.0.6" />
```

## Quick Start

### Pointer Operations

```vb
Imports PointersAndWorkaroundsVB

' Create a pointer from an array
Dim numbers() As Integer = {1, 2, 3, 4, 5}
Using ptr = Pointer.Create(numbers)
    ' Access elements safely while the array remains pinned.
    For i As Integer = 0 To Pointer.UBound(ptr)
        Console.WriteLine(ptr(i))
    Next
End Using

' Memory block allocation
Using memoryBlock As New MemoryBlock(1024)
    ' Use the memory block for unmanaged operations
    Dim intPtr = memoryBlock.AsPointer(Of Integer)(256)
    ' ... work with the pointer
End Using
```

### Functional Programming

```vb
Imports PointersAndWorkaroundsVB

' Value-based pattern matching
Dim result = (3.5F).PatternMatch(
    (Function(x) x < 0, "Negative"),
    (Function(x) x = 0, "Zero"),
    (Function(x) x > 0, "Positive")
)

' Pattern matching with mapper function
Dim someObj As Object = 42.6F
Dim typeResult = someObj.PatternMatch(
    (Function(x) TypeOf x Is Integer, Function(x) $"Integer: {x}"),
    (Function(x) TypeOf x Is Single, Function(x) $"Single: {x}"),
    (Function(x) TypeOf x Is Double, Function(x) $"Double: {x}"),
    (Function(x) True, Function(x) $"Other: {x}")
)

' Function composition
Dim transform = (Function(x As Integer) x).Compose(
    Function(n) n * 2,
    Function(n) n + 1
)

' Memoization
Dim expensiveFunction = Function(x As Integer)
    ' Expensive computation here
    Return x * x
End Function

Dim memoized = expensiveFunction.Memoize()

' Generic switch for the first predicate that returns True
Dim hour = Date.Now.Hour
Dim label = Interaction.Switch(
    (hour < 12, "Morning"),
    (hour < 18, "Afternoon"),
    (True, "Evening")
)

' Optional-value and success/error types
Dim maybeName As Maybe(Of String) = Maybe(Of String).Some("Alice")
Dim name = maybeName.GetValueOrDefault("Unknown")

Dim result As Either(Of String, Integer) = 42
Dim message = result.Match(
    Function(errorMessage) $"Error: {errorMessage}",
    Function(value) $"Value: {value}"
)
```

### Mathematical Extensions

```vb
Imports Microsoft.VisualBasic
Imports PointersAndWorkaroundsVB

' Linear interpolation and inverse interpolation
Dim midpoint As Single = VBMath.Lerp(10.0F, 20.0F, 0.5F)
Dim factor As Double = VBMath.InverseLerp(10.0D, 20.0D, 15.0D)

' Range remapping and clamping
Dim remapped As Double = VBMath.Remap(50.0D, (0.0D, 100.0D), (-1.0D, 1.0D))
Dim clamped As Single = VBMath.Clamp(midpoint, 0.0F, 1.0F)

' Smooth interpolation and bounded movement
Dim smooth As Double = VBMath.SmoothStep(0.75D, 0.0D, 1.0D)
Dim moved As Double = VBMath.MoveTowards(10.0D, 20.0D, 3.0D)
```

### Workarounds

```vb
Imports PointersAndWorkaroundsVB

' Value swapping
Dim a = 10, b = 20
Workarounds.Swap(a, b)

' Assignment with return value
Dim value = Workarounds.Assign(a, 42)

' Type matching
If Workarounds.TryMatchType(someObject, value) Then
    ' Use the typed value
End If

' Safe array slicing
Dim original As Integer() = {1, 2, 3, 4, 5}
Dim slice = Workarounds.Slice(original, 1, 3)

' Loop control with LoopSignal
Dim numbers() As Integer = {1, 2, 3, 4, 5}
Dim asyncNums = Await Workarounds.MakeAsyncEnumerable(
    Iterator Function()
        For Each n In numbers
            Yield n
        Next
    End Function)

Await asyncNums.ForEachAsync(Function(num)
    If num = 3 Then Return LoopSignal.Continue ' Skip 3
    If num = 5 Then Return LoopSignal.Break     ' Stop at 5
    Console.WriteLine(num)
    Return LoopSignal.Normal
End Function)

' New in 1.0.4: `DoWith` extension method to perform actions with a value.
' Important: VB.NET Structure values must be updated manually in the callback;
'            Classes are not affected, however.
Dim myVector As New Vector2(3, 5)  ' from `System.Numerics` namespace
myVector.DoWith(Sub(vec)
                    vec += New Vector2(1, 2)
                    Console.WriteLine($"Coordinate: {vec}")
                    myVector = vec  ' Update the vector value
                End Sub)
' Extra note: If you want to keep the original value, no need to update it.

' `DoWithStruct` passes the original structure by reference to the callback.
Dim position As New Vector2(3, 5)
' VB's ByRef lambda parameter lets the callback update the original structure.
position.DoWithStruct(Sub(ByRef vec As Vector2)
                          vec += New Vector2(1, 2)
                      End Sub)
' position is now (4, 7)
```

### Enhanced MemoryBlock Features

```vb
Imports PointersAndWorkaroundsVB

' Create memory block with zero initialization
Using memoryBlock As New MemoryBlock(1024, initMemoryToZero:=True)
    ' Copy data from managed array
    Dim sourceData() As Integer = {1, 2, 3, 4, 5}
    memoryBlock.CopyFrom(sourceData)
    
    ' Work with spans for safe access
    Dim span = memoryBlock.AsSpan(Of Integer)(5)
    For i As Integer = 0 To span.Length - 1
        span(i) *= 2 ' Modify data through span
    Next i
    
    ' Copy data back to managed array
    Dim resultData(4) As Integer
    memoryBlock.CopyTo(resultData)
End Using

' Create memory block from existing pointer (advanced usage)
Using existingPtr As Pointer(Of Integer) = GetSomePointer()
    ' This is a non-owning view; keep existingPtr alive until the view is disposed.
    Using referencedBlock = MemoryBlock.FromPointer(existingPtr, existingPtr.Length * existingPtr.ElementSize)
        ' ... then work with the referenced block
    End Using
End Using
```

### Async Enumerable Support

```vb
Imports PointersAndWorkaroundsVB

' Convert iterator function to async enumerable (for .NET 8.0 & .NET 9.0)
' NOTE: For .NET 10.0, DO NOT USE the `Await` keyword.
Dim asyncNumbers = Await Workarounds.MakeAsyncEnumerable(
    Iterator Function()
        For i = 1 To 10 : Yield i : Next i
    End Function)

' Use with async iteration
Await asyncNumbers.ForEachAsync(Function(num)
    Console.WriteLine($"Processing number: {num}")
    Return LoopSignal.Normal
End Function)
```

### Parameter Validation

```vb
Imports PointersAndWorkaroundsVB

' Simple parameter validation using attributes
Public Sub ProcessUser(
    <ValidateParam(ValidationRule.NotNullOrEmpty)> username As String,
    <ValidateParam(ValidationRule.Email)> email As String,
    <ValidateParam(ValidationRule.AlwaysPositive)> age As Integer)
    ' Call ParameterValidation.ValidateParameters explicitly to validate arguments.
    Console.WriteLine($"Processing user: {username}, {email}, {age}")
End Sub

' Advanced validation with custom constraints
Public Sub ProcessData(
    <ValidateParam(ValidationRule.NotNullOrEmpty, MinLength:=3, MaxLength:=50)> name As String,
    <ValidateParam(ValidationRule.AlwaysPositive, MinValue:=18, MaxValue:=120)> age As Integer,
    <ValidateParam(ValidationRule.Url)> website As String)
    ' Call ParameterValidation.ValidateParameters explicitly to validate arguments.
    Console.WriteLine($"Processing: {name}, {age}, {website}")
End Sub

' Manual validation using ParameterValidation
Public Sub ValidateManually(value As String)
    ParameterValidation.Validate(
        value,
        ValidationRule.NotNullOrWhitespace,
        "value",
        minLength:=5,
        maxLength:=100
    )
    ' Continue with validated value
End Sub

' Validate all parameters of a method using reflection
Public Sub ValidateMethodParameters()
    Dim methodInfo = GetType(MyClass).GetMethod("ProcessUser")
    Dim parameters = {"john_doe", "john@example.com", 25}
    
    ParameterValidation.ValidateParameters(methodInfo, parameters)
    ' This explicit call applies the parameter attributes.
End Sub

' Combined validation rules
Public Sub ProcessComplexData(
    <ValidateParam(ValidationRule.NotNullOrEmpty Or ValidationRule.NotWhitespace, 
                  MinLength:=5, MaxLength:=100)> description As String,
    <ValidateParam(ValidationRule.AlwaysPositive, 
                  MinValue:=0, MaxValue:=100)> percentage As Double,
    <ValidateParam(ValidationRule.Finite)> measurement As Double)
    ' The combined constraints are applied when validation is invoked.
    Console.WriteLine($"Processing: {description}, {percentage}%, {measurement}")
End Sub
```

### Tuple Deconstruction

```vb
Option Strict On
Option Infer On
Imports PointersAndWorkaroundsVB

Dim person = ("John", "Doe", 30)
' Deconstruct the tuple (ideal syntax, currently not supported)
'Dim (firstName, lastName, age) = person

' It is REALISTIC to write:
Dim firstName As String, lastName As String, age As Integer
person.Deconstruct(firstName, lastName, age)
```

### Type Size Constants

```vb
Imports PointersAndWorkaroundsVB

' Calculate buffer sizes for data structures
Dim bufferSize As Integer = SizeOf.Integer + (SizeOf.Double * 10) + SizeOf.Boolean

' Calculate memory layout
Dim structSize As Integer = SizeOf.Integer + SizeOf.Long + SizeOf.Char

' Use in unsafe code scenarios
Using memory As New MemoryBlock(SizeOf.Integer * 100)
    ' Allocate space for 100 integers
End Using

' Binary serialization helpers
Dim floatCount As Integer = totalBytes \ SizeOf.Single
Dim doubleCount As Integer = totalBytes \ SizeOf.Double
```

### Loop Signal Control

```vb
Imports PointersAndWorkaroundsVB

' LoopSignal provides fine-grained control over async iterations:
' - Normal: Continue with normal iteration
' - Continue: Skip to next iteration
' - Break: Exit the loop immediately

Await someAsyncEnumerable.ForEachAsync(Function(item)
    If ShouldSkip(item) Then Return LoopSignal.Continue
    If ShouldStop(item) Then Return LoopSignal.Break
    Process(item)
    Return LoopSignal.Normal
End Function)
```

## API Reference

### LoopSignal Enum
- `LoopSignal.Normal` - Continue with normal iteration behavior
- `LoopSignal.Continue` - Skip to next iteration immediately
- `LoopSignal.Break` - Exit the loop immediately

### SizeOf Class
Static class providing compile-time constants for CLI type sizes (in bytes):

| Constant | Type | Size (bytes) |
|----------|------|--------------|
| `SizeOf.Integer` | Int32 | 4 |
| `SizeOf.UInteger` | UInt32 | 4 |
| `SizeOf.Long` | Int64 | 8 |
| `SizeOf.ULong` | UInt64 | 8 |
| `SizeOf.Short` | Int16 | 2 |
| `SizeOf.UShort` | UInt16 | 2 |
| `SizeOf.Byte` | Byte | 1 |
| `SizeOf.SByte` | SByte | 1 |
| `SizeOf.Single` | Single (float) | 4 |
| `SizeOf.Double` | Double | 8 |
| `SizeOf.Decimal` | Decimal | 16 |
| `SizeOf.Char` | Char | 2 |
| `SizeOf.Boolean` | Boolean | 1 |

### Pointer Class
- `Pointer.Create(array)` - Create a typed pointer from an array; it remains pinned until disposed
- `Pointer.UBound(ptr)` - Get the upper bound of a pointer
- `Pointer<T>` - Generic pointer class with indexer access
- `Pointer<T>.Offset(offset)` - Create a bounded view tied to the source pointer's lifetime

### MemoryBlock Class
- `MemoryBlock(sizeInBytes, initMemoryToZero)` - Allocate unmanaged memory with optional zero initialization
- `MemoryBlock.Allocate<T>(elementCount)` - Type-safe allocation
- `MemoryBlock.FromPointer<T>(pointer, sizeInBytes)` - Create a non-owning view over an existing pointer; disposing the view does not free the pointer's memory
- `AsPointer<T>(elementCount)` - Create typed pointer from memory block
- `Fill(byte)` / `Fill<T>(T)` - Fill memory with byte or typed value
- `CopyFrom<T>(array)` - Copy data from managed array to memory block
- `CopyTo<T>(array)` - Copy data from memory block to managed array
- `AsSpan<T>(elementCount)` - Create span for safe memory access
- `AsReadOnlySpan<T>(elementCount)` - Create read-only span for safe memory access

### Workarounds Module
- `Swap(ref T, ref T)` - Swap two values of any type
- `Assign(ref T, T)` - Assign with return value (enables chained assignments)
- `TryMatchType(object, out T)` - Type-safe pattern matching
- `MakeAsyncEnumerable(enumerableFunc)` - Convert iterator function to async enumerable
- `ForEachAsync` - Async iteration with loop control signals
- `Slice(array, start, end)` - Safe array slicing with bounds checking
- `Slice(list, start, end)` - Safe list slicing with bounds checking
- `DoWith(value, action)` - Perform an action with a class or an already-copied structure value
- `DoWithStruct(ref value, action)` - Pass the original structure by reference to the action

### VBMathExtensions Module
- `VBMath.Lerp(left, right, factor)` - Linearly interpolate `Single` or `Double` values
- `VBMath.InverseLerp(left, right, factor)` - Calculate the interpolation factor for a value
- `VBMath.Remap(value, originalRange, targetRange)` - Remap a value between ranges
- `VBMath.Clamp(value, minimum, maximum)` - Constrain a value to a range
- `VBMath.SmoothStep(value, lower, upper)` - Smoothly interpolate within a range
- `VBMath.MoveTowards(current, target, maxDelta)` - Move toward a target without exceeding the maximum delta

### Parameter Validation APIs
- `ValidateParamAttribute` - Declarative parameter validation using attributes
- `ValidationRule` - Enum with validation rules (NotNull, NotEmpty, AlwaysPositive, Email, Url, etc.)
- `ParameterValidation.ValidateParameters(method, values)` - Validate all method parameters using reflection
- `ParameterValidation.Validate(value, rules, ...)` - Manual parameter validation
- Custom constraints: `MinLength`, `MaxLength`, `MinValue`, `MaxValue`, `RegexPattern`

**Parameter Validation Rules (as in `ValidationRule` enum):**
- `NotNull` - Parameter must not be null
- `NotEqualToZero` - Parameter must not be zero
- `NonNegative` - Parameter must be >= 0
- `NonPositive` - Parameter must be <= 0
- `AlwaysPositive` - Parameter must be > 0
- `AlwaysNegative` - Parameter must be < 0
- `NotEmpty` - Parameter must not be empty (strings/collections)
- `NotNullOrEmpty` - Not null and not empty
- `NotWhitespace` - Parameter must not be whitespace (strings)
- `NotNullOrWhitespace` - Not null, not empty, not whitespace
- `NotDefault` - Parameter must not be default value for its type
- `NotNaN` - Parameter must not be NaN (floating-point)
- `Finite` - Parameter must be finite (not NaN or infinity)
- `Email` - Parameter must be valid email address
- `Url` - Parameter must be valid URL

### FunctionalExtensions Module
- `PatternMatch` - Pattern matching expressions with predicate-result pairs or predicate-mapper pairs
- `Interaction.Switch(predicateResultPairs)` - VB.NET-friendly generic switch returning the first matching result
- `Compose` - Function composition for chaining transformations
- `Memoize` - Function memoization for caching expensive computations
- `Curry` - Partial function application (currying)
- `Pipe` - Pipeline operator simulation for fluent method chaining

### Maybe and Either Types
- `Maybe(Of T)` - Represents an optional value with `HasValue`, `Value`, `GetValueOrDefault`, and `Map`
- `Maybe(Of T).Some(value)` - Create a Maybe containing a value
- `Maybe(Of T).None()` - Create an empty Maybe
- `Either(Of TLeft, TRight)` - Represents either a left/error value or right/success value
- `Either(Of TLeft, TRight).FromLeft(value)` / `.FromRight(value)` - Select a branch explicitly, including when both types match
- `Either.Match(leftMapper, rightMapper)` - Map the left or right branch to a result

### ValueTupleExtensions Module
- `Deconstruct` - Deconstruction methods for 2-5 element tuples

## Advanced Usage

### Combining Functional Extensions with Workarounds

```vb
Imports PointersAndWorkaroundsVB

' Compose multiple operations with pattern matching
Dim result = 42.5F _
    .Pipe(Function(x) x * 2) _
    .PatternMatch(
        (Function(x) x < 0, "Negative"),
        (Function(x) x >= 0 AndAlso x < 100, "Small"),
        (Function(x) x >= 100, "Large")
    )
```

### Using SizeOf for Binary Protocol Implementation

```vb
Imports PointersAndWorkaroundsVB

' Calculate exact message size for a protocol
Dim messageSize As Integer =
    SizeOf.Integer +          ' Message ID
    SizeOf.Integer +          ' Timestamp
    SizeOf.Integer +          ' Payload length
    payload.Length * SizeOf.Byte  ' Actual payload

' Allocate appropriate buffer
Using buffer As New MemoryBlock(messageSize, initMemoryToZero:=True)
    ' ... write message fields
End Using
```

### Advanced Async Iteration Patterns

```vb
Imports PointersAndWorkaroundsVB

' Batch processing with early termination
Await largeDataset.ToAsyncEnumerable().ForEachAsync(Function(item)
    If Not IsValid(item) Then Return LoopSignal.Continue
    ProcessBatch(item)
    batchCount += 1
    If batchCount >= maxBatchSize Then Return LoopSignal.Break
    Return LoopSignal.Normal
End Function)
```

### Tuple Deconstruction in Complex Scenarios

```vb
Option Strict On
Option Infer On
Imports PointersAndWorkaroundsVB

' Multiple tuple deconstruction
Dim record = ("Alice", "Johnson", 28, "NYC", 50000D)
Dim firstName, lastName, city As String
Dim age As Integer
Dim salary As Double

record.Deconstruct(firstName, lastName, age, city, salary)

' Useful for swapping tuple values
Dim pair = (100, 200)
Dim a, b As Integer
pair.Deconstruct(a, b)
Workarounds.Swap(a, b) ' Now a=200, b=100
```

## Contributing

Contributions are welcome! Please feel free to submit issues, feature requests, or pull requests.

## Support

If you encounter any issues or have questions, please open an issue on the [GitHub repository](https://github.com/Pac-Dessert1436/PointersAndWorkaroundsVB).

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.