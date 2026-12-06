using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pal.Client.Database;

namespace Pal.Client.Floors.Tasks
{
    /// <summary>
    /// 把下載合併時變動的回報次數寫回資料庫。值在框架執行緒建立時抄下，背景只寫這份抄本。
    /// 還沒有 LocalId 的點（新增、存檔中）不在這裡：<see cref="SaveNewLocations"/> 存檔時一起寫。
    /// </summary>
    internal sealed class SaveCommunityConfirmations : DbTask<SaveCommunityConfirmations>
    {
        private readonly MemoryTerritory _territory;
        private readonly IReadOnlyList<(int LocalId, int Confirmations)> _changes;

        public SaveCommunityConfirmations(IServiceScopeFactory serviceScopeFactory, MemoryTerritory territory,
            IReadOnlyList<(int LocalId, int Confirmations)> changes)
            : base(serviceScopeFactory)
        {
            _territory = territory;
            _changes = changes;
        }

        protected override void Run(PalClientContext dbContext, ILogger<SaveCommunityConfirmations> logger)
        {
            // 鎖內不寫 log（ILogger 走 Serilog sink：自己有鎖、還會做檔案 I/O）。
            int? pendingCount = null;

            try
            {
                lock (_territory.LockObj)
                {
                    foreach (var group in _changes.GroupBy(x => x.Confirmations))
                    {
                        int confirmations = group.Key;
                        List<int> localIds = group.Select(x => x.LocalId).ToList();
                        dbContext.Locations
                            .Where(loc => localIds.Contains(loc.LocalId))
                            .ExecuteUpdate(loc => loc.SetProperty(l => l.CommunityConfirmations, confirmations));
                    }

                    pendingCount = _changes.Count;
                }
            }
            finally
            {
                if (pendingCount is { } count)
                    logger.LogDebug("Saving community confirmations of {Count} locations in territory {Territory}", count,
                        _territory.TerritoryType);
            }
        }
    }
}
