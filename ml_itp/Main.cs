using ABI.CCK.Components;
using ABI_RC.Core.Player;
using ABI_RC.Core.Util.AnimatorManager;
using ABI_RC.Systems.GameEventSystem;
using System;
using System.Collections;
using Valve.VR;
using VRBinding;
using static ABI_RC.Core.Util.AnimatorManager.AvatarAnimatorManager;

namespace ml_itp
{
    public class IndexTrackpadParams : MelonLoader.MelonMod
    {
        AvatarAnimatorManager m_animatorManager = null;

        AvatarParam m_leftTouchParameter = null;
        AvatarParam m_leftForceParameter = null;
        AvatarParam m_leftAxisParameterX = null;
        AvatarParam m_leftAxisParameterY = null;

        AvatarParam m_rightTouchParameter = null;
        AvatarParam m_rightForceParameter = null;
        AvatarParam m_rightAxisParameterX = null;
        AvatarParam m_rightAxisParameterY = null;

        public override void OnInitializeMelon()
        {
            VRBindingMod.RegisterBinding("IndexLeftTrackpadTouch", "Linked with boolean avatar parameter", VRBindingMod.Requirement.optional, OnLeftTouchUpdate);
            VRBindingMod.RegisterBinding("IndexLeftTrackpadForce", "Linked with float avatar parameter", VRBindingMod.Requirement.optional, OnLeftForceUpdate);
            VRBindingMod.RegisterBinding("IndexLeftTrackpadAxis", "Linked with vector2 avatar parameter", VRBindingMod.Requirement.optional, OnLeftAxisUpdate);

            VRBindingMod.RegisterBinding("IndexRightTrackpadTouch", "Linked with boolean avatar parameter", VRBindingMod.Requirement.optional, OnRightTouchUpdate);
            VRBindingMod.RegisterBinding("IndexRightTrackpadForce", "Linked with float avatar parameter", VRBindingMod.Requirement.optional, OnRightForceUpdate);
            VRBindingMod.RegisterBinding("IndexRightTrackpadAxis", "Linked with vector2 avatar parameter", VRBindingMod.Requirement.optional, OnRightAxisUpdate);

            MelonLoader.MelonCoroutines.Start(WaitForInstance());
        }

        IEnumerator WaitForInstance()
        {
            while(PlayerSetup.Instance == null)
                yield return null;

            CVRGameEventSystem.Avatar.OnLocalAvatarLoad.AddListener(OnAvatarSetup);
            CVRGameEventSystem.Avatar.OnLocalAvatarClear.AddListener(OnAvatarClear);
        }

        void OnLeftTouchUpdate(SteamVR_Action_Boolean p_state)
        {
            if(m_leftTouchParameter != null)
                m_animatorManager.SetParameter(m_leftTouchParameter.name, p_state.GetState(SteamVR_Input_Sources.Any));
        }
        void OnRightTouchUpdate(SteamVR_Action_Boolean p_state)
        {
            if(m_rightTouchParameter != null)
                m_animatorManager.SetParameter(m_rightTouchParameter.name, p_state.GetState(SteamVR_Input_Sources.Any));
        }

        void OnLeftForceUpdate(SteamVR_Action_Single p_value)
        {
            if(m_leftForceParameter != null)
                m_animatorManager.SetParameter(m_leftForceParameter.name, p_value.GetAxis(SteamVR_Input_Sources.Any));
        }
        void OnRightForceUpdate(SteamVR_Action_Single p_value)
        {
            if(m_rightForceParameter != null)
                m_animatorManager.SetParameter(m_rightForceParameter.name, p_value.GetAxis(SteamVR_Input_Sources.Any));
        }

        void OnLeftAxisUpdate(SteamVR_Action_Vector2 p_axis)
        {
            var l_value = p_axis.GetAxis(SteamVR_Input_Sources.Any);

            if(m_leftAxisParameterX != null)
                m_animatorManager.SetParameter(m_leftAxisParameterX.name, l_value.x);

            if(m_leftAxisParameterY != null)
                m_animatorManager.SetParameter(m_leftAxisParameterY.name, l_value.y);
        }
        void OnRightAxisUpdate(SteamVR_Action_Vector2 p_axis)
        {
            var l_value = p_axis.GetAxis(SteamVR_Input_Sources.Any);

            if(m_rightAxisParameterX != null)
                m_animatorManager.SetParameter(m_rightAxisParameterX.name, l_value.x);

            if(m_rightAxisParameterY != null)
                m_animatorManager.SetParameter(m_rightAxisParameterY.name, l_value.y);
        }

        void OnAvatarSetup(CVRAvatar p_avatar)
        {
            try
            {
                m_animatorManager = PlayerSetup.Instance.AnimatorManager;

                if(!m_animatorManager.Parameters.TryGetValue("IndexLeftTrackpadTouch", out m_leftTouchParameter))
                    m_animatorManager.Parameters.TryGetValue("#IndexLeftTrackpadTouch", out m_leftTouchParameter);

                if(!m_animatorManager.Parameters.TryGetValue("IndexLeftTrackpadForce", out m_leftForceParameter))
                    m_animatorManager.Parameters.TryGetValue("#IndexLeftTrackpadForce", out m_leftForceParameter);

                if(!m_animatorManager.Parameters.TryGetValue("IndexLeftTrackpadAxis-x", out m_leftAxisParameterX))
                    m_animatorManager.Parameters.TryGetValue("#IndexLeftTrackpadAxis-x", out m_leftAxisParameterX);

                if(!m_animatorManager.Parameters.TryGetValue("IndexLeftTrackpadAxis-y", out m_leftAxisParameterY))
                    m_animatorManager.Parameters.TryGetValue("#IndexLeftTrackpadAxis-y", out m_leftAxisParameterY);

                if(!m_animatorManager.Parameters.TryGetValue("IndexRightTrackpadTouch", out m_rightTouchParameter))
                    m_animatorManager.Parameters.TryGetValue("#IndexRightTrackpadTouch", out m_rightTouchParameter);

                if(!m_animatorManager.Parameters.TryGetValue("IndexRightTrackpadForce", out m_rightForceParameter))
                    m_animatorManager.Parameters.TryGetValue("#IndexRightTrackpadForce", out m_rightForceParameter);

                if(!m_animatorManager.Parameters.TryGetValue("IndexRightTrackpadAxis-x", out m_rightAxisParameterX))
                    m_animatorManager.Parameters.TryGetValue("#IndexRightTrackpadAxis-x", out m_rightAxisParameterX);

                if(!m_animatorManager.Parameters.TryGetValue("IndexRightTrackpadAxis-y", out m_rightAxisParameterY))
                    m_animatorManager.Parameters.TryGetValue("#IndexRightTrackpadAxis-y", out m_rightAxisParameterY);
            }
            catch(Exception e)
            {
                MelonLoader.MelonLogger.Error(e);
            }
        }

        void OnAvatarClear(CVRAvatar p_avatar)
        {
            try
            {
                m_animatorManager = null;

                m_leftTouchParameter = null;
                m_leftForceParameter = null;
                m_leftAxisParameterX = null;
                m_leftAxisParameterY = null;

                m_rightTouchParameter = null;
                m_rightForceParameter = null;
                m_rightAxisParameterX = null;
                m_rightAxisParameterY = null;
            }
            catch(Exception e)
            {
                MelonLoader.MelonLogger.Error(e);
            }
        }
    }
}
