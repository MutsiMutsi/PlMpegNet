using System;

namespace PlMpegNet.Samples.VideoPlayer
{
	/// <summary>
	/// The main class.
	/// </summary>
	public static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] args)
		{
			try
			{

				using (var game = new Game1(@"C:\Users\mitch\Desktop\mg_tmp\4k.mpg"))
					game.Run();
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
			}
		}
	}
}
