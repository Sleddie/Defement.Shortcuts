using System;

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
        public string KeyShortcutString => KeyShortcut.ToDisplayString(false);

        /// <summary>Gets the symbolic display string that represents the key shortcut.</summary>
        public string KeyShortcutSymbolicString => KeyShortcut.ToDisplayString(true);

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

        /// <summary>Invokes the action associated with the key shortcut.</summary>
        public void Invoke() => OnInvoked(new ShortcutInvokedEventArgs());

        /// <summary>The event associated with the key shortcut.</summary>
        public event EventHandler<ShortcutInvokedEventArgs> Invoked;

        protected virtual void OnInvoked(ShortcutInvokedEventArgs e) =>
            Invoked?.Invoke(this, e);
    }
}