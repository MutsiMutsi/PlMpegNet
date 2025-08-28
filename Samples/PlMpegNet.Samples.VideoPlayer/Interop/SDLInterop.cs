using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlMpegNet.Samples.VideoPlayer.MonoGame.Interop
{
	using System;
	using System.Runtime.InteropServices;

	public static class SdlGlInterop
	{
		// SDL2 OpenGL proc loader
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr SDL_GL_GetProcAddress(string proc);

		// --- OpenGL delegate definitions ---
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void GlBindTextureDelegate(uint target, uint texture);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void GlTexImage2DDelegate(
			uint target, int level, int internalformat,
			int width, int height, int border,
			uint format, uint type, IntPtr pixels);

		// --- Bound function pointers ---
		private static GlBindTextureDelegate glBindTexture = null!;
		private static GlTexImage2DDelegate glTexImage2D = null!;

		public static void LoadGL()
		{
			glBindTexture = LoadFunction<GlBindTextureDelegate>("glBindTexture");
			glTexImage2D = LoadFunction<GlTexImage2DDelegate>("glTexImage2D");
		}

		private static T LoadFunction<T>(string name) where T : Delegate
		{
			var proc = SDL_GL_GetProcAddress(name);
			if (proc == IntPtr.Zero)
				throw new InvalidOperationException($"Failed to load GL function {name}");
			return Marshal.GetDelegateForFunctionPointer<T>(proc);
		}

		// Wrapper for your UploadPlaneDirect
		public static unsafe void UploadPlaneDirect(int glTexture, IntPtr dataPtr, int width, int height)
		{
			const uint GL_TEXTURE_2D = 0x0DE1;
			const uint GL_LUMINANCE = 0x1909; // PixelInternalFormat.Luminance
			const uint GL_RED = 0x1903; // PixelFormat.Red
			const uint GL_UNSIGNED_BYTE = 0x1401; // PixelType.UnsignedByte

			glBindTexture(GL_TEXTURE_2D, (uint)glTexture);
			glTexImage2D(
				GL_TEXTURE_2D, 0,
				(int)GL_LUMINANCE,
				width, height, 0,
				GL_RED, GL_UNSIGNED_BYTE,
				dataPtr);
		}
	}
}
