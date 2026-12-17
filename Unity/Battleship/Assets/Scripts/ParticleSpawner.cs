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
    [SerializeField] AudioClip radarHitSound;
    [SerializeField] AudioClip radarMissSound;
    [SerializeField] float heightOffset = 0.3f;
    [SerializeField, Range(0f, 1f)] float splashVolume = 1f;
    [SerializeField, Range(0f, 1f)] float hitVolume = 1f;

    AudioSource splashAudioSource;
    Spawnboats spawnBoats;

    void Awake()
    {
        splashAudioSource = GetComponent<AudioSource>();
        splashAudioSource.playOnAwake = false;
        splashAudioSource.spatialBlend = 0f;
        spawnBoats = FindAnyObjectByType<Spawnboats>();
    }
    
    public void SpawnMiss(Vector3 position)
    {
        SpawnEffect(missEffectPrefab, position, false, "Miss effect", null);

        splashAudioSource.PlayOneShot(splashSound, splashVolume);
    }

    public void SpawnHit(Vector3 position, Vector2Int? coords)
    {
        if (Random.value < 0.5f)
            SpawnEffect(fireEffectPrefab, position, true, "Fire effect", coords);
        else
            SpawnEffect(smokeEffectPrefab, position, true, "Smoke effect", coords);

        splashAudioSource.PlayOneShot(hitSound, hitVolume);
	}

	public void RadarSound(bool hit)
	{
        if (hit) splashAudioSource.PlayOneShot(radarHitSound, hitVolume / 1.5f);
        else splashAudioSource.PlayOneShot(radarMissSound, splashVolume / 1.5f);
	}

	void SpawnEffect(ParticleSystem prefab, Vector3 position, bool loop, string effectName, Vector2Int? ship)
    {
        ParticleSystem effect;
        
        if (ship.HasValue)
        {
			effect = Instantiate(prefab, position + Vector3.up * heightOffset, prefab.transform.rotation, spawnBoats.GetShipObj(ship.Value).transform);
		}
        else
        {
			effect = Instantiate(prefab, position + Vector3.up * heightOffset, prefab.transform.rotation);
		}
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
