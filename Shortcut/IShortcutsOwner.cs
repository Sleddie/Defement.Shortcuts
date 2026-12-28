namespace Defement.Shortcuts
{
    /// <summary>Defines a contract for classes that define key shortcuts.</summary>
    public interface IShortcutsOwner
    {
        /// <summary>Gets the key shortcuts defined by this instance.</summary>
        /// <returns>The key shortcut dictionary.</returns>
        ShortcutDictionary GetShortcuts();

        bool CheckKeyShortcut(InputKey key, InputModifierKey modifiers);

        bool CheckKeyShortcut(InputKeyShortcut keyShortcut);

        void InvokeCurrentKeyShortcut();

        void InvokeKeyShortcut(InputKey key, InputModifierKey modifiers);

        void InvokeKeyShortcut(InputKeyShortcut keyShortcut);
    }
}
