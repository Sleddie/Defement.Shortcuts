using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Defement.Shortcuts
{
    public partial class ShortcutInfo : IEquatable<InputKeyShortcut>, IComparable<InputKeyShortcut>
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
        public required InputKeyShortcut KeyShortcut { get; init; }
#else
        public string Name { get; }
        public string Description { get; }
        public InputKeyShortcut KeyShortcut { get; }
#endif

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
#if NET7_0_OR_GREATER
            [System.Diagnostics.CodeAnalysis.DisallowNull]
#endif
            InputKeyShortcut obj) => obj.ToDisplayString().GetHashCode();

        public int Compare(InputKeyShortcut x, InputKeyShortcut y)
        {
            if (x is null)
                return y is null ? 0 : -1;

            return x.CompareWith(y);
        }
    }

    public static class ShortcutKeyExtension
    {
        extension(InputKeyShortcut key)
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

            public int CompareWith(InputKeyShortcut? other) =>
                key.ToDisplayString().Equals(other?.ToDisplayString()) ? 0 : -1;
        }
    }
}
