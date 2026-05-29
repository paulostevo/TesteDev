using API.Business.Validation;

namespace API.Tests.Validation;

public class NameValidatorTests
{
    [Fact]
    public void Validate_ShouldReturnError_WhenNameIsNull()
    {
        var errors = NameValidator.Validate(null);

        Assert.True(errors.ContainsKey("Nome"));
        Assert.Single(errors["Nome"]);
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenNameIsTooShort()
    {
        var errors = NameValidator.Validate("Test");

        Assert.True(errors.ContainsKey("Nome"));
        Assert.Contains("no mínimo 5 caracteres", errors["Nome"][0]);
    }

    [Fact]
    public void Validate_ShouldReturnEmpty_WhenNameIsValid()
    {
        var errors = NameValidator.Validate("Valid Name");

        Assert.Empty(errors);
    }
}
