using ECommons;
using ECommons.DalamudServices;
using ECommons.SplatoonAPI;
using Pal.Client.Rendering;
using Pal.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pal.Client
{
    internal static unsafe class ExternalUtils
    {
        static readonly uint[] BronzeCofferDataID = new uint[] { 782, 783, 784, 785, 786, 787, 788, 789, 790, 802, 803, 804, 805, 1036, 1037, 1038, 1039, 1040, 1041, 1042, 1043, 1044, 1045, 1046, 1047, 1048, 1049, 1541, 1542, 1543, 1544, 1545, 1546, 1547, 1548, 1549, 1550, 1551, 1552, 1553, 1554 };
        const string BronzeTreasureNamespace = "PalacePal.BronzeTreasure";


        /// <summary>只在框架執行緒呼叫。Splatoon 不在線時直接返回，重連後由 FrameworkService 的換代路徑補送。</summary>
        internal static void UpdateBronzeTreasureCoffers(uint terr)
        {
            // 不在線時 Splatoon.DecodeElement 會擲 NRE（Splatoon.Instance 為 null）。
            if (!Splatoon.IsConnected())
                return;

            Splatoon.RemoveDynamicElements(BronzeTreasureNamespace);
            if (Enum.GetValues<ETerritoryType>().Contains((ETerritoryType)terr) && P.Config.BronzeShow)
            {
                foreach(var x in BronzeCofferDataID)
                {
                    var element = Splatoon.DecodeElement("{\"Name\":\"Bronze Treasure Coffer\",\"type\":1,\"color\":4279786209,\"overlayBGColor\":0,\"overlayTextColor\":4279786209,\"overlayVOffset\":0.6,\"overlayFScale\":1.3,\"overlayText\":\" Bronze Treasure Coffer\",\"refActorComparisonType\":3,\"includeOwnHitbox\":true}");
                    element.overlayText = P.Config.BronzeText ? OverlayStyle.BronzeCoffer : "";
                    element.overlayBGColor = OverlayStyle.LabelBackground;
                    element.overlayFScale = OverlayStyle.FontScale;
                    element.refActorDataID = x;
                    var elementFill = Splatoon.DecodeElement("{\"Name\":\"Bronze Treasure Coffer Fill\",\"type\":1,\"color\":840456929,\"overlayVOffset\":0.68,\"overlayFScale\":1.24,\"FillStep\":0.429,\"refActorComparisonType\":3,\"includeOwnHitbox\":true,\"Filled\":true}");
                    elementFill.refActorDataID = x;
                    element.color = P.Config.BronzeColor.ToUint();
                    element.overlayTextColor = P.Config.BronzeColor.ToUint();
                    elementFill.color = (P.Config.BronzeColor with { W = P.Config.BronzeColor.W / 2f }).ToUint();
                    Splatoon.AddDynamicElement(BronzeTreasureNamespace, element, 0);
                    if (P.Config.BronzeFill)
                    {
                        Splatoon.AddDynamicElement(BronzeTreasureNamespace, elementFill, 0);
                    }
                }

                {
                    var element = Splatoon.DecodeElement("{\"Name\":\"Mimic Trap Coffer\",\"type\":1,\"color\":4278190335,\"overlayBGColor\":0,\"overlayTextColor\":4278190335,\"overlayVOffset\":0.6,\"overlayFScale\":1.3,\"overlayText\":\" Mimic Trap Coffer\",\"refActorDataID\":2006020,\"FillStep\":0.029,\"refActorComparisonType\":3,\"includeOwnHitbox\":true,\"AdditionalRotation\":0.43633232}");
                    element.overlayText = P.Config.BronzeText ? OverlayStyle.MimicCoffer : "";
                    element.overlayBGColor = OverlayStyle.LabelBackground;
                    element.color = P.Config.MimicColor.ToUint();
                    element.overlayTextColor = P.Config.MimicColor.ToUint();
                    element.overlayFScale = OverlayStyle.FontScale;
                    Splatoon.AddDynamicElement(BronzeTreasureNamespace, element, 0);
                    if (P.Config.BronzeFill)
                    {
                        var elementFill = Splatoon.DecodeElement("{\"Name\":\"Mimic Trap Coffer Fill\",\"type\":1,\"color\":838861055,\"overlayBGColor\":0,\"overlayTextColor\":4278190335,\"overlayVOffset\":0.6,\"overlayFScale\":1.3,\"refActorDataID\":2006020,\"FillStep\":0.029,\"refActorComparisonType\":3,\"includeOwnHitbox\":true,\"AdditionalRotation\":0.43633232,\"Filled\":true}");
                        elementFill.color = (P.Config.MimicColor with { W = P.Config.MimicColor.W / 2f }).ToUint();
                        elementFill.overlayFScale = P.Config.OverlayFScale;
                        Splatoon.AddDynamicElement(BronzeTreasureNamespace, elementFill, 0);
                    }
                }
            }
        }
    }
}
