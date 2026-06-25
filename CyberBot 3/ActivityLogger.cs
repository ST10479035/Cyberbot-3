using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberBot
{
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public required string ActionDescription { get; set; }
        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss}] {ActionDescription}";
        }
    }
    public class ActivityLogger
    {
        private static readonly Lazy<ActivityLogger> _instance =
            new Lazy<ActivityLogger>(() => new ActivityLogger());
        private readonly List<LogEntry> _allLogs = new List<LogEntry>();
        public static ActivityLogger Instance => _instance.Value;
        private ActivityLogger() { }
        public event Action? OnLogAdded;
        public void Log(string description)
        {
            _allLogs.Add(new LogEntry
            {
                Timestamp = DateTime.Now,
                ActionDescription = description
            });
            OnLogAdded?.Invoke();
        }
        public List<LogEntry> GetRecentLogs(int limit = 7)
        {
            return _allLogs.AsEnumerable().Reverse().Take(limit).ToList();
        }
        public List<LogEntry> GetAllLogs()
        {
            return _allLogs.AsEnumerable().Reverse().ToList();
        }
    }
}