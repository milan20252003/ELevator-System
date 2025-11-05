using System;
using System.IO;
using System.Text;

namespace Elevator_Application
{
    // database helper class - simple file-based logging
    // can be upgraded to SQLite later by installing the NuGet package
    public class DatabaseHelper
    {
        private string logFilePath;

        public DatabaseHelper()
        {
            // log file in application folder
            logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ElevatorLog.txt");
            InitializeLogFile();
        }

        private void InitializeLogFile()
        {
            try
            {
                // create log file header if it doesn't exist
                if (!File.Exists(logFilePath))
                {
                    string header = "Elevator Event Log\r\n" +
                                   "==================\r\n" +
                                   "Format: Timestamp | EventType | Description | Floor | State\r\n" +
                                   "==================\r\n\r\n";
                    File.WriteAllText(logFilePath, header);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Log file init error: " + ex.Message);
            }
        }

        public void LogEvent(string eventType, string description, int floor, string state)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string logEntry = $"{timestamp} | {eventType} | {description} | Floor {floor} | {state}\r\n";

                // append to log file
                File.AppendAllText(logFilePath, logEntry);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Log error: " + ex.Message);
            }
        }

        public System.Data.DataTable GetRecentEvents(int count = 50)
        {
            // return empty table for now
            // can be implemented to read from log file
            return new System.Data.DataTable();
        }
    }
}

