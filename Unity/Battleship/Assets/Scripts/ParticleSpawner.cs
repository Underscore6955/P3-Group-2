using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ParticleSpawner : MonoBehaviour
{
    [SerializeField] ParticleSystem missEffectPrefab;
    [SerializeField] ParticleSystem fireEffectPrefab;
    [SerializeField] ParticleSystem smokeEffectPrefab;
    [SerializeField] AudioClip splashSound;
    [SerializeField] AudioClip hitSound;
    [SerializeField] float heightOffset = 0.3f;
    [SerializeField, Range(0f, 1f)] float splashVolume = 1f;
    [SerializeField, Range(0f, 1f)] float hitVolume = 1f;

    AudioSource splashAudioSource;

    void Awake()
    {
        splashAudioSource = GetComponent<AudioSource>();
        splashAudioSource.playOnAwake = false;
        splashAudioSource.spatialBlend = 0f;
    }

    public void SpawnMiss(Vector3 position)
    {
        SpawnEffect(missEffectPrefab, position, false, "Miss effect");

        splashAudioSource.PlayOneShot(splashSound, splashVolume);
    }

    public void SpawnHit(Vector3 position)
    {
        if (Random.value < 0.5f)
            SpawnEffect(fireEffectPrefab, position, true, "Fire effect");
        else
            SpawnEffect(smokeEffectPrefab, position, true, "Smoke effect");

        splashAudioSource.PlayOneShot(hitSound, hitVolume);
    }

    void SpawnEffect(ParticleSystem prefab, Vector3 position, bool loop, string effectName)
    {
        if (prefab == null)
        {
            Debug.LogError($"{effectName} prefab is not assigned.", this);
            return;
        }

        ParticleSystem effect = Instantiate(prefab, position + Vector3.up * heightOffset, prefab.transform.rotation);
        ParticleSystem[] systems = effect.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem system in systems)
        {
            var main = system.main;
            main.loop = loop;
        }
        effect.Play(true);

        if (!loop)
            StartCoroutine(DestroyWhenFinished(effect));
    }

    IEnumerator DestroyWhenFinished(ParticleSystem effect)
    {
        while (effect != null && effect.IsAlive(true))
            yield return null;

        if (effect != null)
            Destroy(effect.gameObject);
    }
}
