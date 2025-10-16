using UnityEngine;

public class LightbugsRandomizer : MonoBehaviour
{
    public float x, y, z;
    public float ChangeSpeed, ChangeOrbitalsTime;
    float Timer;
    public ParticleSystem BugsParticles;
    public ParticleSystem.VelocityOverLifetimeModule velocity;
    private void Start()
    {
        velocity = BugsParticles.velocityOverLifetime;
    }
    public void Update()
    {
        velocity.orbitalX = Mathf.Lerp(velocity.orbitalX.constant, x, Time.deltaTime * ChangeSpeed);
        velocity.orbitalY = Mathf.Lerp(velocity.orbitalY.constant, y, Time.deltaTime * ChangeSpeed);
        velocity.orbitalZ = Mathf.Lerp(velocity.orbitalZ.constant, z, Time.deltaTime * ChangeSpeed);

        if (Time.time >= Timer)
        {
            x = Random.Range(-1f, 1f);
            y = Random.Range(-1f, 1f);
            z = Random.Range(-1f, 1f);
            Timer = Time.time + ChangeOrbitalsTime;
        }
    }
}
