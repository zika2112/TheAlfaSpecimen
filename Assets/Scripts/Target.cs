using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] float maxHealt;
    [SerializeField] public ParticleSystem hiteffect;
    float currentHealt;

    // Start is called before the first frame update
    void Start()
    {
        currentHealt = maxHealt;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void takeDamage( float amount) {
        currentHealt -= amount;
        if (currentHealt < 0) {
            Death();
        }
    }
    public void Death()
    {
        Destroy(gameObject, 0.5f);
    }
}
