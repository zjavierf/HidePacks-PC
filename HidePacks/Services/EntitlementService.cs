#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BeatSaberMarkupLanguage;

namespace HidePacks.Services;

internal sealed class EntitlementService : IDisposable
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(15);
    private static readonly Dictionary<string, (EntitlementStatus Status, DateTime CachedAtUtc)> SharedCache =
        new(StringComparer.Ordinal);
    private static readonly object CacheLock = new();

    internal static EntitlementService Shared { get; } = new();

    private readonly SemaphoreSlim _gate = new(1, 1);
    private CancellationTokenSource? _cts;
    private int _generation;
    private bool _disposed;

    internal void ClearCache()
    {
        lock (CacheLock)
        {
            SharedCache.Clear();
        }
    }

    internal async Task RefreshAsync(Func<bool> isStillActive, Action onUpdated, bool force = false)
    {
        if (_disposed)
        {
            return;
        }

        CancellationTokenSource cts = ReplaceCts(out int generation);

        await _gate.WaitAsync(cts.Token).ConfigureAwait(false);
        try
        {
            if (_disposed || generation != _generation || cts.IsCancellationRequested || !isStillActive())
            {
                return;
            }

            var snapshot = new List<PackState.Entry>(PackState.Entries);
            bool anyUpdated = false;
            DateTime nowUtc = DateTime.UtcNow;
            IEntitlementModel? entitlementModel = null;
            bool resolvedModel = false;

            for (int i = 0; i < snapshot.Count; i++)
            {
                var entry = snapshot[i];
                if (_disposed || generation != _generation || cts.IsCancellationRequested || !isStillActive())
                {
                    return;
                }

                if (!entry.Dlc || string.IsNullOrEmpty(entry.Id))
                {
                    continue;
                }

                bool hasCached = false;
                EntitlementStatus cachedStatus = default;
                if (!force)
                {
                    lock (CacheLock)
                    {
                        if (SharedCache.TryGetValue(entry.Id, out var cached) &&
                            nowUtc - cached.CachedAtUtc < CacheTtl)
                        {
                            hasCached = true;
                            cachedStatus = cached.Status;
                        }
                    }
                }

                if (hasCached)
                {
                    if (entry.Entitlement != cachedStatus)
                    {
                        entry.Entitlement = cachedStatus;
                        anyUpdated = true;
                    }

                    continue;
                }

                if (!resolvedModel)
                {
                    resolvedModel = true;
                    try
                    {
                        entitlementModel = BeatSaberUI.DiContainer?.TryResolve<IEntitlementModel>();
                    }
                    catch (Exception ex)
                    {
                        Plugin.Log.Warn($"Could not resolve IEntitlementModel: {ex.Message}");
                        return;
                    }

                    if (entitlementModel == null)
                    {
                        return;
                    }
                }

                try
                {
                    EntitlementStatus status = await entitlementModel!.GetPackEntitlementStatusAsync(entry.Id, cts.Token);
                    if (_disposed || generation != _generation || cts.IsCancellationRequested || !isStillActive())
                    {
                        return;
                    }

                    lock (CacheLock)
                    {
                        SharedCache[entry.Id] = (status, DateTime.UtcNow);
                    }

                    if (entry.Entitlement != status)
                    {
                        entry.Entitlement = status;
                        anyUpdated = true;
                    }
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception ex)
                {
                    Plugin.Log.Debug($"Entitlement check failed for {entry.Id}: {ex.Message}");
                }
            }

            if (anyUpdated && !_disposed && generation == _generation && isStillActive())
            {
                onUpdated();
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            _gate.Release();
            DisposeIfCurrent(cts);
        }
    }

    internal void Cancel()
    {
        Interlocked.Increment(ref _generation);
        var cts = _cts;
        _cts = null;
        CancelAndDispose(cts);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Cancel();
        _gate.Dispose();
    }

    private CancellationTokenSource ReplaceCts(out int generation)
    {
        generation = Interlocked.Increment(ref _generation);
        var previous = _cts;
        var next = new CancellationTokenSource();
        _cts = next;
        CancelAndDispose(previous);
        return next;
    }

    private void DisposeIfCurrent(CancellationTokenSource cts)
    {
        if (ReferenceEquals(_cts, cts))
        {
            _cts = null;
        }

        cts.Dispose();
    }

    private static void CancelAndDispose(CancellationTokenSource? cts)
    {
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
}