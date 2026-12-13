using System;
using System.Runtime.InteropServices;
using System.Text;
namespace Terraria
{
	// Replacements for the few System.Windows.Forms features the game used.
	// They go through SDL2, which FNA already loads, so the exe has no 32-bit / WinForms dependency.
	internal static class SDLNative
	{
		private const string lib = "SDL2";
		private const uint SDL_WINDOW_MAXIMIZED = 128u;
		private const uint SDL_MESSAGEBOX_ERROR = 16u;
		[DllImport(lib, CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr SDL_GetClipboardText();
		[DllImport(lib, CallingConvention = CallingConvention.Cdecl)]
		private static extern int SDL_SetClipboardText(byte[] text);
		[DllImport(lib, CallingConvention = CallingConvention.Cdecl)]
		private static extern void SDL_free(IntPtr mem);
		[DllImport(lib, CallingConvention = CallingConvention.Cdecl)]
		private static extern void SDL_MaximizeWindow(IntPtr window);
		[DllImport(lib, CallingConvention = CallingConvention.Cdecl)]
		private static extern uint SDL_GetWindowFlags(IntPtr window);
		[DllImport(lib, CallingConvention = CallingConvention.Cdecl)]
		private static extern int SDL_ShowSimpleMessageBox(uint flags, byte[] title, byte[] message, IntPtr window);
		private static byte[] Utf8(string s)
		{
			return Encoding.UTF8.GetBytes((s ?? "") + "\0");
		}
		public static void SetClipboard(string text)
		{
			try
			{
				SDLNative.SDL_SetClipboardText(SDLNative.Utf8(text));
			}
			catch
			{
			}
		}
		public static string GetClipboard()
		{
			try
			{
				IntPtr intPtr = SDLNative.SDL_GetClipboardText();
				if (intPtr == IntPtr.Zero)
				{
					return "";
				}
				int num = 0;
				while (Marshal.ReadByte(intPtr, num) != 0)
				{
					num++;
				}
				byte[] array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				SDLNative.SDL_free(intPtr);
				return Encoding.UTF8.GetString(array);
			}
			catch
			{
				return "";
			}
		}
		public static void MaximizeWindow(IntPtr window)
		{
			try
			{
				SDLNative.SDL_MaximizeWindow(window);
			}
			catch
			{
			}
		}
		public static bool IsWindowMaximized(IntPtr window)
		{
			try
			{
				return (SDLNative.SDL_GetWindowFlags(window) & 128u) != 0u;
			}
			catch
			{
				return false;
			}
		}
		public static void ShowError(string title, string message)
		{
			try
			{
				SDLNative.SDL_ShowSimpleMessageBox(16u, SDLNative.Utf8(title), SDLNative.Utf8(message), IntPtr.Zero);
			}
			catch
			{
			}
		}
	}
	// Same call shape as System.Windows.Forms.Clipboard, so the existing copy/paste code in Main.cs is unchanged.
	public static class Clipboard
	{
		public static void SetText(string text)
		{
			SDLNative.SetClipboard(text);
		}
		public static string GetText()
		{
			return SDLNative.GetClipboard();
		}
	}
}
