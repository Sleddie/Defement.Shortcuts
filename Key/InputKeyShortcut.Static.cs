#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
#nullable enable
#endif

using System;

namespace Defement.Shortcuts
{
    public partial class ShortcutInfo
    {
        /// <summary>Validates the key combination.</summary>
        /// <param name="key">The main key of the combination.</param>
        /// <param name="modifiers">The modifier keys of the combination.</param>
        /// <returns><c><true</c>, if the key combination is valid, otherwise, <c>false</c>.</returns>
        public static bool IsValid(InputKey key, InputModifierKey modifiers)
        {
            if (key < InputKey.None
                || key > InputKey.OemClear)
                return false;

            if (!modifiers.IsDefinedModifierKeys())
                return false;

            if (key >= InputKey.F1 && key <= InputKey.F24 // F* keys
                || key >= InputKey.NumPad0 && key <= InputKey.Divide) // NumPad keys (except NumLock and NumEnter)
                return true;

            // Is modifier key activated
            if ((modifiers & (InputModifierKey.Control | InputModifierKey.Alt | InputModifierKey.OsKey)) != InputModifierKey.None)
            {
                if ((uint)(key - 70) <= 1u // LeftOsKey or LeftOsKey
                    || (uint)(key - 118) <= 3u) // LeftCtrl, RightCtrl, LeftAlt or RightAlt
                    return false;
            }
            else
            {
                if ((key >= InputKey.D0 && key <= InputKey.D9) // Digit keys
                    || (key >= InputKey.A && key <= InputKey.Z)) // Letter keys
                    return false;
            }

            return true;
        }

        /// <summary>Tries to create an instance of <see cref="InputKeyShortcut"/> with the specified <paramref name="key>/> and <paramref name="modifiers"/>.</summary>
        /// <param name="key">The main key of the combination.</param>
        /// <param name="modifiers">The modifier keys of the combination.</param>
        /// <param name="keyShortcut">The created <see cref="InputKeyShortcut"/> instance.</param>
        /// <returns><c>true</c>, if the <see cref="InputKeyShortcut"/> instance created successfully,
        /// otherwise, <c>false</c>.</returns>
        public static bool TryCreate(
            InputKey key,
            InputModifierKey modifiers,
            out
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            InputKeyShortcut?
#else
            InputKeyShortcut
#endif
            keyShortcut)
        {
            if (!IsKeyShortcutValid(key, modifiers))
            {
                keyShortcut = null;
                return false;
            }

            try
            {
                keyShortcut = new InputKeyShortcut(key, modifiers);
                return true;
            }
            catch (Exception)
            {
                keyShortcut = null;
                return false;
            }
        }
    }
}
