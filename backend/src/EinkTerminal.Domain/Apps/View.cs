using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Apps;

public sealed class View : Entity<ViewId>
{
    private View()
    {
    }

    public string Key { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public Template Template { get; private set; }

    public string Entry { get; private set; } = string.Empty;

    public static View Create(string key, string name, Template template, string entry)
    {
        return new View
        {
            Id = ViewId.New(),
            Key = key,
            Name = name,
            Template = template,
            Entry = entry,
        };
    }

    internal void Rename(string name) => Name = name;

    internal void UpdateFrom(View definition)
    {
        Name = definition.Name;
        Template = definition.Template;
        Entry = definition.Entry;
    }
}
