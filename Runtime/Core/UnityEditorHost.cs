#if UNITY_EDITOR
// Spindle's engine supplies UnityEngine.IFilledWhenUsed and UnityEngine.UnityHost (SVGAsset's fields are read when an
// icon is first used, sc-360499). Unity has neither, so the Unity Editor (which still opens the client project and
// builds the asset bundles) failed to compile this package: CS0246 on IFilledWhenUsed (sc-367722). These stand-ins
// exist only in the Unity Editor: Unity fills an asset's fields when it loads, so there is nothing to wait for.
// Spindle never defines UNITY_EDITOR for the game's assemblies (client/Apps/Hideaway/assemblies/UnityDefines.props),
// so its own types are the ones it compiles against.
namespace UnityEngine
{
    internal interface IFilledWhenUsed
    {
        void AfterFill();
    }

    internal static class UnityHost
    {
        public static void FillIfWaiting(ScriptableObject asset)
        {
        }
    }
}
#endif
