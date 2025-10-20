using UnityEngine;

public class CoinController : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 180f;
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 1f;

    [Header("Effects")]
    public ParticleSystem collectEffect;
    public Light coinLight;
    public AudioClip collectSound;

    private Vector3 startPosition;
    private bool isCollected = false;
    private AudioSource audioSource;

    void Start()
    {
        startPosition = transform.position;
        audioSource = GetComponent<AudioSource>();

        InitializeLight();
        InitializeAudio();
    }

    void InitializeLight()
    {
        // —оздаем свет если его нет
        if (coinLight == null)
        {
            GameObject lightObj = new GameObject("CoinLight");
            lightObj.transform.SetParent(transform);
            lightObj.transform.localPosition = Vector3.zero;

            coinLight = lightObj.AddComponent<Light>();
            coinLight.type = LightType.Point;
            coinLight.color = Color.yellow;
            coinLight.intensity = 2f;
            coinLight.range = 2f;
            coinLight.shadows = LightShadows.Soft;
        }
    }

    void InitializeAudio()
    {
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1.0f;
            audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
            audioSource.maxDistance = 15f;
            audioSource.playOnAwake = false;
        }
    }

    void Update()
    {
        if (isCollected) return;

        RotateCoin();
        FloatMovement();
        PulsateLight();
    }

    void RotateCoin()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0, Space.World);
    }

    void FloatMovement()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void PulsateLight()
    {
        if (coinLight != null)
        {
            float intensity = 1.5f + Mathf.Sin(Time.time * floatFrequency * 2f) * 0.5f;
            coinLight.intensity = intensity;
        }
    }

    public void Collect()
    {
        if (isCollected) return;

        isCollected = true;

        // ¬изуальные эффекты
        PlayCollectEffects();

        // ќтключаем компоненты
        GetComponent<Renderer>().enabled = false;
        GetComponent<Collider>().enabled = false;
        if (coinLight != null) coinLight.enabled = false;

        // ”ничтожаем через врем€
        Destroy(gameObject, 2f);
    }

    void PlayCollectEffects()
    {
        // Ёффект частиц
        if (collectEffect != null)
        {
            ParticleSystem effect = Instantiate(collectEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, 2f);
        }

        // «вук
        if (collectSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(collectSound);
        }
    }
}