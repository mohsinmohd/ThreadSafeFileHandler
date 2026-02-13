using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreadSafeFileHandler
{
    internal class LogFileWorker
    {
        private readonly LogFileWriter _logFileWriter;

        public LogFileWorker(LogFileWriter logFileWriter)
        {
            _logFileWriter = logFileWriter;
        }

        public void DoWork()
        {
            try
            {
                int threadId = Thread.CurrentThread.ManagedThreadId;

                for (int i = 0; i < 10; i++)
                {
                    int lineNumber = Program.IncrementCounter();
                    string timestamp = Program.GetTimestamp();
                    _logFileWriter.AppendLine(lineNumber, threadId, timestamp);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred in LogFileWorker: {ex.Message}");
            }
        }
    }
}