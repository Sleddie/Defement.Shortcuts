using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Defement.Shortcuts
{
    public class ShortcutInfo : IEquatable<KeyGesture>, IComparable<KeyGesture>
    {
        public static bool IsHotkeyValid(Key key, InputModifierKey modifiers)
        {
            if (key < Key.None
                || key > Key.OemClear)
                return false;

            if (!ModifierKeysConverter.IsDefinedModifierKeys(modifiers))
                return false;

            if (key >= Key.F1 && key <= Key.F24 // F* keys
                || key >= Key.NumPad0 && key <= Key.Divide) // NumPad keys (except NumLock and NumEnter)
                return true;

            // Is modifier key activated
            if ((modifiers & (ModifierKeys.Alt | ModifierKeys.Control | ModifierKeys.Windows)) != ModifierKeys.None)
            {
                if ((uint)(key - 70) <= 1u // LeftWin or RightWin
                    || (uint)(key - 118) <= 3u) // LeftCtrl, RightCtrl, LeftAlt or RightAlt
                    return false;
            }
            else
            {
                if ((key >= Key.D0 && key <= Key.D9) // Digit keys
                    || (key >= Key.A && key <= Key.Z)) // Letter keys
                    return false;
            }

            return true;
        }

        public static bool TryCreateHotkey(
            Key key,
            ModifierKeys modifiers,
            out KeyGesture? hotkey)
        {
            if (!IsHotkeyValid(key, modifiers))
            {
                hotkey = null;
                return false;
            }

            try
            {
                hotkey = new(key, modifiers);
                return true;
            }
            catch (Exception)
            {
                hotkey = null;
                return false;
            }
        }

        public static bool CanCreateHotKey(Key key, ModifierKeys modifiers) =>
            TryCreateHotkey(key, modifiers, out _);

        public required string Name { get; init; }
        public required string Description { get; init; }
        public required KeyGesture KeyShortcut { get; init; }
        public string KeyShortcutString => KeyShortcut.ToDisplayString();

        public override string ToString() => KeyShortcutString;

        public bool Equals(KeyGesture? otherKeyShortcut) =>
            CompareTo(otherKeyShortcut) == 0;

        public int CompareTo(KeyGesture? otherKeyShortcut) =>
            KeyShortcut.CompareWith(otherKeyShortcut);

        public void Invoke() => OnInvoked(this, new());

        public event EventHandler? Invoked;

        private void OnInvoked(object sender, EventArgs e) =>
            Invoked?.Invoke(sender, e);

        public class ShortcutInfoComparer : IEqualityComparer<KeyGesture>, IComparer<KeyGesture>
        {
            public bool Equals(KeyGesture? x, KeyGesture? y) =>
                Compare(x, y) == 0;

            public int GetHashCode([DisallowNull] KeyGesture obj) =>
                obj.ToDisplayString().GetHashCode();

            public int Compare(KeyGesture? x, KeyGesture? y)
            {
                if (x is null)
                    return y is null ? 0 : -1;

                return x.CompareWith(y);
            }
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
