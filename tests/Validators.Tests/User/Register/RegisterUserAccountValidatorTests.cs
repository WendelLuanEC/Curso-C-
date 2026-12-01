using CommonTestsUtilities.Requests;
using MyRecipeBook.Aplication.UseCases.User.Register;
using MyRecipeBook.Exception;
using Shouldly;
namespace Validators.Tests.User.Register;

public class RegisterUserAccountValidatorTests
{
    [Fact]
    public void Success()
    {
        //AAA

        //Arrange
        var request = RequestRegisterUserAccountJsonBuilder.Build();

        var validator = new RegisterUserAccountValidator();

        //Act
        var result = validator.Validate(request);

        //Assert
        result.IsValid.ShouldBeTrue();
       
    }

    [Fact]
    public void Validate_ShouldHaveErrorWhenNameIsEmpty()
    {

        var request = RequestRegisterUserAccountJsonBuilder.Build();
        request.Name = string.Empty;
        var validator = new RegisterUserAccountValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_NAME_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldHaveErrorWhenEmailIsEmpty()
    {

        var request = RequestRegisterUserAccountJsonBuilder.Build();
        request.Email = string.Empty;
        var validator = new RegisterUserAccountValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_EMAIL_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldHaveErrorWhenPasswordIsEmpty()
    {

        var request = RequestRegisterUserAccountJsonBuilder.Build();
        request.Password = string.Empty;
        var validator = new RegisterUserAccountValidator();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_PASSWORD_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldHaveErrorWhenEmailIsInvalidIsEmpty()
    {

        var request = RequestRegisterUserAccountJsonBuilder.Build();
        request.Email = "invalid-email";
        var validator = new RegisterUserAccountValidator();
        
        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(error => error.ErrorMessage.Equals(ResourceMessagesException.VALIDATION_EMAIL_INVALID));
        });
    }
}
