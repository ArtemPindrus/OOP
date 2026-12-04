namespace Project;

public class UserService {
    private readonly Repository<MyUser> _repo;
    public UserService(Repository<MyUser> repo) => _repo = repo;

    public MyUser GetUser(int userId) {
        try {
            return _repo.Get(userId);
        } catch (NotFoundException e) {
            throw new UserNotFoundException(userId, e);
        }
    }
}
