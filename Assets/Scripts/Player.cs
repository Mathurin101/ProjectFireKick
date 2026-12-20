using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, IDamage
{

    [Header("Stats")]
    [SerializeField] int HP = 3;
    [SerializeField] float kickBoxDuration = 1.6f;


    [Header("GameObjects")]
    [SerializeField] GameObject kickBox;
    [SerializeField] TextMeshProUGUI hpDisplay;

    private bool wasHit = false;
    private bool wasKickSuccesful = true;
    private InputAction kickAction;

    private void Awake() => kickAction = InputManager.instance.GetAction("Kick");

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        kickBox.SetActive(false);
        hpDisplay.text = HP.ToString();
        kickAction.performed += Kicking;
        kickBox.GetComponent<KickBoxAction>().OnHitBall += HandleHitBall;

    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("wasKickSuccesful: " + wasKickSuccesful + ", wasHit: " + wasHit);
    }


    void Kicking(InputAction.CallbackContext context)// if i were to kickAction.performed += Kicking;
    {

        if (wasHit || wasKickSuccesful)//kickAction.WasPressedThisFrame() && (IsHit || hasKicked)
        {
            // Debug.Log("Player kicked");
            //Debug.Log("Kick is " + InputManager.instance.GetActionKeyName(kickAction));

            //make the hit box active
            kickBox.SetActive(true);

            wasHit = false;
            StartCoroutine(MakeKickActive()); //might have to use this? at the beginning Coroutine _ =  
        }
    }

    //-------------IDamage----------------//
    public void TakeDamage(int damageTaken)
    {
        HP -= damageTaken;
        wasHit = true;
        hpDisplay.text = HP.ToString();

        //check to see if it hit the fire ball
        wasKickSuccesful = false;
    }

    IEnumerator MakeKickActive()
    {
        yield return new WaitForSeconds(kickBoxDuration);
        kickBox.SetActive(false);
        kickBox.GetComponent<KickBoxAction>().OnHitBall += HandleHitBall;
    }

    void HandleHitBall(bool gotHit)
    {
        wasKickSuccesful = gotHit;
        Debug.Log("wasKickSuccesful? set? " + wasKickSuccesful);
    }
}
