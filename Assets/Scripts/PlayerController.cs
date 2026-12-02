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

    Animator anim;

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

        Vector3 curPos = transform.position;
        Vector3 nextPos = new Vector3(x, y, 0) * speed * Time.deltaTime;

        transform.position = curPos + nextPos;


        if (Input.GetButtonDown("Horizontal") ||
            Input.GetButtonUp("Horizontal")){
            anim.SetInteger("Input", (int)x); 
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            for(int i = 0; i < 1; i++)
            {
                GameObject Bullet = Instantiate(PlayerBullet);
                Vector3 bulletPos = transform.position;
                bulletPos.y += 0.3f * i;
                Bullet.transform.position = bulletPos;
                Bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.up*BulletSpeed);
            }
          
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Border")
        {
            switch (collision.gameObject.name)
            {
                case "Top":
                    isTouchTop = true;
                    break;
                case "Bottom":
                    isTouchBottom = true;
                    break;
                case "Right":
                    isTouchRight = true;
                    break;
                case "Left":
                    isTouchLeft = true;
                    break;
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Border")
        {
            switch (collision.gameObject.name)
            {
                case "Top":
                    isTouchTop = false;
                    break;
                case "Bottom":
                    isTouchBottom = false;
                    break;
                case "Right":
                    isTouchRight = false;
                    break;
                case "Left":
                    isTouchLeft = false;
                    break;
            }
        }
    }
}
