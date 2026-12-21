namespace JobTrack.Api.Services;

// The result of comparing a resume with a job description
public record MatchResult(
    int Score,                                  // 0–100
    string Summary,
    IReadOnlyList<string> MatchedKeywords,      // skills the JD asks for AND the resume shows
    IReadOnlyList<string> MissingKeywords,      // skills the JD asks for but the resume doesn't show
    string Engine);                             // "Azure OpenAI" or "Keyword analysis"

// Two implementations exist:
//   - AzureOpenAiResumeMatcher: uses a GPT model (used when Azure OpenAI is configured)
//   - KeywordResumeMatcher:     no AI, compares a list of known tech skills (works offline, free)
// Program.cs decides which one to register. Controllers only know this interface.
public interface IResumeMatcher
{
    Task<MatchResult> MatchAsync(string resumeText, string jobDescription, CancellationToken cancellationToken = default);
}

// Thrown when the matching service fails (for example, Azure OpenAI is down or the key is wrong)
public class ResumeMatchException : Exception
{
    public ResumeMatchException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}
