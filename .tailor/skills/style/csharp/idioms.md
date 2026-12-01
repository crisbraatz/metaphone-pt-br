# C# idioms

## Name the type when the initializer hides it

Avoid:

```csharp
var comparison = ChooseComparison();
```

Prefer:

```csharp
StringComparison comparison = ChooseComparison();
```

## Handle a special case before the main path

Avoid:

```csharp
if (value.Length > 0)
{
    return ContainsMarker(value);
}

return false;
```

Prefer:

```csharp
if (value.Length == 0)
{
    return false;
}

return ContainsMarker(value);
```

## Group private state by lifetime

Avoid:

```csharp
private string input;
private static string separator;
```

Prefer:

```csharp
private readonly string _input;
private static readonly string s_separator;
```
