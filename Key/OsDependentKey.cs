using System;
#if (NETCOREAPP && !NET5_0_OR_GREATER) || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
using System.Runtime.InteropServices;
#endif

namespace Defement.Shortcuts
{
    /// <summary>Provides functionality to determine the current OS and the name of its OS key.</summary>
    public static class OsDependentKey
    {
        /// <summary>Gets the key of the current OS.</summary>
        public static OsKeyName CurrentOsKey
        {
            get
            {
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsLinux() || OperatingSystem.IsFreeBSD())
                return OsKeyName.Super;
            else if (OperatingSystem.IsWindows())
                return OsKeyName.Windows;
            else if (OperatingSystem.IsMacOS() || OperatingSystem.IsIOS())
                return OsKeyName.Command;
#elif NETCOREAPP || NET471_OR_GREATER || NETSTANDARD1_1_OR_GREATER
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                    return OsKeyName.Super;
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    return OsKeyName.Windows;
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                    return OsKeyName.Command;
#elif NETFRAMEWORK
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.Unix:
                    return OsKeyName.Super;
                case PlatformID.Win32NT:
                case PlatformID.Win32S:
                case PlatformID.Win32Windows:
                case PlatformID.WinCE:
                    return OsKeyName.Windows;
                case PlatformID.MacOSX:
                    return OsKeyName.Command;
            }
#endif
                return OsKeyName.Meta;
            }
        }

        /// <summary>Determines whether the OS key is defined as <see cref="OsKeyName.Meta"/>.</summary>
        /// <returns><see langword="true"/>, if <see cref="CurrentOsKey"/> is <see cref="OsKeyName.Meta"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool IsMeta() => CurrentOsKey is OsKeyName.Meta;

        /// <summary>Determines whether the OS key is defined as <see cref="OsKeyName.Super"/>.</summary>
        /// <returns><see langword="true"/>, if <see cref="CurrentOsKey"/> is <see cref="OsKeyName.Super"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool IsSuper() => CurrentOsKey is OsKeyName.Super;

        /// <summary>Determines whether the OS key is defined as <see cref="OsKeyName.Windows"/>.</summary>
        /// <returns><see langword="true"/>, if <see cref="CurrentOsKey"/> is <see cref="OsKeyName.Windows"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool IsWindows() => CurrentOsKey is OsKeyName.Windows;

        /// <summary>Determines whether the OS key is defined as <see cref="OsKeyName.Command"/>.</summary>
        /// <returns><see langword="true"/>, if <see cref="CurrentOsKey"/> is <see cref="OsKeyName.Command"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool IsCommand() => CurrentOsKey is OsKeyName.Command;

        /// <summary>Gets the display string of the current OS key.</summary>
        public static string GetKeyName()
        {
            switch (CurrentOsKey)
            {
                case OsKeyName.Super:
                    return "Super";
                case OsKeyName.Windows:
                    return "Win";
                case OsKeyName.Command:
                    return "Command";
            }

            return "Meta";
        }

        /// <summary>Gets the display symbol of the current OS key.</summary>
        public static string GetKeySymbol()
        {
            switch (CurrentOsKey)
            {
                case OsKeyName.Super:
                    return "Super";
                case OsKeyName.Windows:
                    return "\u229e";
                case OsKeyName.Command:
                    return "\u2318";
            }

            return "Meta";
        }
    }

    /// <summary>OS key name variants enumeration.</summary>
    public enum OsKeyName
    {
        /// <summary>General name for OS key.</summary>
        Meta,
        /// <summary>The OS key name used by Linux and FreeBSD.</summary>
        Super,
        /// <summary>The OS key name used by Windows.</summary>
        Windows,
        /// <summary>The OS key name used by macOS (OS X), iOS and Mac Catalyst.</summary>
        Command
    }
}