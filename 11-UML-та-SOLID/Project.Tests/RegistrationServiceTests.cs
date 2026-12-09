using Moq;

namespace Project.Tests;

public class RegistrationServiceTests {
    [Fact]
    public void RegisterUser_succeeds_with_no_validators() {
        // Arrange
        var userRepositoryMock = new Mock<IUserRepository>();
        var notifierMock = new Mock<INotificationService>();
        var validators = Array.Empty<IValidator>();
        var registrationService = new RegistrationService(userRepositoryMock.Object, validators, notifierMock.Object);
        var user = new User(1, "user@gmail.com");

        // Act
        var result = registrationService.RegisterUser(user);

        // Assert
        Assert.True(result);
        userRepositoryMock.Verify(repo => repo.Add(user), Times.Once);
        notifierMock.Verify(notifier => notifier.Notify(user), Times.Once);
    }

    [Fact]
    public void RegisterUser_fails_with_a_false_validator() {
        var userRepositoryMock = new Mock<IUserRepository>();
        var notifierMock = new Mock<INotificationService>();
        var validatorMock = new Mock<IValidator>();
        validatorMock.Setup(v => v.Validate(It.IsAny<User>())).Returns(false);
        var validators = new IValidator[] { validatorMock.Object };
        var sut = new RegistrationService(userRepositoryMock.Object, validators, notifierMock.Object);
        var user = new User(1, "user@gmail.com");

        var result = sut.RegisterUser(user);

        Assert.False(result);
        notifierMock.Verify(notifier => notifier.Notify(It.IsAny<User>()), Times.Never);
        userRepositoryMock.Verify(repo => repo.Add(It.IsAny<User>()), Times.Never);
    }
}