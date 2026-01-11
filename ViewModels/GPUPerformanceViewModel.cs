using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Dispatching;
using PowerTaskMan.Common;
using PowerTaskMan.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PowerTaskMan.ViewModels
{
    public partial class GPUPerformanceViewModel : ObservableObject
    {
        private readonly GPUPerfService _gpuService;
        private Task _gpuStatsUpdateTask;


        [ObservableProperty]
        private string gPUName;

        [ObservableProperty]
        private string gPUVendor;

        [ObservableProperty]
        private string gPUDeviceId;

        [ObservableProperty]
        List<ICoordinatePair> stats = new(Enumerable.Range(0, 60).Select(_ => new CoordinatePair { X = 0, Y = 0 }));

        public GPUPerformanceViewModel()
        {
            _gpuService = (GPUPerfService)App.ServiceProvider.GetService(typeof(GPUPerfService) ?? throw new System.Exception("GPUPerfService not registered in DI container."));
            UpdateGPUInfo();
            StartGPUStatsUpdate();
        }
        private void UpdateGPUInfo()
        {
            GPUName = _gpuService.Name;
            GPUVendor = _gpuService.Vendor;
            GPUDeviceId = _gpuService.DeviceId;
        }

        public void StartGPUStatsUpdate()
        {
            DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread() ?? throw new System.Exception("DispatcherQueue is null. Ensure this is called on the UI thread.");
            if (_gpuStatsUpdateTask == null || _gpuStatsUpdateTask.IsCompleted)
            {
                _gpuStatsUpdateTask = Task.Run(async () =>
                {
                    while (true)
                    {
                        dispatcherQueue.TryEnqueue(() =>
                        {
                            UpdateMetrics();
                        });
                        await Task.Delay(1000); // Update every second
                    }
                });
            }
        }


        public void UpdateMetrics()
        {
            var old = stats.Skip(1).ToList();
            var newStats = _gpuService.ManualUpdate().FirstOrDefault();
            if (newStats == null) return;
            old.Add(new CoordinatePair { X = 0, Y = newStats.Utilization });
            Stats = old.ToList(); // Keep only the last 60 entries
        }
    }
}
