namespace Project;

public class MemberAlreadyRegisteredException : Exception {
    public MemberAlreadyRegisteredException(Member member)
        : base($"Member {member.Name} is already registered.") { }
}