using Microsoft.Extensions.DependencyInjection;
using MyRecipeBook.Aplication.UseCases.User.Register;

namespace MyRecipeBook.Aplication;

public class DependencyInjectionExtension
{
    public static void AddApplication(IServiceCollection services)
    {
        services.AddScoped<IRegisterUserAccountUseCase, RegisterUserAccountUseCase>();
    }
}
