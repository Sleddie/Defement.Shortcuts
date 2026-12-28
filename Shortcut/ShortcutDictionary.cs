using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Defement.Shortcuts
{
    /// <summary>Represents a keyed collection of <see cref="ShortcutInfo"/> instances.</summary>
    public class ShortcutDictionary : KeyedCollection<InputKeyShortcut, ShortcutInfo>, IReadOnlyDictionary<InputKeyShortcut, ShortcutInfo>
    {
        /// <summary>Initializes a key shortcut dictionary.</summary>
        public ShortcutDictionary()
            : base(new InputKeyShortcutComparer(), 0) { }

        /// <inheritdoc/>
        public IEnumerable<InputKeyShortcut> Keys =>
            ((Collection<ShortcutInfo>)this).Select(s => s.KeyShortcut);

        /// <inheritdoc/>
        public IEnumerable<ShortcutInfo> Values => this;

        /// <inheritdoc/>
        public bool ContainsKey(InputKeyShortcut key) =>
            ((Collection<ShortcutInfo>)this).Any(s => s.Equals(key));

#if !NETCOREAPP3_0_OR_GREATER && !NETSTANDARD2_1_OR_GREATER
        /// <inheritdoc/>
        public bool TryGetValue(InputKeyShortcut key, out ShortcutInfo value)
        {
            if (key is null)
            {
                throw new System.ArgumentNullException(nameof(key));
            }

            if (!(Dictionary is null))
            {
                return Dictionary.TryGetValue(key, out value);
            }

            foreach (ShortcutInfo itemInItems in Items)
            {
                InputKeyShortcut keyInItems = GetKeyForItem(itemInItems);
                if (!(keyInItems is null) && Comparer.Equals(key, keyInItems))
                {
                    value = itemInItems;
                    return true;
                }
            }

            value = default;
            return false;
        }
#endif

        /// <inheritdoc/>
        protected override InputKeyShortcut GetKeyForItem(ShortcutInfo item) =>
            item.KeyShortcut;

        IEnumerator<KeyValuePair<InputKeyShortcut, ShortcutInfo>> IEnumerable<KeyValuePair<InputKeyShortcut, ShortcutInfo>>.GetEnumerator()
        {
            foreach (ShortcutInfo shortcut in this)
                yield return new KeyValuePair<InputKeyShortcut, ShortcutInfo>(shortcut.KeyShortcut, shortcut);
        }
    }

    /// <summary>Defines a contract for classes that define key shortcuts.</summary>
    public interface IShortcutsOwner
    {
        /// <summary>Gets the key shortcuts defined by this instance.</summary>
        /// <returns>The key shortcut dictionary.</returns>
        ShortcutDictionary GetShortcuts();
    }
}
