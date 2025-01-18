using System.IO;

namespace Cookbook.Utils
{
	public static class Logger
	{
		public static void LogInfo(string message)
		{
			var loggerDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Logger");
			if (!Directory.Exists(loggerDirectory))
			{
				Directory.CreateDirectory(loggerDirectory);
			}

			var logFile = Path.Combine(loggerDirectory, "log.txt");
			if (!File.Exists(logFile))
			{
				File.Create(logFile).Close();
			}

			using (StreamWriter writer = new StreamWriter(File.Open(logFile, FileMode.Append)))
			{
				writer.WriteLine($"[INFO][{DateTime.Now}]: {message}");
			}
		}
	}
}