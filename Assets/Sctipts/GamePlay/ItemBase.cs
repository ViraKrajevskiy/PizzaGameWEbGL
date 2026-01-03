using UnityEngine;

public class ItemBase : MonoBehaviour
{
    public Sprite eyeOpenSprite;
    public Sprite eyeClosedSprite;
    public int typeIndex; 
    public Color myColor; 
    private bool isMerged = false; 

    public GameObject mergeEffectPrefab; 
    private SpriteRenderer sr;

    [Header("Звуки")]
    public AudioClip mergeClip;

    [Header("Настройки моргания")]
    public float blinkChance = 0.1f; 
    private float nextBlinkTime;
    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        nextBlinkTime = Time.time + Random.Range(2f, 5f);
    }
    void Update()
    {
        if (Time.time >= nextBlinkTime)
        {
            StartCoroutine(BlinkRoutine());
            nextBlinkTime = Time.time + Random.Range(3f, 8f);
        }
    }
    System.Collections.IEnumerator BlinkRoutine()
    {
        sr.sprite = eyeClosedSprite;
        yield return new WaitForSeconds(0.15f); 
        sr.sprite = eyeOpenSprite;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        ItemBase other = collision.gameObject.GetComponent<ItemBase>();
        if (other != null && !isMerged && !other.isMerged)
        {
            if (other.typeIndex == this.typeIndex)
            {
                if (gameObject.GetInstanceID() < collision.gameObject.GetInstanceID())
                {
                    Merge(other);
                }
            }
        }
    }
    void Merge(ItemBase other)
    {
        isMerged = true;
        other.isMerged = true;
        Vector3 spawnPos = (transform.position + other.transform.position) / 2;
        spawnPos.z = -1f; 
        if (mergeClip != null)
        {
            AudioSource.PlayClipAtPoint(mergeClip, transform.position);
        }
        if (mergeEffectPrefab != null)
        {
            GameObject effect = Instantiate(mergeEffectPrefab, spawnPos, Quaternion.identity);
            ParticleSystem ps = effect.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main; 
                main.startColor = myColor; 
            }
            Destroy(effect, 2f);
        }
        int nextIndex = typeIndex + 1;
        Destroy(gameObject);
        Destroy(other.gameObject);
        if (nextIndex < GameManager.Instance.spawner.allBallTypes.Length)
        {
            GameManager.Instance.spawner.SpawnBall(nextIndex, (Vector2)spawnPos);
        }
        GameManager.Instance.AddScore(typeIndex);
    }
}