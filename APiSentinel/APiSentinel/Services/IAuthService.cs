
using APiSentinel.ViewModels;

namespace APiSentinel.Services;

public interface IAuthService
{
    Task<bool> RegisterAsync(RegisterViewModel model);

    Task<string?> LoginAsync(LoginViewModel model);
}
