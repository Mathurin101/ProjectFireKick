using UnityEngine;

public class Enemy : MonoBehaviour
{

    [Header("Stats")]
    [SerializeField] GameObject fireball;
    [SerializeField] float minFireBallsCD = 1f;
    [SerializeField] float maxFireBallsCD = 10f;

    [Header("Debug")]
    [SerializeField] bool CanShootForever = true;
    [SerializeField] int fireballsPerRound = 10;

    private float ShootingTimer = 0;
    private float ShootCoolDown = 1f;

    private int fireballCounter = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        ShootingTimer += Time.deltaTime;

        SpawnFireballs();
    }

    void SpawnFireballs()
    {

        if (ShootCoolDown <= ShootingTimer && CanShootForever)
        {

            Instantiate(fireball, new Vector3(transform.position.x - 1, transform.position.y, transform.position.z), transform.rotation); //, transform.forward

            //resets the shootingTimer
            ShootingTimer = 0;
            fireballCounter++;
            if (fireballCounter == fireballsPerRound && (maxFireBallsCD - 0.1f) > minFireBallsCD)
            {
                maxFireBallsCD -= 0.1f;
                //Debug.Log("maxFireBallsCD: " + maxFireBallsCD);
                fireballCounter = 0;
            }
            ShootCoolDown = Random.Range(minFireBallsCD, maxFireBallsCD);
            // Debug.Log("ShootCoolDown: " + ShootCoolDown);
        }
    }

}
