using System.Collections.Concurrent;

namespace SignalRDemo.Api.Services;

public interface ICallBroadcastService
{
    void AddConnection(string groupName, string connectionId);
    void RemoveConnection(string groupName, string connectionId);
    void RemoveAllConnectionGroups(string connectionId);
    // In ICallBroadcastService interface — add this
    void NotifyCallCancelled(string groupName, int callIndex);
    IReadOnlyCollection<string> GetActiveGroups();
}

public class CallBroadcastService : ICallBroadcastService
{
    private readonly ConcurrentDictionary<string, HashSet<string>> _groupConnections = new();
    private readonly ConcurrentDictionary<string, HashSet<string>> _connectionGroups = new();
    private readonly object _lock = new();

    public void AddConnection(string groupName, string connectionId)
    {
        lock (_lock)
        {
            _groupConnections.GetOrAdd(groupName, _ => new()).Add(connectionId);
            _connectionGroups.GetOrAdd(connectionId, _ => new()).Add(groupName);
        }
    }

    public void RemoveConnection(string groupName, string connectionId)
    {
        lock (_lock)
        {
            if (_groupConnections.TryGetValue(groupName, out var conns))
                conns.Remove(connectionId);
            if (_connectionGroups.TryGetValue(connectionId, out var groups))
                groups.Remove(groupName);
        }
    }

    public void RemoveAllConnectionGroups(string connectionId)
    {
        lock (_lock)
        {
            if (_connectionGroups.TryRemove(connectionId, out var groups))
            {
                foreach (var g in groups)
                    if (_groupConnections.TryGetValue(g, out var conns))
                        conns.Remove(connectionId);
            }
        }
    }

    public IReadOnlyCollection<string> GetActiveGroups()
    {
        lock (_lock)
        {
            return _groupConnections
                .Where(k => k.Value.Count > 0)
                .Select(k => k.Key)
                .ToList();
        }
    }

    // In CallBroadcastService class — add this
    public void NotifyCallCancelled(string groupName, int callIndex)
    {
        // nothing needed here for now — 
        // the simulator already caps at 5 calls
    }
}