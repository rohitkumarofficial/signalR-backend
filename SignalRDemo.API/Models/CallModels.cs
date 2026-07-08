namespace SignalRDemo.Api.Models;

public record CallModel(
    int BedIndex,
    int CallIndex,
    int EscalationIndex,
    bool IsServiceCall,
    int ServiceLevel,
    string PlacedStartTimeUtc,
    string BaseTime,
    bool IsViewed,
    bool IsCancelled
);

public record SnapshotModel(
    string FacilityGuid,
    string ConfigRevision,
    List<CallModel> ActiveCalls,
    List<int> ActiveSwings
);
