using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //Phan Trọng Tiến 2224801030035
    private Rigidbody2D body;
    private Animator ami;
    private bool ground;
    [SerializeField]private float speed;
    [SerializeField] private float jumpPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
     private BoxCollider2D boxCollider;
     private float wallJumpCooldown;
     private float horizontalInput;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        ami = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }
    
    private void Update() {
        horizontalInput = Input.GetAxis("Horizontal");
        body.linearVelocity = new Vector2(horizontalInput * speed,body.linearVelocity.y);

        //qauy mat nhan vat
        if(horizontalInput>0.01f)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if(horizontalInput<-0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
       

        ami.SetBool("run",horizontalInput!=0);
         ami.SetBool("ground",isground());

         if (wallJumpCooldown > 0.2f)
        {
            body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);

            if (onWall() && !isground())
            {
                body.gravityScale = 0;
                body.linearVelocity = Vector2.zero;
            }
            else
                body.gravityScale = 7;

            if (Input.GetKey(KeyCode.Space))
                jump();
        }
        else
            wallJumpCooldown += Time.deltaTime;
    }
    private void jump()
    {
        
        
        if (isground())
        {
            body.linearVelocity =new Vector2(body.linearVelocity.x,jumpPower);
            ami.SetTrigger("jump");
        }
        else if (onWall() && !isground())
        {
            if (horizontalInput == 0)
            {
                body.linearVelocity = new Vector2(-Mathf.Abs(transform.localScale.x) * 10, 0);
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
                body.linearVelocity = new Vector2(-Mathf.Abs(transform.localScale.x) * 3,  6);

            wallJumpCooldown = 0;
        }
        
    }//Phan Trọng Tiến 2224801030035
    private void OnCollisionEnter2D(Collision2D other) {
    }
    private bool isground()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }//Phan Trọng Tiến 2224801030035
    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return raycastHit.collider != null;
    }
    public bool canAttack()
    {
        return horizontalInput == 0 && isground() && !onWall();
    }
}
