using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour
{

    [SerializeField] int damage;
    [SerializeField] float shootRange;
    [SerializeField] float impactForce;
    [SerializeField] float cadence;
    [SerializeField] ParticleSystem particle;

    AudioSource audioSource;
    private Camera cam;
    Ray ray;
    RaycastHit hit;
    float timer;
  
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        cam = Camera.main;
        timer = cadence;
    }

  
    void Update()
    {
        timer += Time.deltaTime;
        if (Input.GetMouseButtonDown(0) && timer > cadence)
        {
            Pum();
        }
    }

    void Pum()
    {
        timer = 0;
        particle.Play();
        audioSource.Play();

        ray.origin = cam.transform.position;
        ray.direction = cam.transform.forward;

        if (Physics.Raycast(ray, out hit, shootRange))
        {

            Debug.Log("Le he dado a " + hit.collider.name);
            Target target = hit.collider.GetComponent<Target>();
            if (target != null) {
                target.takeDamage(damage);
                target.hiteffect.transform.position = hit.point;
                target.hiteffect.Play();

                if (hit.rigidbody != null) {
                    hit.rigidbody.AddForce(-hit.normal * impactForce);
                }
            }

            

        }

    }
}

