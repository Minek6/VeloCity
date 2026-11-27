using System.Globalization;
using System.Text.Json;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Common.Services.Routing;

public class OsrmRoutingService(HttpClient httpClient)
    : IOsrmRoutingService
{
    public async Task<List<RouteGeometrySegmentDto>>
        GetSegmentsAsync(
            IReadOnlyList<RouteWaypointDto> waypoints,
            CancellationToken ct)
    {
        if (waypoints.Count < 2)
        {
            throw new ConflictException(
                "Trasa musi posiadać przynajmniej dwa przystanki.");
        }

        var coordinates = string.Join(";",
            waypoints.Select(point =>
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"{point.Longitude},{point.Latitude}"
                )
            ));

        var url =
            $"route/v1/driving/{coordinates}" +
            "?overview=false" +
            "&geometries=geojson" +
            "&steps=true" +
            "&alternatives=false";

        using var response = await httpClient.GetAsync(
            url, ct);

        using var stream = await response.Content
            .ReadAsStreamAsync(ct);

        using var document = await JsonDocument
            .ParseAsync(stream, cancellationToken: ct);

        var root = document.RootElement;

        var code = root.GetProperty("code").GetString();

        if (!response.IsSuccessStatusCode || code != "Ok")
        {
            throw new ConflictException(
                $"OSRM nie wyznaczył trasy: {code}");
        }

        var route = root.GetProperty("routes")[0];

        var legs = route.GetProperty("legs");

        if (legs.GetArrayLength() != waypoints.Count - 1)
        {
            throw new ConflictException(
                "Niepoprawna liczba odcinków trasy.");
        }

        var segments =
            new List<RouteGeometrySegmentDto>();

        for (int i = 0; i < legs.GetArrayLength(); i++)
        {
            var leg = legs[i];

            var segmentCoordinates = new List<double[]>();

            foreach (var step in leg
                .GetProperty("steps").EnumerateArray())
            {
                var points = step
                    .GetProperty("geometry")
                    .GetProperty("coordinates");

                foreach (var point in points.EnumerateArray())
                {
                    var longitude = point[0].GetDouble();
                    var latitude = point[1].GetDouble();

                    // Pomijamy powtarzające się punkty
                    // pomiędzy kolejnymi fragmentami.
                    if (segmentCoordinates.Count > 0)
                    {
                        var last = segmentCoordinates[^1];

                        if (last[0] == longitude &&
                            last[1] == latitude)
                        {
                            continue;
                        }
                    }

                    segmentCoordinates.Add(
                        new[] { longitude, latitude });
                }
            }

            if (segmentCoordinates.Count == 1)
            {
                segmentCoordinates.Add(
                    (double[])segmentCoordinates[0].Clone());
            }

            if (segmentCoordinates.Count < 2)
            {
                throw new ConflictException(
                    "OSRM zwrócił niepoprawną geometrię odcinka.");
            }

            segments.Add(new RouteGeometrySegmentDto(
                waypoints[i].RouteStopId,
                waypoints[i + 1].RouteStopId,
                leg.GetProperty("distance").GetDouble(),
                segmentCoordinates
            ));
        }

        return segments;
    }
}