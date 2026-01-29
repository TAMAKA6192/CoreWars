using System.Globalization;
using System.Resources;

namespace CoreWars.Resources;

/// <summary>
/// Helper class to access localized strings
/// </summary>
public static class LocalizedStrings
{
    private static readonly ResourceManager ResourceManager = 
        new ResourceManager("CoreWars.Resources.Strings", typeof(LocalizedStrings).Assembly);

    public static string WindowTitle => GetString("WindowTitle");
    public static string StartBattle => GetString("StartBattle");
    public static string Stop => GetString("Stop");
    public static string Reset => GetString("Reset");
    public static string Speed => GetString("Speed");
    public static string BattleStatus => GetString("BattleStatus");
    public static string Cycle => GetString("Cycle");
    public static string WarriorsAlive => GetString("WarriorsAlive");
    public static string Warriors => GetString("Warriors");
    public static string Warrior1 => GetString("Warrior1");
    public static string Warrior2 => GetString("Warrior2");
    public static string StatusReady => GetString("StatusReady");
    public static string StatusFighting => GetString("StatusFighting");
    public static string StatusDefeated => GetString("StatusDefeated");
    public static string StatusWinner => GetString("StatusWinner");
    public static string DwarfBomber => GetString("DwarfBomber");
    public static string ImpRunner => GetString("ImpRunner");
    public static string MouseScanner => GetString("MouseScanner");
    public static string GeminiReplicator => GetString("GeminiReplicator");
    public static string MemoryColorLegend => GetString("MemoryColorLegend");
    public static string Empty => GetString("Empty");
    public static string ReadyMessage => GetString("ReadyMessage");
    public static string BattleInProgress => GetString("BattleInProgress");
    public static string BattleStopped => GetString("BattleStopped");

    public static string CyclesPerSec(int cycles) => 
        string.Format(GetString("CyclesPerSec"), cycles);

    public static string BattleEndedWinner(int warrior, int cycles) => 
        string.Format(GetString("BattleEndedWinner"), warrior, cycles);

    public static string BattleEndedDraw(int cycles) => 
        string.Format(GetString("BattleEndedDraw"), cycles);

    private static string GetString(string name)
    {
        return ResourceManager.GetString(name, CultureInfo.CurrentUICulture) ?? name;
    }
}
