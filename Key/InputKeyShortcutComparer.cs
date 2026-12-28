using System.Collections.Generic;

namespace Defement.Shortcuts
{
    /// <summary>Implements <see cref="IEqualityComparer{InputKeyShortcut}"/> <see cref="IComparer{InputKeyShortcut}"/>
    /// to compare <see cref="InputKeyShortcut"/> instances.</summary>
    public class InputKeyShortcutComparer : IEqualityComparer<InputKeyShortcut>, IComparer<InputKeyShortcut>
    {
        /// <summary>Determines whether two specified key shortcuts are the same.</summary>
        /// <param name="x">The first key shortcut.</param>
        /// <param name="y">The second key shortcut.</param>
        /// <returns><c>true</c>, if two key shortcuts are the same, otherwise, <c>false</c>.</returns>
        public bool Equals(InputKeyShortcut x, InputKeyShortcut y) =>
            Compare(x, y) == 0;

        /// <inheritdoc/>
        public int GetHashCode(
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            [System.Diagnostics.CodeAnalysis.DisallowNull]
#endif
            InputKeyShortcut obj) => obj.ToDisplayString().GetHashCode();

        /// <summary>Determines whether two specified key shortcuts are the same.</summary>
        /// <param name="x">The first key shortcut.</param>
        /// <param name="y">The second key shortcut.</param>
        /// <returns><c>0</c>, if two key shortcuts are the same, otherwise, <c>-1</c> (no sorting intended).</returns>
        public int Compare(InputKeyShortcut x, InputKeyShortcut y)
        {
            if (x is null)
                return y is null ? 0 : -1;

            return x.CompareTo(y);
        }
    }
}
