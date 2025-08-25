using Microsoft.SemanticKernel;
using MyFirstCopilot.Entities;
using System.ComponentModel;
using System.Globalization;
using System.Net.Http.Json;
namespace MyFirstCopilot.Plugins.Native;

public class SpaceStationPlugin
{
    [KernelFunction, Description("Retrieve information about the current location of the International Space Station (ISS)")]
    public async Task<string> GetISSInfo()
    {
        HttpClient client = new() { BaseAddress = new Uri("https://api.wheretheiss.at/") };
        HttpResponseMessage response = await client.GetAsync("v1/satellites/25544");
        SpaceStationInfo? spaceStationInfo = await response.Content.ReadFromJsonAsync<SpaceStationInfo>();
        return spaceStationInfo is null ? "Something went wrong while contacting external API" : spaceStationInfo.ToString();
    }

    [KernelFunction, Description("Returns position, current time offset, country code, google maps url and timezone id in JSON format for a given set of coordinates in the format of longitude,latitude")]
    public async Task<string> GetLocationInfo([Description("Latitude of position")] float latitude,
                                          [Description("Longitude of position")] float longitude)
    {
        HttpClient client = new() { BaseAddress = new Uri("https://api.wheretheiss.at/") };
        HttpResponseMessage response = await client.GetAsync($"v1/coordinates/{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}");
        LocationInfo? locationInfo = await response.Content.ReadFromJsonAsync<LocationInfo>();
        return locationInfo is null ? "Something went wrong while contacting external API" : locationInfo.ToString();
    }
}