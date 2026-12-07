using System;
using System.IO;

namespace VetClinic.Common
{
    public static class Logger
    {
        private static string fileName = "log.txt";

        public static void Log(string message)
        {
            try
            {
                string newMessage = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + message;
                using (StreamWriter writer = new StreamWriter(fileName, true))
                {
                    writer.WriteLine(newMessage);
                }
            }
            catch
            {
            }
        }
    }
}