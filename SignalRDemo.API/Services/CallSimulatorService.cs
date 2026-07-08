using Microsoft.AspNetCore.SignalR;
using SignalRDemo.Api.Hubs;
using SignalRDemo.Api.Models;
using SignalRDemo.API.Hubs;
using System.Collections.Concurrent;

namespace SignalRDemo.Api.Services;

public class CallSimulatorService : BackgroundService
{
    private readonly IHubContext<CallActivityHub> _hubContext;
    private readonly ICallBroadcastService _broadcastService;
    private readonly ILogger<CallSimulatorService> _logger;
    private readonly Random _rng = new();
    private int _nextCallIndex = 100;

    // THIS IS WHAT WAS MISSING — the constructor
    public CallSimulatorService(
        IHubContext<CallActivityHub> hubContext,
        ICallBroadcastService broadcastService,
        ILogger<CallSimulatorService> logger)
    {
        _hubContext = hubContext;
        _broadcastService = broadcastService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Call simulator started");

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

            var activeGroups = _broadcastService.GetActiveGroups();

            _logger.LogInformation(
                "Simulator tick — active groups: {Count} — {Groups}",
                activeGroups.Count(),
                string.Join(", ", activeGroups));

            if (!activeGroups.Any()) continue;

            foreach (var group in activeGroups)
            {
                await PushCallPlaced(group, stoppingToken);
            }
        }
    }

    private async Task PushCallPlaced(string group, CancellationToken ct)
    {
        var callIndex = _nextCallIndex++;

        var call = new CallModel(
            BedIndex: _rng.Next(100, 200),
            CallIndex: callIndex,
            EscalationIndex: _rng.Next(0, 3),
            IsServiceCall: false,
            ServiceLevel: 0,
            PlacedStartTimeUtc: DateTime.UtcNow.ToString("O"),
            BaseTime: DateTime.UtcNow.ToString("O"),
            IsViewed: false,
            IsCancelled: false
        );

        _logger.LogInformation(
            "Pushing callPlaced to group {Group}: bed {Bed} callIndex {Index}",
            group, call.BedIndex, callIndex);

        await _hubContext.Clients
            .Group(group)
            .SendAsync("callPlaced", call, ct);
    }
}