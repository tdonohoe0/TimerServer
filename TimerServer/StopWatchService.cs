
namespace TimerServer
{
    public class StopwatchService
    {
        private DateTime? _startTime;
        private TimeSpan _accumulated = TimeSpan.Zero;
        private bool _isRunning;
        private readonly List<TimeSpan> _laps = [];

        public TimeSpan Elapsed =>
            _isRunning && _startTime.HasValue
                ? _accumulated + (DateTime.UtcNow - _startTime.Value)
                : _accumulated;

        
        public string Start()
        {
            if (_isRunning) return "Stopwatch is already running.";
            _startTime = DateTime.UtcNow;
            _isRunning = true;
            return "Stopwatch started.";
        }

        public string Stop()
        {
            if (!_isRunning) return "Stopwatch is not running.";
            _accumulated += DateTime.UtcNow - _startTime!.Value;
            _isRunning = false;
            return $"Stopwatch stopped. Elapsed: {Format(Elapsed)}";
        }

        public string Lap()
        {
            if (!_isRunning) return "Stopwatch is not running.";
            _laps.Add(Elapsed);
            return $"Lap {_laps.Count}: {Format(_laps[^1])}";
        }

        public string Reset()
        {
            _isRunning = false;
            _startTime = null;
            _accumulated = TimeSpan.Zero;
            _laps.Clear();
            return "Stopwatch reset.";
        }

        public string GetStatus()
        {
            var elapsed = Elapsed;
            var status = _isRunning ? "Running" : "Stopped";
            var lapsSection = _laps.Count > 0
                ? "\nLaps:\n" + string.Join("\n", _laps.Select((l, i) => $"  Lap {i + 1}: {Format(l)}"))
                : string.Empty;
            return $"Status: {status}\nElapsed: {Format(elapsed)}{lapsSection}";
        }

        private static string Format(TimeSpan t) =>
            $"{(int)t.TotalHours:D2}:{t.Minutes:D2}:{t.Seconds:D2}.{t.Milliseconds:D3}";
    }
}