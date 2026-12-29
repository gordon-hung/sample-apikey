using SampleApiKey.Application.WeatherForecasts.Query;
using SampleApiKey.Infrastructure.Authorization;
using SampleApiKey.WebApi.Controllers.WeatherForecasts.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace SampleApiKey.WebApi.Controllers.WeatherForecasts;

[ApiController]
[Route("api/[controller]")]
[ApiKeyAuthorize("ApiKeyPolicy")]
public class WeatherForecastController() : ControllerBase
{
	[HttpGet(Name = "GetWeatherForecast")]
	public IAsyncEnumerable<WeatherForecastQueryResponse> QueryAsync(
		[FromServices] ISender sender,
		[FromQuery] WeatherForecastQueryViewModel source)
		=> sender.CreateStream(
			new WeatherForecastQueryStreamRequest(source.Count),
			cancellationToken: HttpContext.RequestAborted);
}
