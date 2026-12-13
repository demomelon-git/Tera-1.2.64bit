using Microsoft.Xna.Framework.Input;
using System;
namespace Terraria
{
	public class keyBoardInput
	{
		public static event Action<char> newKeyEvent;
		static keyBoardInput()
		{
			// x64/FNA: characters come from SDL text input instead of a WinForms message filter.
			// FNA also reports Backspace (8), Tab (9) and Enter (13) here, just like WM_CHAR did.
			TextInputEXT.TextInput += keyBoardInput.OnTextInput;
			TextInputEXT.StartTextInput();
		}
		private static void OnTextInput(char c)
		{
			if (keyBoardInput.newKeyEvent != null)
			{
				keyBoardInput.newKeyEvent(c);
			}
		}
	}
}
