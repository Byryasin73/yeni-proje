using System.Linq;
using DoFAdminTools.Helpers;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

/// <summary>
/// BFL specific behaviour replacing the default colors for sturgia, battania, empire and vlandia.
/// Thanks to Gotha for providing the code used as a base for this!
/// </summary>
public class FactionColorUpdater : MissionBehavior
{
    public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;
    
    /// <summary>
    /// See <see href="https://bannerlord.party/banner-colors/">here</see> for color codes.
    /// </summary>
    private FactionColor[] _factionColors = new[]
    {
        new FactionColor("empire",   8,  15, 82, 19),
        new FactionColor("sturgia",  115, 40,  126, 122),
        new FactionColor("vlandia",  unchecked((int)0xFF000000), unchecked((int)0xFF0033CC), unchecked((int)0xFF000000), unchecked((int)0xFF0033CC)),
        new FactionColor("battania", 2,  143, 133, 122),
    };
    
    public override void AfterStart()
    {
        Helper.Print("[ColorReplacer] Activating. ");
        
        var mission = Mission.Current;
        
        // Renk kodları: Kırmızı=0, Sarı=1, Mavi=2, Siyah=3
        // Bir taraf (Attackers): Kırmızı-Sarı
        int attackerPrimary = 0;    // Kırmızı
        int attackerSecondary = 1;  // Sarı
        
        // Diğer taraf (Defenders): Mavi-Siyah
        int defenderPrimary = 2;    // Mavi
        int defenderSecondary = 3;  // Siyah

        // Attackers - Kırmızı-Sarı
        if (mission.AttackerTeam.Banner.BannerDataList.Count > 0)
        {
            mission.AttackerTeam.Banner.BannerDataList[0].ColorId = attackerPrimary;
            mission.AttackerTeam.Banner.BannerDataList[0].ColorId2 = attackerPrimary;

            for (int i = 1; i < mission.AttackerTeam.Banner.BannerDataList.Count; i++)
            {
                mission.AttackerTeam.Banner.BannerDataList[i].ColorId = attackerSecondary;
                mission.AttackerTeam.Banner.BannerDataList[i].ColorId2 = attackerSecondary;
            }
        }
        
        // Defenders - Mavi-Siyah
        if (mission.DefenderTeam.Banner.BannerDataList.Count > 0)
        {
            mission.DefenderTeam.Banner.BannerDataList[0].ColorId = defenderPrimary;
            mission.DefenderTeam.Banner.BannerDataList[0].ColorId2 = defenderPrimary;

            for (int i = 1; i < mission.DefenderTeam.Banner.BannerDataList.Count; i++)
            {
                mission.DefenderTeam.Banner.BannerDataList[i].ColorId = defenderSecondary;
                mission.DefenderTeam.Banner.BannerDataList[i].ColorId2 = defenderSecondary;
            }
        }
        
        // Zırh renklerini hex kodlarıyla doğrudan ayarla
        // Kırmızı: #FF0000, Sarı: #FFFF00, Mavi: #0000FF, Siyah: #000000
        uint atkCol1 = HexToUint("#FF0000");  // Kırmızı
        uint atkCol2 = HexToUint("#FFFF00");  // Sarı
        uint defCol1 = HexToUint("#0000FF");  // Mavi
        uint defCol2 = HexToUint("#000000");  // Siyah

        mission.AttackerTeam.SetPropertyValue("Color", atkCol1);
        mission.AttackerTeam.SetPropertyValue("Color2", atkCol2);
        mission.DefenderTeam.SetPropertyValue("Color", defCol1);
        mission.DefenderTeam.SetPropertyValue("Color2", defCol2);
        
        // Tüm faction'lar için renkleri ayarla
        var culture1 = MultiplayerOptions.OptionType.CultureTeam1.GetStrValue();
        var culture2 = MultiplayerOptions.OptionType.CultureTeam2.GetStrValue();
        
        var faction1 = MBObjectManager.Instance.GetObject<BasicCultureObject>(culture1);
        if (faction1 != null)
        {
            faction1.SetPropertyValue("Color", atkCol1);
            faction1.SetPropertyValue("Color2", atkCol2);
            faction1.SetPropertyValue("ClothAlternativeColor", defCol1);
            faction1.SetPropertyValue("ClothAlternativeColor2", defCol2);
            faction1.SetPropertyValue("ForegroundColor1", atkCol2);
            faction1.SetPropertyValue("ForegroundColor2", defCol2);
            faction1.SetPropertyValue("BackgroundColor1", atkCol1);
            faction1.SetPropertyValue("BackgroundColor2", defCol1);
        }
        
        if (culture1 != culture2)
        {
            var faction2 = MBObjectManager.Instance.GetObject<BasicCultureObject>(culture2);
            if (faction2 != null)
            {
                faction2.SetPropertyValue("Color", defCol1);
                faction2.SetPropertyValue("Color2", defCol2);
                faction2.SetPropertyValue("ClothAlternativeColor", atkCol1);
                faction2.SetPropertyValue("ClothAlternativeColor2", atkCol2);
                faction2.SetPropertyValue("ForegroundColor1", defCol2);
                faction2.SetPropertyValue("ForegroundColor2", atkCol2);
                faction2.SetPropertyValue("BackgroundColor1", defCol1);
                faction2.SetPropertyValue("BackgroundColor2", atkCol1);
            }
        }
        
        Helper.Print("[ColorReplacer] Done setting team colors: Attackers=Red-Yellow, Defenders=Blue-Black");
    }

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);
        Mission.Current.RemoveMissionBehavior(this);
    }

    private record FactionColor(string FactionName, int PrimaryColorId, int SecondaryColorId, int AltPrimary, int AltSecondary);

    private static uint HexToUint(string hex) => Color.ConvertStringToColor(hex).ToUnsignedInteger();
}