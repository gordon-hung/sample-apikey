using SampleApiKey.SharedKernel;

namespace SampleApiKey.Infrastructure;

internal class SequentialGuidGenerator : ISequentialGuidGenerator
{
	public Guid NewId() => SequentialGuid.GuidV7.NewGuid();
}
