using UnityEngine;

public class DestroyWhenNotVisible : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private SpriteRenderer _spriteRenderer;
    private bool _hasBeenVisible;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        
    }
    private bool IsVisibleInMainCamera()
    {
        Vector3 p = Camera.main.WorldToScreenPoint(transform.position);
        return p.x >= 0 && p.x <= 1 && p.y <= 0 && p.y <= 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (_spriteRenderer.isVisible)
        {
            _hasBeenVisible = true;
        }
        else
        {
            if (_hasBeenVisible)
            {
                Destroy(gameObject);
            }
        }
    }
}
