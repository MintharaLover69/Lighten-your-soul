using UnityEngine;

public class ParticleSystemTrigger : MonoBehaviour
{
    [SerializeField] private ParticleSystem ps;
    public void PlayParticleEffect()
    {
        ps.Play();
    }
    public void StopParticleEffect()
    {
        ps.Stop();
    }
}
