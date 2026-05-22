namespace TAMP.Domain.Entities;

public class Element : Entity
{
    private readonly List<SelectorStrategy> _strategies = new();

    public int PageObjectId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string ElementType { get; private set; } = string.Empty;

    public IReadOnlyList<SelectorStrategy> Strategies => _strategies.AsReadOnly();

    private Element() { }

    public static Element Create(int pageObjectId, string name, string elementType, string description = "")
    {
        return new Element
        {
            PageObjectId = pageObjectId,
            Name = name,
            ElementType = elementType,
            Description = description
        };
    }

    public void AddStrategy(SelectorStrategy strategy)
    {
        _strategies.Add(strategy);
    }
}

public class SelectorStrategy : Entity
{
    public int ElementId { get; private set; }
    public SelectorType Type { get; private set; }
    public string Value { get; private set; } = string.Empty;
    public int Priority { get; private set; }

    private SelectorStrategy() { }

    public static SelectorStrategy Create(SelectorType type, string value, int priority)
    {
        return new SelectorStrategy
        {
            Type = type,
            Value = value,
            Priority = priority
        };
    }
}

public enum SelectorType
{
    DataTestId = 1,
    Id = 2,
    Css = 3,
    XPath = 4,
    Text = 5
}

public class PageObject : Entity
{
    private readonly List<Element> _elements = new();

    public int SystemId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? UrlPattern { get; private set; }

    public IReadOnlyList<Element> Elements => _elements.AsReadOnly();

    private PageObject() { }

    public static PageObject Create(int systemId, string name, string description = "", string? urlPattern = null)
    {
        return new PageObject
        {
            SystemId = systemId,
            Name = name,
            Description = description,
            UrlPattern = urlPattern
        };
    }

    public void AddElement(Element element)
    {
        _elements.Add(element);
    }
}

public class ActionType : Entity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    private ActionType() { }

    public static ActionType Create(string code, string name, string description = "")
    {
        return new ActionType
        {
            Code = code.ToUpperInvariant(),
            Name = name,
            Description = description
        };
    }
}
