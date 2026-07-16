using System;
using RiftRunner.Combat;
using RiftRunner.Stage;
using UnityEngine;

namespace RiftRunner.Presentation
{
[DisallowMultipleComponent]
public sealed class StageAudioController : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioClip shotClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip portalClip;
    [SerializeField] private PlayerBlaster blaster;
    [SerializeField] private DamageableBehaviour playerHealth;
    [SerializeField] private StageController stage;
    [SerializeField] private CameraFollow2D cameraFollow;

    public void Configure(
        AudioSource configuredMusicSource,
        AudioSource configuredEffectsSource,
        AudioClip configuredShotClip,
        AudioClip configuredHitClip,
        AudioClip configuredPortalClip,
        PlayerBlaster configuredBlaster,
        DamageableBehaviour configuredPlayerHealth,
        StageController configuredStage,
        CameraFollow2D configuredCameraFollow)
    {
        musicSource = configuredMusicSource;
        effectsSource = configuredEffectsSource != null
            ? configuredEffectsSource
            : throw new ArgumentNullException(nameof(configuredEffectsSource));
        shotClip = configuredShotClip;
        hitClip = configuredHitClip;
        portalClip = configuredPortalClip;
        blaster = configuredBlaster;
        playerHealth = configuredPlayerHealth;
        stage = configuredStage;
        cameraFollow = configuredCameraFollow;
        ApplyVolumes();
        Subscribe();
    }

    private void OnShot(Projectile2D projectile)
    {
        Play(shotClip, 0.7f);
    }

    private void OnHit(DamageInfo damage)
    {
        Play(hitClip, 0.85f);
        cameraFollow?.AddImpulse(0.34f);
    }

    private void OnCheckpoint(string checkpointId)
    {
        Play(portalClip, 0.35f);
    }

    private void OnVictory()
    {
        Play(portalClip, 1f);
        cameraFollow?.AddImpulse(0.48f);
    }

    private void Play(AudioClip clip, float volume)
    {
        if (clip != null && effectsSource != null)
        {
            effectsSource.PlayOneShot(clip, volume);
        }
    }

    private void ApplyVolumes()
    {
        if (musicSource != null)
        {
            musicSource.volume = PlayerPrefs.GetFloat("music-volume", 0.55f);
        }

        if (effectsSource != null)
        {
            effectsSource.volume = PlayerPrefs.GetFloat("effects-volume", 0.8f);
        }
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        Unsubscribe();
        if (blaster != null)
        {
            blaster.Fired += OnShot;
        }

        if (playerHealth != null)
        {
            playerHealth.Damaged += OnHit;
        }

        if (stage != null)
        {
            stage.CheckpointReached += OnCheckpoint;
            stage.Victory += OnVictory;
        }
    }

    private void Unsubscribe()
    {
        if (blaster != null)
        {
            blaster.Fired -= OnShot;
        }

        if (playerHealth != null)
        {
            playerHealth.Damaged -= OnHit;
        }

        if (stage != null)
        {
            stage.CheckpointReached -= OnCheckpoint;
            stage.Victory -= OnVictory;
        }
    }
}
}
