using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

namespace GameLib.SoundSystem
{
    public class SoundManager : MonoBehaviour
    {
        [Header("Mixer (없으면 비워둬도 됨)")]
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup musicGroup;

        [Header("BGM (씬마다 다르게 할당: Title / InGame)")]
        [SerializeField] private SoundClipSO bgmClip;

        [Header("게임플레이 SFX (게임 씬에서만 할당)")]
        [SerializeField] private SoundClipSO starClip;
        [SerializeField] private SoundClipSO enemyKillClip;
        [SerializeField] private SoundClipSO goalClip;
        [SerializeField] private SoundClipSO successClip;   // 안 쓰면 비워둬도 됨
        [SerializeField] private SoundClipSO failClip;
        [SerializeField] private SoundClipSO blockClip;
        [SerializeField] private SoundClipSO resultStarClip;
        [SerializeField] private SoundClipSO swingClip;

        [Header("SFX 동시 재생 개수")]
        [SerializeField] private int sfxSourceCount = 8;

        private readonly List<AudioSource> _sfxSources = new();
        private AudioSource _bgmSource;

        private void Awake()
        {
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.playOnAwake = false;
            _bgmSource.loop = true;
            if (musicGroup != null) _bgmSource.outputAudioMixerGroup = musicGroup;

            for (int i = 0; i < sfxSourceCount; i++)
            {
                AudioSource src = gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.spatialBlend = 0f; // 2D
                _sfxSources.Add(src);
            }
        }

        private void OnEnable()
        {
            GameEvents.OnStarPicked += HandleStar;
            GameEvents.OnEnemyKilled += HandleEnemyKilled;
            GameEvents.OnGoalReached += HandleGoal;
            GameEvents.OnGameSuccess += HandleSuccess;
            GameEvents.OnGameFail += HandleFail;
            GameEvents.OnBlockMoved += HandleBlock;
            GameEvents.OnResultStarShown += HandleResultStar;
            GameEvents.OnPlayerAttacked += HandleAttack;
        }

        private void OnDisable()
        {
            GameEvents.OnStarPicked -= HandleStar;
            GameEvents.OnEnemyKilled -= HandleEnemyKilled;
            GameEvents.OnGoalReached -= HandleGoal;
            GameEvents.OnGameSuccess -= HandleSuccess;
            GameEvents.OnGameFail -= HandleFail;
            GameEvents.OnBlockMoved -= HandleBlock;
            GameEvents.OnResultStarShown -= HandleResultStar;
            GameEvents.OnPlayerAttacked -= HandleAttack;
        }

        private void Start() => PlayBgm(bgmClip);

        // ---- 핸들러 ----
        private void HandleAttack() => PlaySfx(swingClip);
        private void HandleStar() => PlaySfx(starClip);
        private void HandleEnemyKilled() => PlaySfx(enemyKillClip);
        private void HandleGoal() => PlaySfx(goalClip);
        private void HandleSuccess(int _) => PlaySfx(successClip);
        private void HandleFail(FailReason _) => PlaySfx(failClip);
        private void HandleBlock() => PlaySfx(blockClip);
        private void HandleResultStar(int _) => PlaySfx(resultStarClip);

        // ---- 재생 ----
        private void PlaySfx(SoundClipSO clip)
        {
            if (clip == null || clip.audioClip == null) return;

            AudioSource src = GetFreeSource();
            if (clip.audioType == AudioTypes.Sfx && sfxGroup != null)
                src.outputAudioMixerGroup = sfxGroup;
            else if (clip.audioType == AudioTypes.Music && musicGroup != null)
                src.outputAudioMixerGroup = musicGroup;
            else
                src.outputAudioMixerGroup = null;

            src.clip = clip.audioClip;
            src.volume = clip.volume;
            src.pitch = clip.pitch;
            if (clip.randomizePitch)
                src.pitch += Random.Range(-clip.randomPitchModifier, clip.randomPitchModifier);
            src.loop = false;
            src.Play();
        }

        private AudioSource GetFreeSource()
        {
            foreach (AudioSource s in _sfxSources)
                if (!s.isPlaying) return s;
            return _sfxSources[0]; // 다 쓰는 중이면 첫 번째 재사용
        }

        public void PlayBgm(SoundClipSO clip)
        {
            if (clip == null || clip.audioClip == null) return;
            _bgmSource.clip = clip.audioClip;
            _bgmSource.volume = clip.volume;
            _bgmSource.pitch = clip.pitch;
            _bgmSource.Play();
        }
    }
}