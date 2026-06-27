using System.Timers;

namespace CocoStrap.Core
{
    public class PerformanceMonitor
    {
        private Timer timer;
        public float CurrentFPS { get; private set; }
        public float FrameTime { get; private set; }
        public float CpuUsage { get; private set; }
        public float GpuUsage { get; private set; }
        public float RamUsage { get; private set; }
        public float Temperature { get; private set; }
        public float Ping { get; private set; }

        public event Action<PerformanceData> OnUpdate;

        public PerformanceMonitor()
        {
            timer = new Timer(1000);
            timer.Elapsed += (s, e) => Update();
        }

        public void Start() => timer.Start();
        public void Stop() => timer.Stop();

        private void Update()
        {
            // Placeholder data — replace with actual WMI/PerformanceCounter calls
            var data = new PerformanceData
            {
                FPS = 120,
                FrameTime = 8.3f,
                CPU = 45,
                GPU = 60,
                RAM = 40,
                Temp = 65,
                Ping = 20
            };
            OnUpdate?.Invoke(data);
        }
    }

    public class PerformanceData
    {
        public float FPS { get; set; }
        public float FrameTime { get; set; }
        public float CPU { get; set; }
        public float GPU { get; set; }
        public float RAM { get; set; }
        public float Temp { get; set; }
        public float Ping { get; set; }
    }
}