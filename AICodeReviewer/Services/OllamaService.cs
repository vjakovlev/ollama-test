using System.Diagnostics;

namespace AICodeReviewer.Services
{
    public class OllamaService
    {
        public async Task<string> ReviewCodeAsync(string modelName, string prompt)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "C:\\Users\\Viktor\\AppData\\Local\\Programs\\Ollama\\ollama.exe",
                Arguments = $"run {modelName}",
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = startInfo };
            process.Start();

            await process.StandardInput.WriteLineAsync(prompt);
            process.StandardInput.Close();

            string output = await process.StandardOutput.ReadToEndAsync();
            return output;
        }
    }
}
