using System;
using System.Collections.Generic;

namespace Defement.Shortcuts
{
    /// <summary>Represents an information about a <see cref="InputKeyShortcut"/>
    /// and an event that can be invoked with the shortcut.</summary>
    public partial class ShortcutInfo : IEquatable<InputKeyShortcut>, IComparable<InputKeyShortcut>
    {
        /// <summary>Initializes an instance of the <see cref="ShortcutInfo"/>.</summary>
        /// <param name="name">The name of the shortcut.</param>
        /// <param name="description">The description of the shortcut or of an event it invokes.</param>
        /// <param name="keyShortcut">The key shortcut instance.</param>
        public ShortcutInfo(string name, string description, InputKeyShortcut keyShortcut)
        {
            Name = name;
            Description = description;
            KeyShortcut = keyShortcut;
        }

        /// <summary>Gets the name of the shortcut.</summary>
        public string Name { get; }
        /// <summary>Gets the description of the shortcut or of an event it invokes.</summary>
        public string Description { get; }
        /// <summary>Gets the key shortcut instance.</summary>
        public InputKeyShortcut KeyShortcut { get; }

        /// <summary>Gets the display string that represents the key shortcut.</summary>
        public string KeyShortcutString => KeyShortcut.ToDisplayString();

        /// <summary>Gets the string that represents this instance.</summary>
        /// <returns>The string that represents this instance.</returns>
        public override string ToString() => KeyShortcutString;

        /// <summary>Determines whether this instance is equal to another object of <see cref="InputKeyShortcut"/> class.</summary>
        /// <param name="otherKeyShortcut">The other key shortcut.</param>
        /// <returns><c>true</c>, if this instance key shortcut is equal to <paramref name="otherKeyShortcut"/>, otherwise, <c>false</c>.</returns>
        public bool Equals(InputKeyShortcut otherKeyShortcut) =>
            CompareTo(otherKeyShortcut) == 0;

        /// <summary>Determines whether two specified key shortcuts are the same.</summary>
        /// <param name="otherKeyShortcut">The other key shortcut.</param>
        /// <returns><c>0</c>, if two key shortcuts are the same, otherwise, <c>-1</c> (no sorting intended).</returns>
        public int CompareTo(InputKeyShortcut otherKeyShortcut) =>
            KeyShortcut.CompareTo(otherKeyShortcut);

        public void Invoke() => OnInvoked(new EventArgs());

        public event EventHandler Invoked;

        private void OnInvoked(EventArgs e) =>
            Invoked?.Invoke(this, e);
}

    public class ShortcutInfoComparer : IEqualityComparer<InputKeyShortcut>, IComparer<InputKeyShortcut>
    {
        /// <summary>Determines whether two specified key shortcuts are the same.</summary>
        /// <param name="x">The first key shortcut.</param>
        /// <param name="y">The second key shortcut.</param>
        /// <returns><c>true</c>, if two key shortcuts are the same, otherwise, <c>false</c>.</returns>
        public bool Equals(InputKeyShortcut x, InputKeyShortcut y) =>
            Compare(x, y) == 0;

        public int GetHashCode(
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            [System.Diagnostics.CodeAnalysis.DisallowNull]
#endif
            InputKeyShortcut obj) => obj.ToDisplayString().GetHashCode();

        /// <summary>Determines whether two specified key shortcuts are the same.</summary>
        /// <param name="x">The first key shortcut.</param>
        /// <param name="y">The second key shortcut.</param>
        /// <returns><c>0</c>, if two key shortcuts are the same, otherwise, <c>-1</c> (no sorting intended).</returns>
        public int Compare(InputKeyShortcut x, InputKeyShortcut y)
        {
            if (x is null)
                return y is null ? 0 : -1;

            return x.CompareTo(y);
        }
    }
}
