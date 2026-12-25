namespace SpacecraftMaintenanceStation.API.Loggers
{
    public sealed class FileLogger : ILogger
    {
        private readonly string _filePath;
        private readonly string _category;

        private static readonly object _sync = new();

        public FileLogger(string filePath, string category)
        {
            _filePath = filePath;
            _category = category;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            //formatter преобразует состояние события в текстовое сообщение.
            string message = formatter(state, exception);

            //_category содержит имя категории логирования.
            string line = $"{DateTimeOffset.UtcNow:O} [{logLevel}] {_category}: {message}";

            lock (_sync) { //lock предотвращает одновременную запись несколькими экземплярами нашего логгера внутри процесса.
                File.AppendAllText(_filePath, line + Environment.NewLine);
            }
        }
    }
}
