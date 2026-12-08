using ABI.CCK.Components;
using ABI_RC.Core.Player;
using ABI_RC.Core.Util.AnimatorManager;
using ABI_RC.Systems.GameEventSystem;
using ABI_RC.Systems.Movement;
using UnityEngine;
using static ABI_RC.Core.Util.AnimatorManager.AvatarAnimatorManager;

namespace ml_amt
{
    [DisallowMultipleComponent]
    public class MotionTweaker : MonoBehaviour
    {
        static internal MotionTweaker Instance { get; private set; } = null;

        bool m_ready = false;

        AvatarAnimatorManager m_animatorManager = null;
        AvatarParam m_moveParam = null;
        AvatarParam m_speedParam = null;
        AvatarParam m_velocityParam = null;

        // Unity events
        void Awake()
        {
            if(Instance != null)
            {
                DestroyImmediate(this);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(this);
        }
        void Start()
        {
            OnCrouchLimitChange(Settings.CrouchLimit);
            OnProneLimitChange(Settings.ProneLimit);

            CVRGameEventSystem.Avatar.OnLocalAvatarLoad.AddListener(this.OnAvatarSetup);
            CVRGameEventSystem.Avatar.OnLocalAvatarClear.AddListener(this.OnAvatarClear);

            Settings.OnCrouchLimitChange.AddListener(this.OnCrouchLimitChange);
            Settings.OnProneLimitChange.AddListener(this.OnProneLimitChange);
        }

        void OnDestroy()
        {
            if(Instance == this)
                Instance = null;

            CVRGameEventSystem.Avatar.OnLocalAvatarLoad.RemoveListener(this.OnAvatarSetup);
            CVRGameEventSystem.Avatar.OnLocalAvatarClear.RemoveListener(this.OnAvatarClear);

            Settings.OnCrouchLimitChange.RemoveListener(this.OnCrouchLimitChange);
            Settings.OnProneLimitChange.RemoveListener(this.OnProneLimitChange);
        }

        void Update()
        {
            if(m_ready)
            {
                if(m_moveParam != null)
                    m_animatorManager.SetParameter(m_moveParam.name, BetterBetterCharacterController.Instance.IsMoving());

                if(m_speedParam != null)
                {
                    float l_speed = Mathf.Sqrt(m_animatorManager.MovementX * m_animatorManager.MovementX + m_animatorManager.MovementY * m_animatorManager.MovementY);
                    m_animatorManager.SetParameter(m_speedParam.name, l_speed);
                }

                if(m_velocityParam != null)
                    m_animatorManager.SetParameter(m_velocityParam.name, BetterBetterCharacterController.Instance.velocity.magnitude);
            }
        }

        // Game events
        void OnAvatarClear(CVRAvatar p_avatar)
        {
            try
            {
                m_ready = false;

                m_animatorManager = null;
                m_moveParam = null;
                m_speedParam = null;
                m_velocityParam = null;

                BetterBetterCharacterController.Instance.avatarCrouchLimit = Mathf.Clamp01(Settings.CrouchLimit);
                BetterBetterCharacterController.Instance.avatarProneLimit = Mathf.Clamp01(Settings.ProneLimit);
            }
            catch(System.Exception e)
            {
                MelonLoader.MelonLogger.Error(e);
            }
        }

        void OnAvatarSetup(CVRAvatar p_avatar)
        {
            try
            {
                // Parse animator parameters
                m_animatorManager = PlayerSetup.Instance.AnimatorManager;

                if(!m_animatorManager.Parameters.TryGetValue("Moving", out m_moveParam))
                    m_animatorManager.Parameters.TryGetValue("#Moving", out m_moveParam);

                if(!m_animatorManager.Parameters.TryGetValue("MovementSpeed", out m_speedParam))
                    m_animatorManager.Parameters.TryGetValue("#MovementSpeed", out m_speedParam);

                if(!m_animatorManager.Parameters.TryGetValue("Velocity", out m_velocityParam))
                    m_animatorManager.Parameters.TryGetValue("#Velocity", out m_velocityParam);

                m_ready = true;
            }
            catch(System.Exception e)
            {
                MelonLoader.MelonLogger.Error(e);
            }
        }

        // Settings
        void OnCrouchLimitChange(int p_value)
        {
            BetterBetterCharacterController.Instance.avatarCrouchLimit = Mathf.Clamp01(p_value * 0.01f);
        }
        void OnProneLimitChange(int p_value)
        {
            BetterBetterCharacterController.Instance.avatarProneLimit = Mathf.Clamp01(p_value * 0.01f);
        }
    }
}
