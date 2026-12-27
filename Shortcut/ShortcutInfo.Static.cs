#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
#nullable enable
#endif

namespace Defement.Shortcuts
{
    public partial class ShortcutInfo
    {
        /// <summary>Validates the key combination.</summary>
        /// <param name="key">The main key of the combination.</param>
        /// <param name="modifiers">The modifier keys of the combination.</param>
        /// <returns><c>true</c>, if the key combination is valid, otherwise, <c>false</c>.</returns>
        public static bool IsKeyShortcutValid(InputKey key, InputModifierKey modifiers) =>
            InputKeyShortcut.IsValid(key, modifiers);

        /// <summary>Tries to create an instance of <see cref="InputKeyShortcut"/> with the specified <paramref name="key"/> and <paramref name="modifiers"/>.</summary>
        /// <param name="key">The main key of the combination.</param>
        /// <param name="modifiers">The modifier keys of the combination.</param>
        /// <param name="keyShortcut">The created <see cref="InputKeyShortcut"/> instance.</param>
        /// <returns><c>true</c>, if the <see cref="InputKeyShortcut"/> instance created successfully,
        /// otherwise, <c>false</c>.</returns>
        public static bool TryCreateKeyShortcut(
            InputKey key,
            InputModifierKey modifiers,
            out
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            InputKeyShortcut?
#else
            InputKeyShortcut
#endif
            keyShortcut) =>
            InputKeyShortcut.TryCreate(key, modifiers, out keyShortcut);
    }
}
