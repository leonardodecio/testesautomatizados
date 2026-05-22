using TAMP.Domain.Exceptions;

namespace TAMP.Domain.Entities;

/// <summary>
/// Represents a system under test (SUT).
/// A system groups related test cases and page objects.
/// </summary>
public class System : Entity
{
    private readonly List<TestCase> _testCases = new();
    private readonly List<PageObject> _pageObjects = new();

    /// <summary>
    /// Name of the system (e.g., "CRM", "E-commerce", "Portal Administrativo").
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Description of the system's purpose.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// Base URL of the system (e.g., "https://app.example.com").
    /// </summary>
    public string? BaseUrl { get; private set; }

    /// <summary>
    /// Whether this system is currently active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Environment identifier (e.g., "DEV", "QA", "STAGING", "PROD").
    /// </summary>
    public string? Environment { get; private set; }

    /// <summary>
    /// When this system was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// When this system was last modified.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// Test cases associated with this system.
    /// </summary>
    public IReadOnlyList<TestCase> TestCases => _testCases.AsReadOnly();

    /// <summary>
    /// Page objects associated with this system.
    /// </summary>
    public IReadOnlyList<PageObject> PageObjects => _pageObjects.AsReadOnly();

    private System() { }

    /// <summary>
    /// Creates a new system.
    /// </summary>
    public static System Create(string name, string description = "", string? baseUrl = null, string? environment = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("System name is required");

        if (name.Length > 200)
            throw new DomainException("System name cannot exceed 200 characters");

        return new System
        {
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            BaseUrl = baseUrl?.Trim(),
            Environment = environment?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Updates system information.
    /// </summary>
    public void Update(string name, string description, string? baseUrl = null, string? environment = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("System name is required");

        if (name.Length > 200)
            throw new DomainException("System name cannot exceed 200 characters");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        BaseUrl = baseUrl?.Trim();
        Environment = environment?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates the system.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates the system.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
