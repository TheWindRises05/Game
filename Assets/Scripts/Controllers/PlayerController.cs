using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] private float moveSpeed = 5f;

    // 用于存储输入方向
    private Vector2 moveInput;

    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // 获取 WASD 输入
        float horizontal = Input.GetAxisRaw("Horizontal");  // A/D 或 左/右箭头
        float vertical = Input.GetAxisRaw("Vertical");      // W/S 或 上/下箭头
        moveInput = new Vector2(horizontal, vertical).normalized;
    }

    // FixedUpdate 用于物理计算
    void FixedUpdate()
    {
        // 使用 Rigidbody2D 移动
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }
}
