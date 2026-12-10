using UnityEngine;

// Singleton: gọi AudioManager.Instance từ bất kỳ đâu.
// Observer: tự phát âm thanh khi có sự kiện, không cần ai gọi trực tiếp.
public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private AudioSource effectAudioSource;
    [SerializeField] private AudioSource defaultAudioSource;
    [SerializeField] private AudioSource bossAudioSource;
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip reLoadClip;
    [SerializeField] private AudioClip energyClip;

    private void OnEnable() => GameEvents.EnergyCollected += PlayEnergySound;
    private void OnDisable() => GameEvents.EnergyCollected -= PlayEnergySound;

    public void PlayShootSound()
    {
        effectAudioSource.PlayOneShot(shootClip);
    }

    public void PlayReloadSound()
    {
        effectAudioSource.PlayOneShot(reLoadClip);
    }

    public void PlayEnergySound()
    {
        effectAudioSource.PlayOneShot(energyClip);
    }

    public void PlayDefaultAudio()
    {
        bossAudioSource.Stop();
        defaultAudioSource.Play();
    }

    public void PlayBossAudio()
    {
        defaultAudioSource.Stop();
        bossAudioSource.Play();
    }

    public void StopAudioGame()
    {
        effectAudioSource.Stop();
        bossAudioSource.Stop();
        defaultAudioSource.Stop();
    }
}
