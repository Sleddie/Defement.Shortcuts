namespace Defement.Shortcuts
{
    /// <summary>Defines a contract for classes that define key shortcuts.</summary>
    public interface IShortcutsOwner
    {
        /// <summary>Gets the key shortcuts defined in this instance.</summary>
        /// <returns>The key shortcut dictionary.</returns>
        ShortcutDictionary GetShortcuts();

        /// <summary>Checks whether the specified key and modifier combination is defined in this instance.</summary>
        /// <remarks>If found the key shortcut is holded by the instance to be invoked.</remarks>
        /// <param name="key">The input key to check.</param>
        /// <param name="modifiers">The modifier keys to check.</param>
        /// <returns><see langword="true"/> if the key shortcut is defined; otherwise, <see langword="false"/>.</returns>
        bool CheckKeyShortcut(InputKey key, InputModifierKey modifiers);

        /// <summary>Checks whether the specified key shortcut is defined in this instance.</summary>
        /// <remarks>If found the key shortcut is holded by the instance to be invoked.</remarks>
        /// <param name="keyShortcut">The key shortcut to check.</param>
        /// <returns><see langword="true"/> if the key shortcut is defined; otherwise, <see langword="false"/>.</returns>
        bool CheckKeyShortcut(InputKeyShortcut keyShortcut);

        /// <summary>Invokes the key shortcut currently holded by this instance.</summary>
        void InvokeCurrentKeyShortcut();

        /// <summary>Invokes the shortcut associated with the specified key and modifier keys if it is defined in this instance.</summary>
        /// <param name="key">The main input key of the shortcut to invoke.</param>
        /// <param name="modifiers">The modifier keys of the shortcut to invoke.</param>
        /// <returns><see langword="true"/> if the key shortcut is defined; otherwise, <see langword="false"/>.</returns>
        bool InvokeKeyShortcut(InputKey key, InputModifierKey modifiers);

        /// <summary>Invokes the specified keyboard shortcut if it is defined in this instance.</summary>
        /// <param name="keyShortcut">The keyboard shortcut to invoke.</param>
        /// <returns><see langword="true"/> if the key shortcut is defined; otherwise, <see langword="false"/>.</returns>
        bool InvokeKeyShortcut(InputKeyShortcut keyShortcut);
    }
}