---
name: comment-policy
description: Enforces minimal comment policy with English-only comments. Use when generating, editing, or reviewing code comments to ensure they follow project standards.
---

# Comment Policy

## Core Principles

When writing or editing code in this project:

1. **Comments must be in English** - all code comments should be written in English for consistency
2. **Minimize unnecessary comments** - avoid obvious, redundant, or narrating comments
3. **Only comment non-obvious intent** - explain WHY, not WHAT

## When to Comment

✅ **Write comments for:**
- Complex algorithms or business logic that isn't self-evident
- Non-obvious design decisions or trade-offs
- Workarounds for bugs or platform limitations
- Important constraints or invariants
- Public API documentation

❌ **Avoid comments for:**
- Narrating what the code does (e.g., "// Create a new instance")
- Obvious operations (e.g., "// Increment counter")
- Import statements (e.g., "// Import the module")
- Trivial function purposes (e.g., "// Returns the result")
- Simple variable declarations

## Examples

**Bad - unnecessary comments:**
```csharp
// Import the namespace
using System.Collections.Generic;

// Define the Account class
public class Account
{
    // Account ID
    public int Id { get; set; }
    
    // Account name
    public string Name { get; set; }
    
    // Calculate the balance
    public decimal CalculateBalance()
    {
        // Return the result
        return Debit - Credit;
    }
}
```

**Good - minimal, meaningful comments:**
```csharp
using System.Collections.Generic;

public class Account
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    // Balance = Debit - Credit (accounting convention for asset accounts)
    public decimal CalculateBalance()
    {
        return Debit - Credit;
    }
}
```

## During Code Generation

When generating new code:
- Start with zero comments
- Add comments only where the intent is truly non-obvious
- Ensure all comments are in English
- Keep comments brief and focused

## During Code Review

When reviewing code:
- Flag obvious/redundant comments for removal
- Flag non-English comments for translation
- Suggest comments only for genuinely complex logic
