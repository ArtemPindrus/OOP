namespace Project;

public class MemberNotRegisteredException : Exception {
    public MemberNotRegisteredException(Member member) : base($"The member '{member.Name}' is not registered in the library.") {
    }
}

