using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public bool isTouchTop;
    public bool isTouchBottom;
    public bool isTouchRight;
    public bool isTouchLeft;

    public GameObject PlayerBullet;
    public float BulletSpeed;

    Animator anim;

    //int[] scores = new int[5];

    void Start()
    {
        //bool a = true;
        //bool b = false;
        //gameObject.SetActive(a && b);

        //transform.position = Vector3.one; //(좌표 1,1,1)

        //Vector2 playerPos = transform.position;

        //playerPos.x = playerPos.x + 5;
        //transform.position = playerPos;

        //Debug.Log(playerPos.x);
        //Debug.Log(playerPos.y);

    //    for (int i = 0; i < scores.Length; i++)
    //    {
    //        scores[i] = (i + 1) * 10;
    //        Debug.Log(scores[i]);
    //    }
    }

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        //float moveX = 0f;
        //float moveY = 0f;

        //if (Input.GetKey(KeyCode.RightArrow)) moveX = 1f;
        //if (Input.GetKey(KeyCode.LeftArrow)) moveX = -1f;
        //if (Input.GetKey(KeyCode.UpArrow)) moveY = 1f;
        //if (Input.GetKey(KeyCode.DownArrow)) moveY = -1f;

        //Vector3 move = new Vector3(moveX, moveY, 0f);
        //transform.position += move * playerSpeed * Time.deltaTime;

        float x = Input.GetAxisRaw("Horizontal");
        if ((isTouchRight && x == 1) || (isTouchLeft && x == -1))
            x = 0;

        float y = Input.GetAxisRaw("Vertical");
        if ((isTouchTop && y == 1) || (isTouchBottom && y == -1))
            y = 0;

        transform.position += new Vector3(x, y, 0) * speed * Time.deltaTime;

        if (Input.GetButtonDown("Horizontal") ||
            Input.GetButtonUp("Horizontal")){
            anim.SetInteger("Input", (int)x); 
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject bullet = Instantiate(PlayerBullet, transform.position, Quaternion.identity);
            bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.up * BulletSpeed);
        }
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Border"))
            SetTouch(collision.gameObject.name, true);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Border"))
            SetTouch(collision.gameObject.name, false);
    }

    void SetTouch(string borderName, bool value)
    {
        switch (borderName)
        {
            case "Top": isTouchTop = value; break;
            case "Bottom": isTouchBottom = value; break;
            case "Right": isTouchRight = value; break;
            case "Left": isTouchLeft = value; break;
        }
    }
}
