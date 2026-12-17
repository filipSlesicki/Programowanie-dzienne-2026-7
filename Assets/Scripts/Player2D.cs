using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player2D : MonoBehaviour
{
    public float speed = 3;
    public float horizontalBounds = 8.5f;
    public GameObject bullet;
    public Transform shootPoint;
    public TMP_Text pointsText;
    private InputAction moveInput;
    private InputAction attackInput;
    private InputAction changeWeaponInput;
    private int points;
    private int health = 3;
    public GameObject[] healthPoints;
    public GameObject[] weapons;
    private int currentWeaponIndex;

    public Transform target;

    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        attackInput = InputSystem.actions.FindAction("Attack");
        changeWeaponInput = InputSystem.actions.FindAction("ChangeWeapon");
    }

    // Update is called once per frame
    void Update()
    {
        //Vector3 directionToTarget = target.position - transform.position;
        //Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, directionToTarget);
        //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.2f);
      
        Vector2 moveDirection = moveInput.ReadValue<Vector2>();
        // Je¿eli pozycja na x jest wiêksza ni¿ 8 i chce siê ruszyæ w prawo
        if (transform.position.x > horizontalBounds && moveDirection.x > 0)
        {
            // to nie ruszaj siê w prawo
            moveDirection.x = 0;
        }

        transform.position += new Vector3(moveDirection.x, moveDirection.y, 0) * speed * Time.deltaTime;
        if (transform.position.x < -horizontalBounds) // Drugi sposób
        {
            // Jeœli ruszy³ siê za daleko w lewo, to przesuñ go na graniczn¹ pozycjê na x
            Vector3 position = transform.position; // Tworzê zmienn¹ z obecn¹ pozycj¹, któr¹ modyfikujê, bo nie mo¿na zmodyfikowaæ samego x w transform.position
            position.x = -horizontalBounds;
            transform.position = position;
        }

        if (attackInput.WasPerformedThisFrame())
        {
            //Shoot
            Instantiate(bullet, shootPoint.position, shootPoint.rotation);
        }

        float changeWeaponValue = changeWeaponInput.ReadValue<float>();
        if (changeWeaponValue != 0)
        {
            if (changeWeaponValue == 1)
            {
                weapons[currentWeaponIndex].SetActive(false);
                currentWeaponIndex++;
                weapons[currentWeaponIndex].SetActive(true);
                Debug.Log("Next weapon");
            }
            else if (changeWeaponValue == -1)
            {
                weapons[currentWeaponIndex].SetActive(false);
                currentWeaponIndex--;
                weapons[currentWeaponIndex].SetActive(true);
                Debug.Log("Previous weapon");
            }
        }
    }

    public void AddPoints(int amount)
    {
        points += amount;
        pointsText.text = points.ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy"))
        {
       
            health--; // health -=1
            healthPoints[health].SetActive(false);

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
