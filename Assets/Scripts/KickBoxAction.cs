using UnityEngine;

public class KickBoxAction : MonoBehaviour
{
    public delegate void HitBallEventHandler(bool gotHit);
    public event HitBallEventHandler OnHitBall;

    void OnDisable()
    {
        //OnHitBall?.Invoke(false);
        OnHitBall = null;
    }
    void OnEnable()
    {
        OnHitBall?.Invoke(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Projectile"))
        {
            OnHitBall?.Invoke(true);
            GameManager.instance.IncreaseFireKickedCounter();
        }
    }
}
