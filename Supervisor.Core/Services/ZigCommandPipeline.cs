using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public interface IZigCommandHandler
{
    string MessageType { get; }
    Task HandleAsync(ZigFrame frame, CancellationToken cancellationToken = default);
}

public sealed class ZigCommandPipeline
{
    private readonly Dictionary<string, IZigCommandHandler> _handlers =
        new(StringComparer.OrdinalIgnoreCase);

    public void Register(IZigCommandHandler handler)
    {
        _handlers[handler.MessageType] = handler;
    }

    public async Task<bool> DispatchAsync(string payload, CancellationToken cancellationToken = default)
    {
        var frame = Parse(payload);
        if (string.IsNullOrWhiteSpace(frame.MessageType))
        {
            return false;
        }

        if (!_handlers.TryGetValue(frame.MessageType, out var handler))
        {
            return false;
        }

        await handler.HandleAsync(frame, cancellationToken);
        return true;
    }

    private static ZigFrame Parse(string payload)
    {
        var fields = payload.Split(',', StringSplitOptions.TrimEntries).ToList();
        var type = fields.Count > 0 ? fields[0] : string.Empty;
        return new ZigFrame
        {
            MessageType = type,
            Fields = fields,
            RawPayload = payload
        };
    }
}
