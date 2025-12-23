using System.Diagnostics;
using System.Text;
using UglyToad.PdfPig;


string pdfPath = @$"C:\Users\Viktor\Desktop\olamatemp\Design_Patterns_Summary.pdf";
string question = "Summarize the main points of the document.";

string text = ExtractTextFromPdf(pdfPath);
List<string> chunks = ChunkText(text, 500);

foreach (var chunk in chunks)
{
    string response = QueryMistral(chunk, question);
    Console.WriteLine("---- RESPONSE ----");
    Console.WriteLine(response);
}


static string ExtractTextFromPdf(string path)
{
    var sb = new StringBuilder();
    using var document = PdfDocument.Open(path);
    foreach (var page in document.GetPages())
    {
        sb.AppendLine(page.Text);
    }
    return sb.ToString();
}

static List<string> ChunkText(string text, int wordLimit)
{
    var words = text.Split(' ');
    var chunks = new List<string>();
    for (int i = 0; i < words.Length; i += wordLimit)
    {
        var chunk = string.Join(" ", words.Skip(i).Take(wordLimit));
        chunks.Add(chunk);
    }
    return chunks;
}

static string QueryMistral(string chunk, string question)
{
    string prompt = $"Based on the following document chunk:\n\n{chunk}\n\nAnswer this: {question}";

    var startInfo = new ProcessStartInfo
    {
        FileName = "C:\\Users\\Viktor\\AppData\\Local\\Programs\\Ollama\\ollama.exe",
        Arguments = "run mistral",
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        UseShellExecute = false,
        CreateNoWindow = true
    };

    using var process = new Process { StartInfo = startInfo };
    process.Start();

    using var writer = process.StandardInput;
    writer.WriteLine(prompt);
    writer.Close();

    string output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return output;
}