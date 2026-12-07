using UnityEngine;

public class AfterImage : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private float lifeTime = 0.5f;

    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        Color color = _spriteRenderer.color;
        color.a = 0.5f;
        _spriteRenderer.color = color;

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        Color color = _spriteRenderer.color;

        color.a -= Time.deltaTime / lifeTime;

        _spriteRenderer.color = color;
    }
}

