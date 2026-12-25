using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace Defement.Shortcuts
{
    public class ShortcutDictionary : KeyedCollection<InputKeyShortcut, ShortcutInfo>, IReadOnlyDictionary<InputKeyShortcut, ShortcutInfo>
    {
        public ShortcutDictionary()
            : base(
                  new ShortcutInfo.ShortcutInfoComparer(),
                  dictionaryCreationThreshold: 0)
        { }

        public IEnumerable<InputKeyShortcut> Keys =>
            ((Collection<ShortcutInfo>)this).Select(s => s.KeyShortcut);

        public IEnumerable<ShortcutInfo> Values => this;

        public bool ContainsKey(InputKeyShortcut key) =>
            ((Collection<ShortcutInfo>)this).Any(s => s.Equals(key));

        protected override InputKeyShortcut GetKeyForItem(ShortcutInfo item) =>
            item.KeyShortcut;

        IEnumerator<KeyValuePair<InputKeyShortcut, ShortcutInfo>> IEnumerable<KeyValuePair<InputKeyShortcut, ShortcutInfo>>.GetEnumerator()
        {
            foreach (ShortcutInfo shortcut in this)
                yield return new KeyValuePair(shortcut.KeyShortcut, shortcut);
        }
    }

    public interface IShortcutsOwner
    {
        ShortcutDictionary GetShortcuts();
    }
}
