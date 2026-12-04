namespace Project;

public static class Resources {
    public static IDisposable Opened(string name, List<string> log) {
        log.Add($"open {name}");
        return new Closer(() => log.Add($"close {name}"));
    }

    private sealed class Closer : IDisposable {
        private Action? _onClose;
        public Closer(Action onClose) => _onClose = onClose;

        public void Dispose() {
            _onClose?.Invoke();
            _onClose = null;
        }
    }
}