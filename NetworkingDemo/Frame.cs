namespace NetworkingDemo;

internal record Frame(
    string Data,
    int SourceId,
    int DestinationId
);