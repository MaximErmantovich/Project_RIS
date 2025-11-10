using System;
using System.IO;

namespace ConsoleApp.Services
{
    public class FileService
    {
        public void LogError(string error)
        {
            try
            {
                File.AppendAllText("errors.log", $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {error}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось записать в лог: {ex.Message}");
            }
        }
    }
}
