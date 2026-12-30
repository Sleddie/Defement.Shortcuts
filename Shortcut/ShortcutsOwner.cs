#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
#nullable enable
#endif

namespace Defement.Shortcuts
{
    /// <summary>Basic implementation of <see cref="IShortcutsOwner"/>
    /// which provides access to and invokes key shortcuts.</summary>
    public class ShortcutsOwner : IShortcutsOwner
    {
        private readonly ShortcutDictionary _shortcuts;

        /// <summary>Initializes the instance to store key shortcuts.</summary>
        /// <param name="shortcuts">The key shortcut dictionary.</param>
        public ShortcutsOwner(ShortcutDictionary shortcuts)
        {
            _shortcuts = shortcuts;
        }

        /// <summary>Gets the holded key shortcut.</summary>
        public
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            ShortcutInfo?
#else
            ShortcutInfo
#endif
            CurrentShortcut { get; private set; }

        /// <inheritdoc/>
        public virtual ShortcutDictionary GetShortcuts() =>
            _shortcuts;

        /// <inheritdoc/>
        public virtual bool CheckKeyShortcut(InputKey key, InputModifierKey modifiers)
        {
            if (!InputKeyShortcut.TryCreate(
                key,
                modifiers,
                out InputKeyShortcut hotkey)
                || hotkey is null)
                return false;

            bool shortcutFound = _shortcuts.TryGetValue(hotkey, out ShortcutInfo shortcutInfo);
            CurrentShortcut = shortcutInfo;
            return shortcutFound;
        }

        /// <inheritdoc/>
        public virtual bool CheckKeyShortcut(InputKeyShortcut keyShortcut) =>
            CheckKeyShortcut(keyShortcut.Key, keyShortcut.Modifiers);

        /// <inheritdoc/>
        public virtual void InvokeCurrentKeyShortcut()
        {
            if (CurrentShortcut is null)
                return;

            CurrentShortcut.Invoke();
            CurrentShortcut = null;
        }

        /// <inheritdoc/>
        public virtual bool InvokeKeyShortcut(InputKey key, InputModifierKey modifiers)
        {
            bool isFound = CheckKeyShortcut(key, modifiers);
            InvokeCurrentKeyShortcut();
            return isFound;
        }

        /// <inheritdoc/>
        public virtual bool InvokeKeyShortcut(InputKeyShortcut keyShortcut) =>
            InvokeKeyShortcut(keyShortcut.Key, keyShortcut.Modifiers);
    }
}