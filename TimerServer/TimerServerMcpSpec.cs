using System;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace TimerServer {
    [McpServerToolType]
    public class StopwatchTools(StopwatchService sw)
    {
        [McpServerTool, Description("Start the stopwatch. Returns an error message if it is already running.")]
        public string Start() => sw.Start();

        [McpServerTool, Description("Stop (pause) the stopwatch and return the total elapsed time.")]
        public string Stop() => sw.Stop();

        [McpServerTool, Description("Record a lap and return the elapsed time at that lap.")]
        public string Lap() => sw.Lap();

        [McpServerTool, Description("Reset the stopwatch to zero and clear all recorded laps.")]
        public string Reset() => sw.Reset();

        [McpServerTool, Description("Get the current elapsed time, running status, and all recorded laps.")]
        public string GetStatus() => sw.GetStatus();
    }
}
