using System.Collections;
using UnityEngine;

namespace ml_lme
{

    public class LeapMotionExtension : MelonLoader.MelonMod
    {
        LeapManager m_leapManager = null;

        public override void OnInitializeMelon()
        {
            Settings.Init();
            ResourcesHandler.ExtractLibraries();
            GameEvents.Init(HarmonyInstance);
        }

        public override void OnLateInitializeMelon()
        {
            MenuUI.Init();
            MelonLoader.MelonCoroutines.Start(WaitForRootLogic());
        }

        IEnumerator WaitForRootLogic()
        {
            while(ABI_RC.Core.RootLogic.Instance == null)
                yield return null;

            ResourcesHandler.LoadAssets();
            m_leapManager = new GameObject("[LeapMotionExtension]").AddComponent<LeapManager>();
        }

        public override void OnDeinitializeMelon()
        {
            if(m_leapManager != null)
                Object.Destroy(m_leapManager);
            m_leapManager = null;
        }
    }
}
