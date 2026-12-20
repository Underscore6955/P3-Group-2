using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundSound : MonoBehaviour
{
    [SerializeField] AudioClip startSound;
    [SerializeField] AudioClip battleSound;
    [SerializeField] AudioClip victorySound;
    [SerializeField] AudioClip loseSound;
    [SerializeField] AudioClip seaqullSound;
    [SerializeField, Range(0f, 1f)] float backgroundVolume = 1f;

    AudioSource backgroundAudioSource;
    float seagullTimer;

    void Awake()
    {
        backgroundAudioSource = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        PlayMusic(startSound, true);
        seagullTimer = Random.Range(15f, 35f);
    }

    void Update()
    {
        if (seaqullSound == null)
            return;

        seagullTimer -= Time.deltaTime;
        if (seagullTimer <= 0f)
        {
            backgroundAudioSource.PlayOneShot(seaqullSound, 0.3f);
            seagullTimer = Random.Range(15f, 35f);
        }
    }

    public void PlayBattleSound() => PlayMusic(battleSound, true);
    public void PlayVictorySound() => PlayMusic(victorySound, false);
    public void PlayLoseSound() => PlayMusic(loseSound, false);

    void PlayMusic(AudioClip clip, bool loop)
    {
        backgroundAudioSource.Stop();
        backgroundAudioSource.clip = clip;
        backgroundAudioSource.loop = loop;
        backgroundAudioSource.volume = backgroundVolume;
        backgroundAudioSource.spatialBlend = 0f;
        backgroundAudioSource.Play();
    }
}
