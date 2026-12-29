using SampleApiKey.Core.ApiKeys;

namespace SampleApiKey.Infrastructure.ApiKeys;
public record ApiKeyOptions
{
	public IReadOnlyCollection<ApiKeyEntity> ApiKeys { get; set; } = [];
}
