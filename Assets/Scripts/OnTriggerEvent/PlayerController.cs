using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PhotonView))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviourPun, IPunObservable
{
    [Header("Speeds")]
    [SerializeField] float walkSpeed = 3.5f;
    [SerializeField] float runSpeed = 6.0f;

    [Header("Collision (optional)")]
    [SerializeField] bool useCollisionFilter = false;
    [SerializeField] ContactFilter2D movementFilter;
    [SerializeField] float collisionOffset = 0.05f;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;

    Vector2 input;
    bool isRunning;

    readonly List<RaycastHit2D> hits = new List<RaycastHit2D>();

    // remote smoothing + remote anim params
    Vector2 netPos, netVel;
    float netSpeed, netMoveX, netMoveY;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        // top-down defaults
        rb.bodyType = RigidbodyType2D.Dynamic;   // IMPORTANT
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Start()
    {
        rb.isKinematic = !photonView.IsMine;   // owner simulates; remotes are kinematic
        netPos = rb.position;
        netVel = Vector2.zero;
    }

    void Update()
    {
        if (photonView.IsMine)
        {
            // ---- input (WASD/Arrows + Shift) ----
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");
            input = input.normalized;
            isRunning = Input.GetKey(KeyCode.LeftShift);

            // flip
            if (input.x < 0f) sr.flipX = true;
            else if (input.x > 0f) sr.flipX = false;

            // drive animator
            float speedMag = input.sqrMagnitude;
            anim.SetFloat("Speed", speedMag);
            anim.SetFloat("MoveX", input.x);
            anim.SetFloat("MoveY", input.y);
        }
        else
        {
            // smooth remotes and apply remote anim params
            rb.MovePosition(Vector2.Lerp(rb.position, netPos, 15f * Time.deltaTime));
            rb.velocity = Vector2.Lerp(rb.velocity, netVel, 15f * Time.deltaTime);

            anim.SetFloat("Speed", netSpeed);
            anim.SetFloat("MoveX", netMoveX);
            anim.SetFloat("MoveY", netMoveY);
            if (netMoveX < 0f) sr.flipX = true;
            else if (netMoveX > 0f) sr.flipX = false;
        }
    }

    void FixedUpdate()
    {
        if (!photonView.IsMine) return;

        float speed = isRunning ? runSpeed : walkSpeed;
        Vector2 desiredVel = input * speed;

        if (!useCollisionFilter || input == Vector2.zero)
        {
            rb.velocity = desiredVel;
            return;
        }

        if (!WillCollide(input)) rb.velocity = desiredVel;
        else if (!WillCollide(new Vector2(input.x, 0))) rb.velocity = new Vector2(input.x, 0) * speed;
        else if (!WillCollide(new Vector2(0, input.y))) rb.velocity = new Vector2(0, input.y) * speed;
        else rb.velocity = Vector2.zero;
    }

    bool WillCollide(Vector2 dir)
    {
        int count = rb.Cast(dir.normalized, movementFilter, hits,
            (isRunning ? runSpeed : walkSpeed) * Time.fixedDeltaTime + collisionOffset);
        return count > 0;
    }

    // ---- Photon sync (adds animator params) ----
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(rb.position);
            stream.SendNext(rb.velocity);

            // animator params
            stream.SendNext(anim.GetFloat("Speed"));
            stream.SendNext(anim.GetFloat("MoveX"));
            stream.SendNext(anim.GetFloat("MoveY"));
        }
        else
        {
            netPos = (Vector2)stream.ReceiveNext();
            netVel = (Vector2)stream.ReceiveNext();
            netSpeed = (float)stream.ReceiveNext();
            netMoveX = (float)stream.ReceiveNext();
            netMoveY = (float)stream.ReceiveNext();
        }
    }
}
