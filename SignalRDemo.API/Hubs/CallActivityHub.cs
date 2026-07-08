using Microsoft.AspNetCore.SignalR;
using SignalRDemo.Api.Hubs;
using SignalRDemo.Api.Models;
using SignalRDemo.Api.Services;

namespace SignalRDemo.API.Hubs;

public class CallActivityHub : Hub
{
    private readonly ILogger<CallActivityHub> _logger;
    private readonly ICallBroadcastService _broadcastService;

    public CallActivityHub(
        ILogger<CallActivityHub> logger,
        ICallBroadcastService broadcastService)
    {
        _logger = logger;
        _broadcastService = broadcastService;
    }

    public override Task OnConnectedAsync()
    {
        _logger.LogInformation("Client connected: {Id}", Context.ConnectionId);
        return base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Client disconnected: {Id}", Context.ConnectionId);
        _broadcastService.RemoveAllConnectionGroups(Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task<SnapshotModel> ConnectToDialString(
        string facilityGuid, string dialString)
    {
        var groupName = HubGroupNames.ForDialString(facilityGuid, dialString);

        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        _broadcastService.AddConnection(groupName, Context.ConnectionId);

        _logger.LogInformation(
            "Connection {Id} joined group {Group}",
            Context.ConnectionId, groupName);

        return new SnapshotModel(
            FacilityGuid: facilityGuid,
            ConfigRevision: "v1.0",
            ActiveCalls: new List<CallModel>
            {
                new CallModel(
                    BedIndex: 101,
                    CallIndex: 1,
                    EscalationIndex: 0,
                    IsServiceCall: false,
                    ServiceLevel: 0,
                    PlacedStartTimeUtc: DateTime.UtcNow.ToString("O"),
                    BaseTime: DateTime.UtcNow.ToString("O"),
                    IsViewed: false,
                    IsCancelled: false
                )
            },
            ActiveSwings: new List<int>()
        );
    }

    public async Task DisconnectFromDialString(
        string facilityGuid, string dialString)
    {
        var groupName = HubGroupNames.ForDialString(facilityGuid, dialString);

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        _broadcastService.RemoveConnection(groupName, Context.ConnectionId);

        _logger.LogInformation(
            "Connection {Id} left group {Group}",
            Context.ConnectionId, groupName);
    }

    public async Task PlaceCall(
        string facilityGuid, string dialString, int bedIndex)
    {
        var groupName = HubGroupNames.ForDialString(facilityGuid, dialString);

        var call = new CallModel(
            BedIndex: bedIndex,
            CallIndex: new Random().Next(1000, 9999),
            EscalationIndex: 0,
            IsServiceCall: false,
            ServiceLevel: 0,
            PlacedStartTimeUtc: DateTime.UtcNow.ToString("O"),
            BaseTime: DateTime.UtcNow.ToString("O"),
            IsViewed: false,
            IsCancelled: false
        );

        _logger.LogInformation(
            "Call placed by {Id} for bed {Bed} — group {Group}",
            Context.ConnectionId, bedIndex, groupName);

        await Clients.Group(groupName).SendAsync("callPlaced", call);
    }

    public async Task CancelCall(
        string facilityGuid, string dialString, int bedIndex, int callIndex)
    {
        var groupName = HubGroupNames.ForDialString(facilityGuid, dialString);

        var call = new CallModel(
            BedIndex: bedIndex,
            CallIndex: callIndex,
            EscalationIndex: 0,
            IsServiceCall: false,
            ServiceLevel: 0,
            PlacedStartTimeUtc: DateTime.UtcNow.ToString("O"),
            BaseTime: DateTime.UtcNow.ToString("O"),
            IsViewed: false,
            IsCancelled: true
        );

        _logger.LogInformation(
            "Call {CallIndex} on bed {Bed} cancelled — group {Group}",
            callIndex, bedIndex, groupName);

        await Clients.Group(groupName).SendAsync("callCanceled", call);
    }
}