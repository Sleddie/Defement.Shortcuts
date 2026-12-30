using System.Text;

namespace Defement.Shortcuts
{
    /// <summary>Provides extension methods for <see cref="InputKey"/> enumeration.</summary>
    public static class InputKeyExtension
    {
        /// <summary>Converts specified key to a display string.</summary>
        /// <param name="key">The key.</param>
        /// <returns>The string that represents the key.</returns>
        public static string GetKeyName(this InputKey key)
        {
            switch (key)
            {
                case InputKey.None: return "";
                case InputKey.Back: return "Backspace";
                case InputKey.Escape: return "Esc";
                case InputKey.D0:
                case InputKey.D1:
                case InputKey.D2:
                case InputKey.D3:
                case InputKey.D4:
                case InputKey.D5:
                case InputKey.D6:
                case InputKey.D7:
                case InputKey.D8:
                case InputKey.D9:
                    return ((int)key - (int)InputKey.D0).ToString();
                case InputKey.LeftOsKey: return $"Left {OsMetaKey.GetKeyName()}";
                case InputKey.RightOsKey: return $"Right {OsMetaKey.GetKeyName()}";
                case InputKey.ContextMenu: return "Menu";
                case InputKey.NumPad0:
                case InputKey.NumPad1:
                case InputKey.NumPad2:
                case InputKey.NumPad3:
                case InputKey.NumPad4:
                case InputKey.NumPad5:
                case InputKey.NumPad6:
                case InputKey.NumPad7:
                case InputKey.NumPad8:
                case InputKey.NumPad9:
                    return $"Num {(int)key - (int)InputKey.NumPad0}";
                case InputKey.Multiply: return "Num *";
                case InputKey.Add: return "Num +";
                case InputKey.Subtract: return "Num -";
                case InputKey.Decimal: return "Num .";
                case InputKey.Divide: return "Num /";
                case InputKey.Scroll: return "Scroll Lock";
                case InputKey.LeftShift: return $"Left {InputModifierKey.Shift.GetKeyName()}";
                case InputKey.RightShift: return $"Right {InputModifierKey.Shift.GetKeyName()}";
                case InputKey.LeftControl: return $"Left {InputModifierKey.Control.GetKeyName()}";
                case InputKey.RightControl: return $"Right {InputModifierKey.Control.GetKeyName()}";
                case InputKey.LeftAlt: return $"Left {InputModifierKey.Alt.GetKeyName()}";
                case InputKey.RightAlt: return $"Right {InputModifierKey.Alt.GetKeyName()}";
                case InputKey.OemSemicolon: return ";";
                case InputKey.OemPlus: return "+";
                case InputKey.OemComma: return ",";
                case InputKey.OemMinus: return "-";
                case InputKey.OemPeriod: return ".";
                case InputKey.OemQuestion: return "/";
                case InputKey.OemTilde: return "`";
                case InputKey.OemOpenBrackets: return "[";
                case InputKey.OemPipe: return "\\";
                case InputKey.OemCloseBrackets: return "]";
                case InputKey.OemQuotes: return "'";
                case InputKey.OemBackslash: return "\\";
                default: return SplitWords(key);
            }
        }

        /// <summary>Converts specified key to a display symbol.</summary>
        /// <param name="key">The key.</param>
        /// <returns>The symbol string that represents the key.</returns>
        public static string GetKeySymbol(this InputKey key)
        {
            switch (key)
            {
                case InputKey.Back: return "\u232b";
                case InputKey.Tab: return "\u21e5";
                case InputKey.Enter: return "\u21a9";
                case InputKey.Left: return "\u2190";
                case InputKey.Up: return "\u2191";
                case InputKey.Right: return "\u2192";
                case InputKey.Down: return "\u2193";
                case InputKey.LeftOsKey: return $"Left {OsMetaKey.GetKeySymbol()}";
                case InputKey.RightOsKey: return $"Right {OsMetaKey.GetKeySymbol()}";
                case InputKey.LeftShift: return $"Left {InputModifierKey.Shift.GetKeySymbol()}";
                case InputKey.RightShift: return $"Right {InputModifierKey.Shift.GetKeySymbol()}";
                case InputKey.LeftControl: return $"Left {InputModifierKey.Control.GetKeySymbol()}";
                case InputKey.RightControl: return $"Right {InputModifierKey.Control.GetKeySymbol()}";
                case InputKey.LeftAlt: return $"Left {InputModifierKey.Alt.GetKeySymbol()}";
                case InputKey.RightAlt: return $"Right {InputModifierKey.Alt.GetKeySymbol()}";
            }

            return GetKeyName(key);
        }

        private static string SplitWords(InputKey key)
        {
            string keyName = key.ToString();

            if (keyName.Length <= 1)
                return keyName;

            var keyNameBuilder = new StringBuilder();

            for (int i = 0; i < keyName.Length; i++)
            {
                char c = keyName[i];

                if (i > 0 && char.IsUpper(c))
                {
                    char prevC = keyName[i - 1];

                    if (!char.IsUpper(prevC))
                    {
                        keyNameBuilder.Append(" ");
                    }
                    else if (i < keyName.Length - 1)
                    {
                        char nextC = keyName[i + 1];

                        if (!char.IsUpper(nextC))
                        {
                            keyNameBuilder.Append(" ");
                        }
                    }
                }

                keyNameBuilder.Append(c);
            }

            return keyNameBuilder.ToString();
        }
    }
}