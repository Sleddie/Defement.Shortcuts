# Defement.Shortcuts

Defines types for storing keyboard shortcuts bound to application actions.  
Provides an interface for classes that expose their shortcuts as a dictionary.  

### Usage

#### `IShortcutsOwner` interface and `ShortcutsOwner` class

```csharp
using Defement.Shortcuts;

public partial class MyClass : IShortcutsOwner
{
    private ShortcutsOwner _shortcutsOwner;

    private ShortcutsOwner ShortcutsOwnerInstance
    {
        get
        {
            if (_shortcutsOwner is null)
                _shortcutsOwner = new ShortcutsOwner(CreateShortcuts());

            return _shortcutsOwner;
        }
    }

    /// <inheritdoc/>
    public ShortcutDictionary GetShortcuts() =>
        ShortcutsOwnerInstance.GetShortcuts();

    /// <inheritdoc/>
    public bool CheckKeyShortcut(InputKey key, InputModifierKey modifiers) =>
        ShortcutsOwnerInstance.CheckKeyShortcut(key, modifiers);

    /// <inheritdoc/>
    public bool CheckKeyShortcut(InputKeyShortcut keyShortcut) =>
        ShortcutsOwnerInstance.CheckKeyShortcut(keyShortcut);

    /// <inheritdoc/>
    public void InvokeCurrentKeyShortcut() =>
        ShortcutsOwnerInstance.InvokeCurrentKeyShortcut();

    /// <inheritdoc/>
    public bool InvokeKeyShortcut(InputKey key, InputModifierKey modifiers) =>
        ShortcutsOwnerInstance.InvokeKeyShortcut(key, modifiers);

    /// <inheritdoc/>
    public bool InvokeKeyShortcut(InputKeyShortcut keyShortcut)=>
        ShortcutsOwnerInstance.InvokeKeyShortcut(keyShortcut);

    private ShortcutDictionary CreateShortcuts()
    {
        // Shortcuts definition and collecting.
    }
}
```

#### `InputKeyShortcut` and `ShortcutInfo` classes

```csharp
using Defement.Shortcuts;

InputKeyShortcut myKeyShortcut1 = new InputKeyShortcut(InputKey.Down, InputModifierKey.Control | InputModifierKey.Shift);

Console.Writeline(myKeyShortcut1.ToDisplayString(false)); // Ctrl+Shift+Down
// or
Console.Writeline(myKeyShortcut1.ToDisplayString(true)); // Ctrl+⇧+↓

ShortcutInfo myShortcut1Info = new ShortcutInfo(
    "MyShortcut1",
    "App action #1",
    myKeyShortcut1);
myShortcut1Info.Invoked += Action1_Invoked;

Console.Writeline(myShortcut1Info.KeyShortcutString); // Ctrl+Shift+Down
// or
Console.Writeline(myShortcut1Info.KeyShortcutSymbolicString); // Ctrl+⇧+↓


private void Action1_Invoked(object sender, ShortcutInvokedEventArgs e)
{
    // Do something
}
```

---

### Target frameworks:

- .NET Standard 1.0
- .NET Standard 1.1
- .NET Standard 2.1
- .NET Framework 4.5
- .NET Framework 4.7.1
- .NET Core 1.0
- .NET Core 3.0
- .NET 5.0
- .NET 10.0

---

### License

Licensed under the MIT License. See [LICENSE.md](LICENSE.md) for details.  
