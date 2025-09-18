using UnityEngine;

public class DecalLifetime : MonoBehaviour
{
    public float lifetime = 30f;
    
    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}