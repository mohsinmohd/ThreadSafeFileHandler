using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreadSafeFileHandler
{
    internal class LogFileWriter
    {
        private static readonly object _fileLock = new object();
        private readonly string _filePath = string.Empty;

        public LogFileWriter(string filePath)
        {
            _filePath = filePath;
        }
        
        public void CreateDirectoryIfNotExists()
        {
            try
            {
                var info = Directory.CreateDirectory(Path.GetDirectoryName(_filePath));
                Console.WriteLine($"Directory created or already exists: {info.FullName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating directory: {ex.Message}");
            }
        }

        public void InitializeFile(string timestamp)
        {
            try
            {
                lock (_fileLock)
                {
                    File.WriteAllText(_filePath, $"0, 0, {timestamp}{Environment.NewLine}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to initialize file: {ex}");
                throw;
            }
        }

        public void AppendLine(int lineNumber, int threadId, string timestamp)
        {
            try
            {
                lock (_fileLock)
                {
                    File.AppendAllText(_filePath, $"{lineNumber}, {threadId}, {timestamp}{Environment.NewLine}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Write error: {ex}");
                throw;
            }
        }
    }
}
