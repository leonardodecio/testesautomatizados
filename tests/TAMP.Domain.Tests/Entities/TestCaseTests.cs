using FluentAssertions;
using TAMP.Domain.Entities;
using TAMP.Domain.Exceptions;
using Xunit;

namespace TAMP.Domain.Tests.Entities;

/// <summary>
/// Unit tests for TestCase entity.
/// Demonstrates domain testing without any external dependencies or mocks!
/// </summary>
public class TestCaseTests
{
    // Helper method to set Id using reflection (for testing purposes)
    private static void SetId(Entity entity, int id)
    {
        var idProperty = typeof(Entity).GetProperty("Id");
        idProperty!.SetValue(entity, id);
    }

    [Fact]
    public void Create_WithValidData_ShouldCreateTestCase()
    {
        // Arrange
        var name = "Test Login Functionality";
        var description = "Validates user login with valid credentials";
        var systemId = 1;

        // Act
        var testCase = TestCase.Create(name, description, systemId);

        // Assert
        testCase.Should().NotBeNull();
        testCase.Name.Should().Be(name);
        testCase.Description.Should().Be(description);
        testCase.SystemId.Should().Be(systemId);
        testCase.IsActive.Should().BeTrue();
        testCase.Steps.Should().BeEmpty();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        // Arrange
        var emptyName = "";
        var description = "Description";
        var systemId = 1;

        // Act
        Action act = () => TestCase.Create(emptyName, description, systemId);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("Test case name is required");
    }

    [Fact]
    public void Create_WithNameTooLong_ShouldThrowDomainException()
    {
        // Arrange
        var longName = new string('A', 201);
        var description = "Description";
        var systemId = 1;

        // Act
        Action act = () => TestCase.Create(longName, description, systemId);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("Test case name cannot exceed 200 characters");
    }

    [Fact]
    public void Create_WithInvalidSystemId_ShouldThrowDomainException()
    {
        // Arrange
        var name = "Test";
        var description = "Description";
        var invalidSystemId = 0;

        // Act
        Action act = () => TestCase.Create(name, description, invalidSystemId);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("Invalid SystemId");
    }

    [Fact]
    public void AddStep_ShouldSetCorrectSequenceOrder()
    {
        // Arrange
        var testCase = TestCase.Create("Test", "Description", 1);
        var step1 = TestStep.Create(testCaseId: 1, elementId: 1, actionTypeId: 1);
        var step2 = TestStep.Create(testCaseId: 1, elementId: 2, actionTypeId: 2);
        var step3 = TestStep.Create(testCaseId: 1, elementId: 3, actionTypeId: 3);

        // Act
        testCase.AddStep(step1);
        testCase.AddStep(step2);
        testCase.AddStep(step3);

        // Assert
        testCase.Steps.Should().HaveCount(3);
        testCase.Steps[0].SequenceOrder.Should().Be(1);
        testCase.Steps[1].SequenceOrder.Should().Be(2);
        testCase.Steps[2].SequenceOrder.Should().Be(3);
    }

    [Fact]
    public void RemoveStep_ShouldReorderRemainingSteps()
    {
        // Arrange
        var testCase = TestCase.Create("Test", "Description", 1);
        var step1 = TestStep.Create(testCaseId: 1, elementId: 1, actionTypeId: 1);
        var step2 = TestStep.Create(testCaseId: 1, elementId: 2, actionTypeId: 2);
        var step3 = TestStep.Create(testCaseId: 1, elementId: 3, actionTypeId: 3);
        
        testCase.AddStep(step1);
        testCase.AddStep(step2);
        testCase.AddStep(step3);

        // Act
        testCase.RemoveStep(step2.Id);

        // Assert
        testCase.Steps.Should().HaveCount(2);
        testCase.Steps[0].SequenceOrder.Should().Be(1);
        testCase.Steps[1].SequenceOrder.Should().Be(2);
        testCase.Steps[1].ElementId.Should().Be(3); // step3 moved to position 2
    }

    [Fact]
    public void StartExecution_WithValidTestCase_ShouldCreateExecution()
    {
        // Arrange
        var testCase = TestCase.Create("Test", "Description", 1);
        SetId(testCase, 1); // Set Id for execution validation
        var step = TestStep.Create(testCaseId: 1, elementId: 1, actionTypeId: 1);
        testCase.AddStep(step);

        // Act
        var execution = testCase.StartExecution(
            ValueObjects.ExecutionMode.Headed, 
            "chromium");

        // Assert
        execution.Should().NotBeNull();
        execution.TestCaseId.Should().Be(1);
        execution.ExecutionMode.Should().Be(ValueObjects.ExecutionMode.Headed);
        execution.BrowserType.Should().Be("chromium");
        execution.Status.Should().Be(ValueObjects.TestStatus.Pending);
        testCase.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void StartExecution_WithInactiveTestCase_ShouldThrowException()
    {
        // Arrange
        var testCase = TestCase.Create("Test", "Description", 1);
        SetId(testCase, 1); // Set Id for execution validation
        var step = TestStep.Create(testCaseId: 1, elementId: 1, actionTypeId: 1);
        testCase.AddStep(step);
        testCase.Deactivate();

        // Act
        Action act = () => testCase.StartExecution(
            ValueObjects.ExecutionMode.Headed, 
            "chromium");

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("Cannot execute inactive test case");
    }

    [Fact]
    public void StartExecution_WithNoSteps_ShouldThrowException()
    {
        // Arrange
        var testCase = TestCase.Create("Test", "Description", 1);

        // Act
        Action act = () => testCase.StartExecution(
            ValueObjects.ExecutionMode.Headed, 
            "chromium");

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("Cannot execute test case with no steps");
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var testCase = TestCase.Create("Test", "Description", 1);

        // Act
        testCase.Deactivate();

        // Assert
        testCase.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        // Arrange
        var testCase = TestCase.Create("Test", "Description", 1);
        testCase.Deactivate();

        // Act
        testCase.Activate();

        // Assert
        testCase.IsActive.Should().BeTrue();
    }
}
