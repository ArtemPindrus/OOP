namespace Project.Tests;

public static class TestingUtils {
    extension(Assert) {
        public static void ThrowsArgumentException<T>(Action a, string argumentName) where T : ArgumentException {
            T e = Assert.Throws<T>(a);
            Assert.Equal(argumentName, e.ParamName);
        }
    }
}