using AICodeReviewer.Models;

namespace AICodeReviewer.Services
{
    public class CodeReviewService
    {
        private readonly OllamaService _ollamaService;

        public CodeReviewService(OllamaService ollamaService)
        {
            _ollamaService = ollamaService;
        }

        public async Task<List<ReviewResponse>> ReviewDirectoryAsync(string directory)
        {
            var results = new List<ReviewResponse>();
            var csFiles = Directory.GetFiles(directory, "*.cs", SearchOption.AllDirectories);

            foreach (var file in csFiles)
            {
                var code = await File.ReadAllTextAsync(file);
                var prompt = $"You are a .NET expert. Review the following C# file for issues, improvements, and clean code practices:\n\nFile: {Path.GetFileName(file)}\n\n{code}";
                var review = await _ollamaService.ReviewCodeAsync("mistral", prompt);

                var response = new ReviewResponse
                {
                    FileName = file,
                    Suggestion = review
                };

                results.Add(response);
            }

            return results;
        }
    }
}
