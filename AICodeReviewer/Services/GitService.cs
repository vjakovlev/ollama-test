using LibGit2Sharp;

namespace AICodeReviewer.Services
{
    public class GitService
    {
        public string CloneRepository(string repoUrl)
        {
            var tempPath = Path.Combine(@"C:\Users\Viktor\Desktop\olamatemp\temp", Guid.NewGuid().ToString());

            Repository.Clone(repoUrl, tempPath);

            return tempPath;
        }
    }
}
