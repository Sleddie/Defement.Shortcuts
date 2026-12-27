using System;

namespace Defement.Shortcuts
{
    /// <summary>Represents a combination of <see cref="InputKey"/> and <see cref="InputModifierKey"/>s.</summary>
    public partial class InputKeyShortcut : IEquatable<InputKeyShortcut>, IComparable<InputKeyShortcut>
    {
        /// <summary>Initializes a new instance of a combination of the specified key and mdofiers.</summary>
        /// <param name="key">The main key of the combination.</param>
        /// <param name="modifiers">The modifier keys of the combination.</param>
        public InputKeyShortcut(InputKey key, InputModifierKey modifiers = InputModifierKey.None)
        {
            Key = key;
            Modifiers = modifiers;
        }

        /// <summary>Gets the main non-modifier key of the shortcut.</summary>
        public InputKey Key { get; }

        /// <summary>Gets the modifier keys of the shortcut.</summary>
        public InputModifierKey Modifiers { get; }

        /// <summary>Converts specified key shortcut to display string.</summary>
        /// <param name="useSymbols"><c>false</c> to get key name, <c>true</c> to get key symbol.</param>
        /// <returns>The string that represents the key shortcut.</returns>
        public string ToDisplayString(bool useSymbols = false)
        {
            string keyName = Key.ToString();
            string modifiersString = Modifiers.ToDisplayString(useSymbols);
            string shortcutString = string.IsNullOrWhiteSpace(modifiersString)
                ? keyName
                : $"{modifiersString}+{keyName}";
            return shortcutString;
        }

        /// <summary>Determines whether two specified key shortcuts are the same.</summary>
        /// <param name="other">The other key shortcut.</param>
        /// <returns><c>true</c>, if two key shortcuts are the same, otherwise, <c>false</c>.</returns>
        public bool Equals(InputKeyShortcut other) =>
            ToDisplayString().Equals(other?.ToDisplayString(), StringComparison.CurrentCultureIgnoreCase);

        /// <summary>Determines whether two specified key shortcuts are the same.</summary>
        /// <param name="other">The other key shortcut.</param>
        /// <returns><c>0</c>, if two key shortcuts are the same, otherwise, <c>-1</c> (no sorting intended).</returns>
        public int CompareTo(InputKeyShortcut other) =>
            Equals(other) ? 0 : -1;
    }
}
