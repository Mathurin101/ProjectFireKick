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

    private bool isHit = false;
    private bool hasKicked = true;
    private InputAction kickAction;

    private void Awake()
    {
        kickAction = InputManager.instance.GetAction("Kick");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        kickBox.SetActive(false);
        hpDisplay.text = HP.ToString();
    }

    // Update is called once per frame
    void Update()
    {

        Kicking();

    }


    void Kicking()//InputAction.CallbackContext context if i were to kickAction.performed += Kicking;
    {
        if (kickAction.WasPressedThisFrame() && (isHit || hasKicked))//kickAction.WasPressedThisFrame() && (IsHit || hasKicked)
        {
            // Debug.Log("Player kicked");
            Debug.Log("Kick is " + InputManager.instance.GetActionKeyName(kickAction));

            //make the hit box active
            kickBox.SetActive(true);

            //check to see if it hit the fire ball
            hasKicked = kickBox.GetComponent<KickBoxAction>().ItHitBall;
            isHit = false;
            StartCoroutine(MakeKickActive());
        }
    }

    //-------------IDamage----------------//
    public void TakeDamage(int DamageTaken)
    {
        HP -= DamageTaken;
        isHit = true;
        hasKicked = false;
        hpDisplay.text = HP.ToString();
    }

    IEnumerator MakeKickActive()
    {
        yield return new WaitForSeconds(kickBoxDuration);
        kickBox.SetActive(false);
    }
}
