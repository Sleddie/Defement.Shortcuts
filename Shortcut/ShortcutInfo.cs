using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Defement.Shortcuts
{
    public partial class ShortcutInfo : IEquatable<KeyGesture>, IComparable<KeyGesture>
    {
#if NET7_0_OR_GREATER
        public ShortcutInfo() { }
#endif

#if NET7_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ShortcutInfo(string name, string description, InputKeyShortcut keyShortcut)
        {
            Name = name;
            Description = description;
            KeyShortcut = keyShortcut;
        }

#if NET7_0_OR_GREATER
        public required string Name { get; init; }
        public required string Description { get; init; }
        public required KeyGesture KeyShortcut { get; init; }
#else
        public string Name { get; }
        public string Description { get; }
        public KeyGesture KeyShortcut { get; }
#endif

        public string KeyShortcutString => KeyShortcut.ToDisplayString();

        public override string ToString() => KeyShortcutString;

        public bool Equals(KeyGesture otherKeyShortcut) =>
            CompareTo(otherKeyShortcut) == 0;

        public int CompareTo(KeyGesture otherKeyShortcut) =>
            KeyShortcut.CompareTo(otherKeyShortcut);

        public void Invoke() => OnInvoked(new EventArgs());

        public event EventHandler Invoked;

        private void OnInvoked(EventArgs e) =>
            Invoked?.Invoke(this, e);
}

    public class ShortcutInfoComparer : IEqualityComparer<KeyGesture>, IComparer<KeyGesture>
    {
        public bool Equals(KeyGesture x, KeyGesture y) =>
            Compare(x, y) == 0;

        public int GetHashCode(
#if NET7_0_OR_GREATER
            [System.Diagnostics.CodeAnalysis.DisallowNull]
#endif
            KeyGesture obj) => obj.ToDisplayString().GetHashCode();

        public int Compare(KeyGesture x, KeyGesture y)
        {
            if (x is null)
                return y is null ? 0 : -1;

            return x.CompareWith(y);
        }
    }

    public static class ShortcutKeyExtension
    {
        extension(KeyGesture key)
        {
            public string ToDisplayString()
            {
                string keyName = key.Key.ToString();
                string modifiersString = key.Modifiers.ToDisplayString();
                string shortcutString = string.IsNullOrWhiteSpace(modifiersString)
                    ? keyName
                    : $"{modifiersString}+{keyName}";
                return shortcutString;
            }

            public int CompareWith(KeyGesture? other) =>
                key.ToDisplayString().Equals(other?.ToDisplayString()) ? 0 : -1;
        }
    }
}
