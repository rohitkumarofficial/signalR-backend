namespace SignalRDemo.Api.Hubs;

public static class HubGroupNames
{
    public static string ForDialString(string facilityGuid, string dialString)
        => $"facility:{facilityGuid}:dialstring:{dialString}";
}