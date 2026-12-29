using MediatR;

namespace SampleApiKey.Application.WeatherForecasts.Query;
public record WeatherForecastQueryStreamRequest(
	int Count) : IStreamRequest<WeatherForecastQueryResponse>;
