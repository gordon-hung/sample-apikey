namespace SampleApiKey.WebApiTests;

public class SwaggerTests
{
	[Fact]
	public async Task Swagger_Document_Is_Generated()
	{
		using var factory = new CustomWebApplicationFactory(_ => { });
		using var client = factory.CreateClient();

		var document = await client.GetStringAsync("/swagger/v1/swagger.json");

		Assert.Contains("/api/WeatherForecast", document, StringComparison.OrdinalIgnoreCase);
	}
}
