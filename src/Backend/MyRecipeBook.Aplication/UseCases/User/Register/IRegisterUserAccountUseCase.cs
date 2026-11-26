using MyRecipeBook.Communication.Requests;

namespace MyRecipeBook.Aplication.UseCases.User.Register;

public interface IRegisterUserAccountUseCase
{
    void Execute(RequestRegisterUserAccountJson request);
}
