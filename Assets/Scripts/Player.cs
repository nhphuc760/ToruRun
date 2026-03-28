using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called before the first frame update
    
    Rigidbody2D m_rb;
    Collider2D m_collider;
    bool m_isGrounded;
    float returnSpeed = 3f;
    [Header("Setting force")]
    public float jumpForce;
    public float downForce;
    public float flyGravity;
    [Header("LayerMask that ends the game")]
    public LayerMask checkObstacle;
    [Header("Setting Ground Test Zone")]
    public float rayDistance = 0.1f;
    public Vector2 capsuleSize = new Vector2(0.5f, 0.2f);
    public Transform platformCheck;
    public LayerMask checkIsOnGround;
    [Header("Gravity settings while jumping")]

    public float gravityJump = 4f;
    public float gravityFalll = 6f;
    public LayerMask checkIsOnPlatform;
    void Start()
    {
        m_rb = GetComponent<Rigidbody2D>();
        m_collider = GetComponent<Collider2D>();
    }
    private void OnEnable()
    {
        transform.position = new Vector3(-5f, -2.5f, 0f);
    }
    // Update is called once per frame
    void Update()
    {
        if (GamePadController.Ins.Jump)
        {

                Jump(jumpForce);            
        }
        if (GamePadController.Ins.Fly && m_rb.velocity.y < 0)
        {
            Fly();
        }
        else
            m_rb.gravityScale = m_rb.velocity.y < 0 ? gravityFalll : gravityJump;

        //if(m_rb.velocity.x > 0 && m_rb.velocity.y < 0)
        //{
        //    m_rb.velocity = new Vector2(0f, m_rb.velocity.y);
        //}
        if(GamePadController.Ins.DownStair)
        {
            Down();
        }
        if(transform.position.x > -5f)
            transform.position = new Vector3(-5f, transform.position.y, 0f);
        if(transform.position.x < -5f)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, 1f, checkObstacle);
            if (hit.collider)
            {

                GameController.Ins.IsGameOver = true;
            }
            
                Vector2 newPos2D = Vector2.MoveTowards(
                transform.position,
                new Vector2(-5f, transform.position.y),
                returnSpeed * Time.deltaTime
                    );
                transform.position = new Vector3(newPos2D.x, newPos2D.y, 0f);          
        }
    }  
    IEnumerator DisableCollisionWithPlatform(float time)
    {
        Collider2D platformCollider = GetGroundandPlat(platformCheck);
        if(platformCollider != null)
        {
            Physics2D.IgnoreCollision(m_collider, platformCollider, true); // bo qua va cham
            //platformCollider.enabled = false;
            yield return new WaitForSeconds(time); // cho time giay de nhan vat roi qua platform
            //platformCollider.enabled = true;
            Physics2D.IgnoreCollision(m_collider, platformCollider, false); // bat lai va cham
        }
        
    }
    Collider2D GetGroundandPlat(Transform origin)
    {
        RaycastHit2D hit = Physics2D.Raycast(origin.position, Vector2.down, rayDistance, checkIsOnPlatform);
        if(hit.collider != null)
        {
            return hit.collider;
        }
        return null;
    }

    void Jump(float jumpForce)
    {
        m_isGrounded = Physics2D.OverlapCapsule(
                platformCheck.position,
                capsuleSize,
                CapsuleDirection2D.Horizontal,
                0f,
                checkIsOnGround
                );
        if( m_isGrounded ) {
            m_rb.velocity = Vector2.zero;
            m_rb.velocity = new Vector2(0f, jumpForce);
            AUController.Ins.PlaySound(AUController.Ins.jumpSound);
        }
    }
    void Down()
    {
        m_isGrounded = Physics2D.OverlapCapsule(
        platformCheck.position,
        capsuleSize,
        CapsuleDirection2D.Horizontal,
        0f,
        checkIsOnPlatform
        );
        
        m_rb.velocity = Vector2.down * downForce;
        if ( m_isGrounded )
        { 
            StartCoroutine(DisableCollisionWithPlatform(0.2f)); 
        }
        
    }
    void Fly()
    {
        m_rb.gravityScale = flyGravity;
    }
    public void magnetEffect()
    {

    }

    public void cloverEffect()
    {

    }
}
