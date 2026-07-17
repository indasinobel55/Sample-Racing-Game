using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Applies the correct URP pipeline asset for PC vs Android and tunes quality at runtime.
/// </summary>
public class PlatformGraphicsBootstrap : MonoBehaviour
{
    [SerializeField] private UniversalRenderPipelineAsset pcPipeline;
    [SerializeField] private UniversalRenderPipelineAsset mobilePipeline;
    [SerializeField] private VolumeProfile highQualityVolume;
    [SerializeField] private VolumeProfile mobileVolume;

    [Header("Android Tuning")]
    [SerializeField] private int androidTargetFrameRate = 60;
    [SerializeField] private bool enableAdaptivePerformance = true;

    private void Awake()
    {
        ApplyPlatformPipeline();
        ApplyVolumeProfile();
        ConfigureFrameRate();
    }

    private void ApplyPlatformPipeline()
    {
        bool isMobile = Application.isMobilePlatform;

#if UNITY_ANDROID || UNITY_IOS
        isMobile = true;
#endif

        UniversalRenderPipelineAsset target = isMobile ? mobilePipeline : pcPipeline;
        if (target == null) return;

        GraphicsSettings.defaultRenderPipeline = target;
        QualitySettings.renderPipeline = target;

        if (isMobile)
        {
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 2;
            Application.targetFrameRate = androidTargetFrameRate;
        }
        else
        {
            QualitySettings.vSyncCount = 1;
            QualitySettings.antiAliasing = 4;
        }

        if (enableAdaptivePerformance)
        {
            TryEnableAdaptivePerformance();
        }
    }

    private void ApplyVolumeProfile()
    {
        Volume globalVolume = FindFirstObjectByType<Volume>();
        if (globalVolume == null) return;

        bool isMobile = Application.isMobilePlatform;
#if UNITY_ANDROID || UNITY_IOS
        isMobile = true;
#endif

        VolumeProfile profile = isMobile ? mobileVolume : highQualityVolume;
        if (profile != null)
        {
            globalVolume.profile = profile;
        }
    }

    private static void ConfigureFrameRate()
    {
#if UNITY_ANDROID || UNITY_IOS
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
#endif
    }

    private static void TryEnableAdaptivePerformance()
    {
        var apType = System.Type.GetType("UnityEngine.AdaptivePerformance.AdaptivePerformanceInitializer, Unity.AdaptivePerformance");
        if (apType == null) return;

        var initMethod = apType.GetMethod("Initialize", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        initMethod?.Invoke(null, null);
    }
}
