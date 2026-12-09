
namespace Project; 

public class RegistrationService {
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notifier;
    private readonly IValidator[] _validators;

    public RegistrationService(IUserRepository userRepository,
        IValidator[] validators,
        INotificationService notifier) {
        _userRepository = userRepository;
        _validators = validators;
        _notifier = notifier;
    }

    public bool RegisterUser(User user) {
        foreach (var validator in _validators) {
            if (!validator.Validate(user)) return false;
        }

        _userRepository.Add(user);
        _notifier.Notify(user);

        return true;
    }
}