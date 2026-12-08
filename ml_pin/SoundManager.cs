using ABI_RC.Core.AudioEffects;
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace ml_pin
{
    class SoundManager
    {
        public enum SoundType
        {
            PlayerJoin = 0,
            PlayerLeave,
            FriendJoin,
            FriendLeave
        }

        const string c_modName = "PlayersInstanceNotifier";

        bool m_loaded = false;
        readonly AudioClip[] m_clips = null;
        readonly int[] m_clipDelays = null;
        readonly int[] m_playTicks = null;

        const int c_clipsCount = 4;

        internal SoundManager()
        {
            m_clips = new AudioClip[c_clipsCount];
            for(int i = 0; i < c_clipsCount; i++)
                m_clips[i] = null;

            m_clipDelays = new int[c_clipsCount];
            m_clipDelays[(int)SoundType.PlayerJoin] = 708;
            m_clipDelays[(int)SoundType.PlayerLeave] = 380;
            m_clipDelays[(int)SoundType.FriendJoin] = 708;
            m_clipDelays[(int)SoundType.FriendLeave] = 380;

            m_playTicks = new int[c_clipsCount];
            for(int i = 0; i < c_clipsCount; i++)
                m_playTicks[i] = 0;
        }
        public void LoadSounds()
        {
            if(!m_loaded)
            {
                MelonLoader.MelonCoroutines.Start(LoadAudioClip(SoundType.PlayerJoin, Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory, c_modName, "player_join.wav")));
                MelonLoader.MelonCoroutines.Start(LoadAudioClip(SoundType.PlayerLeave, Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory, c_modName, "player_leave.wav")));
                MelonLoader.MelonCoroutines.Start(LoadAudioClip(SoundType.FriendJoin, Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory, c_modName, "friend_join.wav")));
                MelonLoader.MelonCoroutines.Start(LoadAudioClip(SoundType.FriendLeave, Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory, c_modName, "friend_leave.wav")));

                m_loaded = true;
            }
        }

        IEnumerator LoadAudioClip(SoundType p_type, string p_path)
        {
            using UnityWebRequest l_uwr = UnityWebRequestMultimedia.GetAudioClip("file://" + p_path, AudioType.WAV);
            ((DownloadHandlerAudioClip)l_uwr.downloadHandler).streamAudio = true;
            yield return l_uwr.SendWebRequest();

            if((l_uwr.result == UnityWebRequest.Result.ConnectionError) || (l_uwr.result == UnityWebRequest.Result.ProtocolError))
            {
                MelonLoader.MelonLogger.Warning(l_uwr.error);
                yield break;
            }

            AudioClip l_content;
            AudioClip l_clip = (l_content = DownloadHandlerAudioClip.GetContent(l_uwr));
            yield return l_content;
            if(!l_uwr.isDone || (l_clip == null))
                yield break;

            m_clips[(int)p_type] = l_clip;
            m_clipDelays[(int)p_type] = (int)(l_clip.length * 1000f);
        }

        public void PlaySound(SoundType p_type)
        {
            if(m_loaded && (m_clips[(int)p_type] != null))
            {
                if(Settings.Delay)
                {
                    int l_tick = Environment.TickCount;
                    if(l_tick - m_playTicks[(int)p_type] > m_clipDelays[(int)p_type])
                    {
                        m_playTicks[(int)p_type] = l_tick;
                        InterfaceAudio.Instance.UserInterfaceAudio.PlayOneShot(m_clips[(int)p_type], Settings.Volume * 0.01f);
                    }
                }
                else
                {
                    m_playTicks[(int)p_type] = Environment.TickCount;
                    InterfaceAudio.Instance.UserInterfaceAudio.PlayOneShot(m_clips[(int)p_type], Settings.Volume * 0.01f);
                }
            }
        }
    }
}
