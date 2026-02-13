using System.Runtime.CompilerServices;

namespace ThreadSafeFileHandler
{
    internal class Program
    {
        private const string FilePath = "/log/out.txt";
        private static int _counter = 0;


        static void Main(string[] args)
        {
            
            // lock
            // lock vs mutex vs semaphore

            // you need counter to keep track of how many threads are accessing the file thread safe
            // Thread safe file writer using lock
            // interlocked increment and decrement to keep track of how many threads are accessing the file


            try           
            {
                var logFileWriter = new LogFileWriter(FilePath);
                logFileWriter.CreateDirectoryIfNotExists();

                var logFileWorker = new LogFileWorker(logFileWriter);

                Parallel.For(0, 10, i =>
                {
                    logFileWorker.DoWork();
                });

                Console.WriteLine("All log entries have been written.");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public static int IncrementCounter()
        {
            return Interlocked.Increment(ref _counter);
        }

        public static string GetTimestamp()
        {
            return DateTime.Now.ToString("HH:mm:ss.fff");
        }
    }
}
