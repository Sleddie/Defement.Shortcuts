using System;
using System.Collections.Generic;

namespace Defement.Shortcuts
{
    public partial class ShortcutInfo : IEquatable<InputKeyShortcut>, IComparable<InputKeyShortcut>
    {
        public ShortcutInfo(string name, string description, InputKeyShortcut keyShortcut)
        {
            Name = name;
            Description = description;
            KeyShortcut = keyShortcut;
        }

        public string Name { get; }
        public string Description { get; }
        public InputKeyShortcut KeyShortcut { get; }

        public string KeyShortcutString => KeyShortcut.ToDisplayString();

        public override string ToString() => KeyShortcutString;

        public bool Equals(InputKeyShortcut otherKeyShortcut) =>
            CompareTo(otherKeyShortcut) == 0;

        public int CompareTo(InputKeyShortcut otherKeyShortcut) =>
            KeyShortcut.CompareTo(otherKeyShortcut);

        public void Invoke() => OnInvoked(new EventArgs());

        public event EventHandler Invoked;

        private void OnInvoked(EventArgs e) =>
            Invoked?.Invoke(this, e);
}

    public class ShortcutInfoComparer : IEqualityComparer<InputKeyShortcut>, IComparer<InputKeyShortcut>
    {
        public bool Equals(InputKeyShortcut x, InputKeyShortcut y) =>
            Compare(x, y) == 0;

        public int GetHashCode(
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            [System.Diagnostics.CodeAnalysis.DisallowNull]
#endif
            InputKeyShortcut obj) => obj.ToDisplayString().GetHashCode();

        public int Compare(InputKeyShortcut x, InputKeyShortcut y)
        {
            if (x is null)
                return y is null ? 0 : -1;

            return x.CompareTo(y);
        }
    }
}
