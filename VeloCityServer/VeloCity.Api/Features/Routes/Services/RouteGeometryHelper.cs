using System.Security.Cryptography;
using System.Text.Json;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Routes.DTOs;
using Route = VeloCity.Api.Models.Route;

namespace VeloCity.Api.Features.Routes.Services;

public static class RouteGeometryHelper
{
    public static List<RouteWaypointDto> GetWaypoints(
        Route route)
    {
        return route.RouteStops
            .OrderBy(rs => rs.Sequence)
            .Select(rs => new RouteWaypointDto(
                rs.Id,
                rs.Stop.Longitude,
                rs.Stop.Latitude
            ))
            .ToList();
    }

    public static void ValidateWaypoints(
        IReadOnlyList<RouteWaypointDto> waypoints)
    {
        if (waypoints.Count < 2)
        {
            throw new ConflictException(
                "Trasa musi posiadać przynajmniej " +
                "dwa przystanki.");
        }

        if (waypoints.Any(point =>
            !double.IsFinite(point.Longitude) ||
            !double.IsFinite(point.Latitude) ||
            Math.Abs(point.Longitude) > 180 ||
            Math.Abs(point.Latitude) > 90 ||
            (point.Longitude == 0 &&
             point.Latitude == 0)))
        {
            throw new ConflictException(
                "Trasa zawiera przystanki " +
                "z niepoprawnymi współrzędnymi.");
        }
    }

    public static string CalculateHash(
        IReadOnlyList<RouteWaypointDto> waypoints)
    {
        var bytes = JsonSerializer
            .SerializeToUtf8Bytes(waypoints);

        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }

    public static RouteGeometryDto? GetSavedGeometry(
        Route route)
    {
        if (string.IsNullOrWhiteSpace(
                route.GeometryJson) ||
            string.IsNullOrWhiteSpace(
                route.GeometryInputHash))
        {
            return null;
        }

        var waypoints = GetWaypoints(route);

        var currentHash = CalculateHash(waypoints);

        if (currentHash != route.GeometryInputHash)
        {
            return null;
        }

        return JsonSerializer
            .Deserialize<RouteGeometryDto>(
                route.GeometryJson);
    }
}