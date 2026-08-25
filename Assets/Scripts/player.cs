using UnityEngine;

using System.Collections; // BẮT BUỘC THÊM DÒNG NÀY ĐỂ DÙNG COROUTINE



public class Player : MonoBehaviour

{

    [SerializeField]

    private float jumpForce = 15f;

    private Rigidbody2D rb;

    private bool isGrounded;



    // --- QUẢN LÝ NHẢY KÉP ---

    private int jumpCount = 0;

    [SerializeField] private int maxJumps = 2;



    // --- QUẢN LÝ LƯỚT (DASH) VÀ THỂ LỰC (TIM) ---

    [SerializeField] private float dashForce = 20f; // KHOA CHÚ Ý: Hạ số này xuống 10 hoặc 15 nếu chỉ muốn "lướt một tí"

    [SerializeField] private float dashDuration = 0.2f; // Thời gian lướt

    private bool isDashing = false;

    private float originalXPos;



    [Header("Stamina (Hearts) System")]

    [SerializeField] private int maxHearts = 3;

    [SerializeField] private int currentHearts = 3;

    // ----------------------------------



    [SerializeField]

    private Transform groundCheck;

    [SerializeField]

    private float groundCheckRadius = 0.2f;

    [SerializeField]

    private LayerMask groundLayer;



    [SerializeField]

    private Animator anim;

    [SerializeField]

    private BoxCollider2D normalCollider;

    [SerializeField]

    private CapsuleCollider2D duckCollider;



    void Start()

    {

        rb = GetComponent<Rigidbody2D>();

        anim = GetComponent<Animator>();

        normalCollider.enabled = true;

        duckCollider.enabled = false;



        originalXPos = transform.position.x;

        currentHearts = maxHearts; // Nạp đầy tim khi bắt đầu

    }



    void Update()

    {

        isGrounded = CheckIfGrounded();



        if (!isDashing)

        {

            HandleJump();

            HandleDuck();

            HandleDashInput(); // Tích hợp phím Shift PC

        }



        HandleSoundEffect();

        HandleReturnAfterDash();

    }



    private bool CheckIfGrounded()

    {

        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

    }



    private void OnDrawGizmosSelected()

    {

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);

    }



    private void HandleJump()

    {

        if (Input.GetKeyDown(KeyCode.Space))

        {

            MobileJump();

        }

    }



    private void HandleDuck()

    {

        if (Input.GetKeyDown(KeyCode.DownArrow))

        {

            MobileCrouchDown();

        }

        else if (Input.GetKeyUp(KeyCode.DownArrow))

        {

            MobileCrouchUp();

        }

    }



    // ==========================================

    // NHẬN LỆNH LƯỚT BẰNG PHÍM SHIFT TỪ PC

    // ==========================================

    private void HandleDashInput()

    {

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))

        {

            MobileDash();

        }

    }



    private void HandleSoundEffect()

    {

        if (isGrounded && !AudioManager.instance.HasPlayEffectSound())

        {

            AudioManager.instance.PlayTapClip();

            AudioManager.instance.SetHasPlayEffectSound(true);

        }

        else if (!isGrounded)

        {

            AudioManager.instance.SetHasPlayEffectSound(false);

        }

    }



    // ==========================================

    // LOGIC VA CHẠM (QUÁI & ĐỒNG XU)

    // ==========================================

    private void OnTriggerEnter2D(Collider2D collision)

    {

        if (collision.CompareTag("Obstacle"))

        {

            // BẢO VỆ I-FRAMES: Đang lướt thì ngó lơ, xuyên thấu không mất máu

            if (isDashing) return;



            AudioManager.instance.PlayHurtClip();

            TakeDamage();

        }

        else if (collision.CompareTag("Coin"))

        {

            if (currentHearts < maxHearts)

            {

                currentHearts++;

                Debug.Log("Ăn xu hồi chiêu! Số tim hiện tại: " + currentHearts);

                // GameManager.instance.UpdateHeartsUI(currentHearts); // Kích hoạt dòng này nếu đã có code UI

            }

            Destroy(collision.gameObject);

        }

    }



    // ==========================================

    // LOGIC TRỪ MÁU (DÙNG CHUNG CHO LƯỚT VÀ BỊ THƯƠNG)

    // ==========================================

    private void TakeDamage()

    {

        currentHearts--;

        Debug.Log("Mất 1 tim! Số tim còn lại: " + currentHearts);

        // GameManager.instance.UpdateHeartsUI(currentHearts); // Kích hoạt dòng này nếu đã có code UI



        if (currentHearts <= 0)

        {

            Debug.Log("Game Over!");

            // Gọi hàm GameManager.instance.GameOver(); ở đây

        }

    }



    private void HandleReturnAfterDash()

    {

        if (!isDashing && transform.position.x > originalXPos)

        {

            transform.position = Vector2.MoveTowards(transform.position, new Vector2(originalXPos, transform.position.y), 5f * Time.deltaTime);

        }

    }



    // ==========================================

    // KHU VỰC CODE MOBILE TOUCH UI 

    // ==========================================



    public void MobileJump()

    {

        if (isDashing) return;



        if (isGrounded)

        {

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            jumpCount = 1;

            AudioManager.instance.PlayJumpClip();

        }

        else if (jumpCount > 0 && jumpCount < maxJumps)

        {

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.8f);

            jumpCount++;

            AudioManager.instance.PlayJumpClip();

        }

    }



    public void MobileDash()

    {

        // Điều kiện để lướt: Không đang lướt VÀ phải CÓ LỚN HƠN 0 TIM

        if (!isDashing && currentHearts > 0)

        {

            TakeDamage();

            StartCoroutine(DashRoutine());

        }

        else if (currentHearts <= 0)

        {

            Debug.LogWarning("Không đủ tim để xài kỹ năng lướt!");

        }

    }



    public void MobileCrouchDown()

    {

        if (isDashing) return;



        normalCollider.enabled = false;

        duckCollider.enabled = true;

        anim.SetBool("isDuck", true);

    }



    public void MobileCrouchUp()

    {

        normalCollider.enabled = true;

        duckCollider.enabled = false;

        anim.SetBool("isDuck", false);

    }



    // ==========================================

    // LÕI LƯỚT XUYÊN THẤU (I-FRAMES)

    // ==========================================

    private IEnumerator DashRoutine()

    {

        isDashing = true;



        // Vô hình với chướng ngại vật

        gameObject.tag = "Untagged";



        float originalGravity = rb.gravityScale;

        rb.gravityScale = 0f;

        rb.linearVelocity = new Vector2(dashForce, 0f);



        yield return new WaitForSeconds(dashDuration);



        rb.gravityScale = originalGravity;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);



        // Trả lại Tag cũ để có thể bị thương

        gameObject.tag = "Player";

        isDashing = false;

    }

}