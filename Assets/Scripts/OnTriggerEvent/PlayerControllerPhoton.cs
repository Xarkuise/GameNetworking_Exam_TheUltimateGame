using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(PhotonView))]
public class PlayerControllerPhoton : MonoBehaviourPun
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float collisionOffset = 0.05f;
    [SerializeField] private ContactFilter2D movementFilter;

    private Rigidbody2D rb;
    private Vector2 movementInput;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private readonly List<RaycastHit2D> castCollisions = new List<RaycastHit2D>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // top-down
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void Start()
    {
        // Only the local owner simulates physics
        rb.isKinematic = !photonView.IsMine;
        if (!photonView.IsMine)
        {
            // disable animator root input changes from remote input
            return;
        }
    }

    // Use FixedUpdate for physics
    private void FixedUpdate()
    {
        if (!photonView.IsMine) return;
        TryMove();
    }

    private void TryMove()
    {
        if (movementInput != Vector2.zero)
        {
            // full move
            if (!WillCollide(movementInput))
            {
                rb.velocity = movementInput * moveSpeed;
            }
            // x only
            else if (!WillCollide(new Vector2(movementInput.x, 0)))
            {
                rb.velocity = new Vector2(movementInput.x, 0) * moveSpeed;
            }
            // y only
            else if (!WillCollide(new Vector2(0, movementInput.y)))
            {
                rb.velocity = new Vector2(0, movementInput.y) * moveSpeed;
            }
            else
            {
                rb.velocity = Vector2.zero;
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }

    private bool WillCollide(Vector2 dir)
    {
        int count = rb.Cast(
            dir.normalized,
            movementFilter,
            castCollisions,
            moveSpeed * Time.fixedDeltaTime + collisionOffset
        );
        return count > 0;
    }

    // Input System callback (Player Input → Invoke Unity Events OR Send Messages with OnMove(InputValue))
    public void Move(InputAction.CallbackContext context)
    {
        if (!photonView.IsMine) return;

        movementInput = context.ReadValue<Vector2>();

        if (context.started) animator.SetBool("isWalking", true);
        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastMoveX", movementInput.x);
            animator.SetFloat("LastMoveY", movementInput.y);
            movementInput = Vector2.zero;
        }

        animator.SetFloat("MoveX", movementInput.x);
        animator.SetFloat("MoveY", movementInput.y);

        if (movementInput.x < 0f) spriteRenderer.flipX = true;
        else if (movementInput.x > 0f) spriteRenderer.flipX = false;
    }
}
