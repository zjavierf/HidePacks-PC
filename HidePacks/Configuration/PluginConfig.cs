using System.Collections.Generic;
using System.Runtime.CompilerServices;
using IPA.Config.Stores;
using IPA.Config.Stores.Attributes;
using IPA.Config.Stores.Converters;

[assembly: InternalsVisibleTo(GeneratedStore.AssemblyVisibilityTarget)]

namespace HidePacks.Configuration;

internal class PluginConfig
{
    public static PluginConfig Instance { get; set; } = null!;

    [UseConverter(typeof(ListConverter<string>))]
    public virtual List<string> Hidden { get; set; } = new();
}