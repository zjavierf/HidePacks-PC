#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;

namespace HidePacks.Services;

internal sealed class StatusMessageController : IDisposable
{
    private const int DefaultMessageMs = 3000;

    private CancellationTokenSource? _cts;

    internal bool IsShown { get; private set; }

    internal async Task ShowAppliedAsync(
        Func<bool> isStillActive,
        Action onStateChanged,
        int durationMs = DefaultMessageMs)
    {
        Cancel();
        var cts = new CancellationTokenSource();
        _cts = cts;
        IsShown = true;
        onStateChanged();

        try
        {
            await Task.Delay(durationMs, cts.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        finally
        {
            if (ReferenceEquals(_cts, cts))
            {
                _cts = null;
            }

            cts.Dispose();
        }

        if (!isStillActive() || cts.IsCancellationRequested)
        {
            return;
        }

        IsShown = false;
        onStateChanged();
    }

    internal void Clear()
    {
        Cancel();
        IsShown = false;
    }

    private void Cancel()
    {
        var cts = _cts;
        _cts = null;
        if (cts == null)
        {
            return;
        }

        try
        {
            cts.Cancel();
        }
        catch (ObjectDisposedException)
        {
        }
        finally
        {
            cts.Dispose();
        }
    }

    public void Dispose() => Cancel();
}