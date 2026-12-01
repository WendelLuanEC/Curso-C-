using Moq;
using MyRecipeBook.Domain.Repositories.User;
using MyRecipeBook.Domain.Security.PasswordHashing;

namespace CommonTestsUtilities.Security;

public class IPasswordHasherBuild
{
    private readonly Mock<IPasswordHasher> _mock;

    public IPasswordHasherBuild()
    {
        _mock = new Mock<IPasswordHasher>();
        _mock.Setup(passwordHasher => passwordHasher.HashPassword(It.IsAny<string>())).Returns("hashedPassword");
    }


    public void HashPassword(string password)
    {
        _mock.Setup(repository => repository.VerifyPassword(password, It.IsAny<string>())).Returns(true);
    }

    public IPasswordHasher Build() => _mock.Object;
}   
