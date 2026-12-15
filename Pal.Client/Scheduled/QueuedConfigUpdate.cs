using Microsoft.Extensions.Logging;
using Pal.Client.Configuration;
using Pal.Client.DependencyInjection;
using Pal.Client.Floors;
using Pal.Client.Rendering;

namespace Pal.Client.Scheduled
{
    internal sealed class QueuedConfigUpdate : IQueueOnFrameworkThread
    {
        internal sealed class Handler : IQueueOnFrameworkThread.Handler<QueuedConfigUpdate>
        {
            private readonly RenderAdapter _renderAdapter;
            private readonly FloorService _floorService;
            private readonly IPalacePalConfiguration _configuration;

            public Handler(
                ILogger<Handler> logger,
                RenderAdapter renderAdapter,
                FloorService floorService,
                IPalacePalConfiguration configuration)
                : base(logger)
            {
                _renderAdapter = renderAdapter;
                _floorService = floorService;
                _configuration = configuration;
            }

            protected override void Run(QueuedConfigUpdate queued, ref bool recreateLayout)
            {
                _renderAdapter.ConfigUpdated();

                // 切換模式要重跑載入時的清理（離線只留自己看過的點），不重載的話已載入區域要到重啟才生效。
                if (_floorService.ResetIfModeChanged())
                {
                    _logger.LogInformation("PalacePal:模式改為 {Mode}，重新載入記憶體裡的點位。",
                        _configuration.Mode);
                }
            }
        }
    }
}
