using System;

namespace Defement.Shortcuts
{
    /// <summary>Enumeration of modifier keys.</summary>
    [Flags]
    public enum InputModifierKey
    {
        /// <summary>No modifier key pressed.</summary>
        None = 0,
        /// <summary>The CTRL key.</summary>
        Control = 0b_0001,
        /// <summary>The Shift key.</summary>
        Shift = 0b_0010,
        /// <summary>The ALT key.</summary>
        Alt = 0b_0100,
        /// <summary>The right OS key (Super, Windows, Command or other key with OS logo).</summary>
        OsKey = 0b_1000,
        /// <summary>The combination of all modifier keys that is defined in the <see cref="InputModifierKey"/> enumeration.</summary>
        DefinedKeys = 0b_1111
    }

    /// <summary>Provides extension methods for <see cref="InputModifierKey"/> enumeration.</summary>
    public static class InputModifierKeyExtension
    {
        /// <summary>Converts specified modifier key to display string.</summary>
        /// <param name="modifier">The modifier key.</param>
        /// <returns>The string that represents the modifier key.</returns>
        public static string GetKeyName(this InputModifierKey modifier)
        {
            switch (modifier)
            {
                case InputModifierKey.Control:
                    return GetControlKeyName();
                case InputModifierKey.Shift:
                    return GetShiftKeyName();
                case InputModifierKey.Alt:
                    return GetAltKeyName();
                case InputModifierKey.OsKey:
                    return GetOsKeyName();
                default:
                    return "";
            }
        }

        /// <summary>Converts specified modifier key to display symbol.</summary>
        /// <param name="modifier">The modifier key.</param>
        /// <returns>The symbol string that represents the modifier key.</returns>
        public static string GetKeySymbol(this InputModifierKey modifier)
        {
            switch (modifier)
            {
                case InputModifierKey.Control:
                    return GetControlKeySymbol();
                case InputModifierKey.Shift:
                    return GetShiftKeySymbol();
                case InputModifierKey.Alt:
                    return GetAltKeySymbol();
                case InputModifierKey.OsKey:
                    return GetOsKeySymbol();
                default:
                    return "";
            }
        }

        /// <summary>Determines whether modifier keys are set in the current instance of <see cref="InputModifierKey"/>
        /// and appends the display name of the <paramref name="flag"/> to specified modifier keys string.</summary>
        /// <remarks>Appends <paramref name="flag"/> display name to <paramref name="modifiersString"/>,
        /// only if <paramref name="flag"/> is found in <paramref name="modifiers"/>.</remarks>
        /// <param name="modifiers">The modifier key combination to check.</param>
        /// <param name="flag">The criteria modifier key.</param>
        /// <param name="modifiersString">The string that represents modifier key combination.</param>
        /// <param name="useSymbols"><c>false</c> to get key name, <c>true</c> to get key symbol.</param>
        /// <returns><c>true</c>, if <paramref name="modifiers"/> includes the <paramref name="flag"/>, otherwise, <c>false</c>.</returns>
        public static bool HasFlag(
            this InputModifierKey modifiers,
            InputModifierKey flag,
            ref string modifiersString,
            bool useSymbols = false)
        {
            bool hasFlag = modifiers.HasFlag(flag);

            if (hasFlag)
            {
                if (!string.IsNullOrWhiteSpace(modifiersString))
                    modifiersString = modifiersString.Trim() + "+";
                else
                    modifiersString = "";

                modifiersString += useSymbols ? flag.GetKeySymbol() : flag.GetKeyName();
            }

            return hasFlag;
        }

        /// <summary>Converts specified modifier key combination to display string.</summary>
        /// <param name="modifier">The modifier key combination.</param>
        /// <param name="useSymbols"><c>false</c> to get key name, <c>true</c> to get key symbol.</param>
        /// <returns>The string that represents the modifier key combination.</returns>
        public static string ToDisplayString(this InputModifierKey modifier, bool useSymbols = false)
        {
            string displayString = "";
            modifier.HasFlag(InputModifierKey.Control, ref displayString, useSymbols);
            modifier.HasFlag(InputModifierKey.Shift, ref displayString, useSymbols);
            modifier.HasFlag(InputModifierKey.Alt, ref displayString, useSymbols);
            modifier.HasFlag(InputModifierKey.OsKey, ref displayString, useSymbols);
            return displayString;
        }

        /// <summary>Determines whether the specified value of <see cref="InputModifierKey"/> is valid.</summary>
        /// <param name="modifierKeys">The value to validate.</param>
        /// <returns><c>true</c>, if <paramref name="modifierKeys"/> is defained in the <see cref="InputModifierKey"/> enumeration,
        /// otherwise, <c>false</c>.</returns>
        public static bool IsDefinedModifierKeys(this InputModifierKey modifierKeys)
        {
            if (modifierKeys != InputModifierKey.None)
            {
                return (modifierKeys & ~InputModifierKey.DefinedKeys) == 0;
            }

            return true;
        }

        private static string GetControlKeyName()
        {
            switch (OsDependentKey.CurrentOsKey)
            {
                case OsKeyName.Command: return "Control";
            }

            return "Ctrl";
        }

        private static string GetShiftKeyName()
        {
            return "Shift";
        }

        private static string GetAltKeyName()
        {
            switch (OsDependentKey.CurrentOsKey)
            {
                case OsKeyName.Command: return "Option";
            }

            return "Alt";
        }

        private static string GetOsKeyName() =>
            OsDependentKey.GetKeyName();

        private static string GetControlKeySymbol()
        {
            switch (OsDependentKey.CurrentOsKey)
            {
                case OsKeyName.Command: return "\u2303";
            }

            return "Ctrl";
        }

        private static string GetShiftKeySymbol()
        {
            switch (OsDependentKey.CurrentOsKey)
            {
                case OsKeyName.Windows:
                case OsKeyName.Command:
                    return "\u21e7";
            }

            return "Shift";
        }

        private static string GetAltKeySymbol()
        {
            switch (OsDependentKey.CurrentOsKey)
            {
                case OsKeyName.Command: return "\u2325";
            }

            return "Alt";
        }

        private static string GetOsKeySymbol() =>
            OsDependentKey.GetKeySymbol();
    }
}