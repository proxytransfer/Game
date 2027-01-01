#if UNITY_EDITOR
namespace ARCombat.Editor
{
    /// <summary>Unity Build Automation pre-export hook. Configure this exact method in the UBA dashboard.</summary>
    public static class ARCombatUBAHooks
    {
        public static void PreExport()
        {
            ARCombatCIBuilder.PrepareForUnityBuildAutomation();
        }
    }
}
#endif
