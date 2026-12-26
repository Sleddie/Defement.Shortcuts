using System;
#if (NETCOREAPP && !NET5_0_OR_GREATER) || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
using System.Runtime.InteropServices;
#endif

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
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsMacOS() || OperatingSystem.IsIOS())
                return "Control";
#elif NETCOREAPP || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "Control";
#elif NETFRAMEWORK
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.MacOSX:
                    return "Control";
            }
#endif
            return "Ctrl";
        }

        private static string GetShiftKeyName()
        {
            return "Shift";
        }

        private static string GetAltKeyName()
        {
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsMacOS() || OperatingSystem.IsIOS())
                return "Option";
#elif NETCOREAPP || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "Option";
#elif NETFRAMEWORK
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.MacOSX:
                    return "Option";
            }
#endif
            return "Alt";
        }

        private static string GetOsKeyName()
        {
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsLinux() || OperatingSystem.IsFreeBSD())
                return "Super";
            else if (OperatingSystem.IsWindows())
                return "Win";
            else if (OperatingSystem.IsMacOS() || OperatingSystem.IsIOS())
                return "Command";
#elif NETCOREAPP || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return "Super";
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return "Win";
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "Command";
#elif NETFRAMEWORK
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.Unix:
                    return "Super";
                case PlatformID.Win32NT:
                case PlatformID.Win32S:
                case PlatformID.Win32Windows:
                case PlatformID.WinCE:
                    return "Win";
                case PlatformID.MacOSX:
                    return "Command";
            }
#endif
            return "Meta";
        }

        private static string GetControlKeySymbol()
        {
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsMacOS() || OperatingSystem.IsIOS())
                return "\u2303";
#elif NETCOREAPP || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "\u2303";
#elif NETFRAMEWORK
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.MacOSX:
                    return "\u2303";
            }
#endif
            return "Ctrl";
        }

        private static string GetShiftKeySymbol()
        {
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows()
                || OperatingSystem.IsMacOS() || OperatingSystem.IsIOS())
                return "\u21e7";
#elif NETCOREAPP || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                || RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "\u21e7";
#elif NETFRAMEWORK
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.Win32NT:
                case PlatformID.Win32S:
                case PlatformID.Win32Windows:
                case PlatformID.WinCE:
                case PlatformID.MacOSX:
                    return "\u21e7";
            }
#endif
            return "Shift";
        }

        private static string GetAltKeySymbol()
        {
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsMacOS() || OperatingSystem.IsIOS())
                return "\u2325";
#elif NETCOREAPP || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "\u2325";
#elif NETFRAMEWORK
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.MacOSX:
                    return "\u2325";
            }
#endif
            return "Alt";
        }

        private static string GetOsKeySymbol()
        {
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsLinux() || OperatingSystem.IsFreeBSD())
                return "Super";
            else if (OperatingSystem.IsWindows())
                return "\u229e";
            else if (OperatingSystem.IsMacOS() || OperatingSystem.IsIOS())
                return "\u2318";
#elif NETCOREAPP || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return "Super";
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return "\u229e";
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "\u2318";
#elif NETFRAMEWORK
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.Unix:
                    return "Super";
                case PlatformID.Win32NT:
                case PlatformID.Win32S:
                case PlatformID.Win32Windows:
                case PlatformID.WinCE:
                    return "\u229e";
                case PlatformID.MacOSX:
                    return "\u2318";
            }
#endif
            return "Meta";
        }
    }
}
