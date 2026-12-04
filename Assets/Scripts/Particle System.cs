using System.Diagnostics.Contracts;
using UnityEngine;

public class ParticleTrigger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private ParticleSystem particleSystem;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            particleSystem.Play();
        }
    }
}
