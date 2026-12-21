namespace JobTrack.Api.Services;

// Settings read from the "AzureOpenAI" section of configuration.
// Endpoint and Deployment go in appsettings.json; ApiKey goes in User Secrets (never in Git).
public class AzureOpenAiOptions
{
    public const string SectionName = "AzureOpenAI";

    public string Endpoint { get; set; } = string.Empty;     // e.g. https://my-resource.openai.azure.com/
    public string Deployment { get; set; } = string.Empty;   // the deployment name you chose, e.g. gpt-4o-mini
    public string ApiKey { get; set; } = string.Empty;
    public string ApiVersion { get; set; } = "2024-10-21";

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Endpoint) &&
        !string.IsNullOrWhiteSpace(Deployment) &&
        !string.IsNullOrWhiteSpace(ApiKey);
}
