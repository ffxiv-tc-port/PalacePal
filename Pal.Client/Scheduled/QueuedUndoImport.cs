using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Pal.Client.Configuration;
using Pal.Client.DependencyInjection;
using Pal.Client.Floors;
using Pal.Client.Windows;
using Pal.Common;

namespace Pal.Client.Scheduled
{
    internal sealed class QueuedUndoImport : IQueueOnFrameworkThread
    {
        public QueuedUndoImport(Guid exportId)
        {
            ExportId = exportId;
        }

        private Guid ExportId { get; }

        internal sealed class Handler : IQueueOnFrameworkThread.Handler<QueuedUndoImport>
        {
            private readonly ImportService _importService;
            private readonly ConfigWindow _configWindow;

            public Handler(ILogger<Handler> logger, ImportService importService, ConfigWindow configWindow)
                : base(logger)
            {
                _importService = importService;
                _configWindow = configWindow;
            }

            protected override void Run(QueuedUndoImport queued, ref bool recreateLayout)
            {
                recreateLayout = true;

                // 刪庫＋全庫清理比照匯入放到背景，不卡框架執行緒；結束時 ResetAll，本區由 FrameworkService 重新載入。
                Guid exportId = queued.ExportId;
                Task.Run(() =>
                {
                    try
                    {
                        _importService.RemoveById(exportId);
                        _configWindow.UpdateLastImport();
                        _logger.LogInformation("Undo import {ExportId} complete", exportId);
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(e, "Undo import {ExportId} failed", exportId);
                    }
                });
            }
        }
    }
}
