using System.Collections.Concurrent;
using System.Diagnostics;

namespace FluentAvalonia.UI.Controls;

internal record struct HostKey(string? Id, int? Hash);

internal static class FAOverlayDialogManager
{
    private static readonly ConcurrentDictionary<HostKey, FAOverlayDialogHost> Hosts = new();

    public static void RegisterHost(FAOverlayDialogHost host, string? id, int? hash)
    {
        Debug.WriteLine("Count: " + Hosts.Count);
        Hosts.TryAdd(new HostKey(id, hash), host);
    }

    public static void UnregisterHost(string? id, int? hash)
    {
        Hosts.TryRemove(new HostKey(id, hash), out _);
    }

    public static FAOverlayDialogHost? GetHost(string? id, int? hash)
    {
        HostKey? key = hash is null
            ? Hosts.Keys.Where(k => k.Id == id).ToArray().FirstOrDefault()
            : Hosts.Keys.FirstOrDefault(k => k.Id == id && k.Hash == hash);
        if (key is null)
        {
            Debug.Assert(false,
                "FAOverlayDialogHost not found. Please ensure the host is properly set up with one of below method:\n" +
                "1. Use TioWindow or which includes a default FAOverlayDialogHost in their control templates, or\n" +
                "2. Add an FAOverlayDialogHost control with a HostId property to your view.");
            return null;
        }

        return Hosts.TryGetValue(key.Value, out var host) ? host : null;
    }
}