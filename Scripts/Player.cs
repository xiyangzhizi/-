using Unity.VisualScripting;
using UnityEngine;

public class Player : KitchenObjectHolder
{
    public static Player Instance { get; private set; }
    private float speed = 7f;
    private Animator anim;
    private GameInput gameInput;
    private BaseCounter selectedCounter;
    private bool isWalking;

    [SerializeField] private LayerMask counterLayerMask;

    private void Awake()
    {
        Instance = this;
        gameInput = GetComponent<GameInput>();

        anim = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        if (gameInput == null)
        {
            gameInput = GetComponent<GameInput>();
        }

        gameInput.OnInteractAction += GameInput_OnInteractAction;
        gameInput.OnOperateAction += GameInput_OnOperateAction;
    }

    private void OnDisable()
    {
        //取消订阅，避免组件被反复启用后一次输入触发多次
        if (gameInput != null)
        {
            gameInput.OnInteractAction -= GameInput_OnInteractAction;
            gameInput.OnOperateAction -= GameInput_OnOperateAction;
        }
    }

    private void Update()
    {
        HandleInteraction();
    }

    private void FixedUpdate()
    {
        HnadleMovement();
    }

    private void GameInput_OnInteractAction(object sender, System.EventArgs e)//交互（放/拿食材）
    {
        selectedCounter?.Interact(this);
    }

    private void GameInput_OnOperateAction(object sender, System.EventArgs e)
    {
        selectedCounter?.InteractOperate(this);
    }

    private void HnadleMovement()
    {
        Vector3 moveDirection = gameInput.GetMovementDirectionNormalized();
        transform.position += moveDirection * speed * Time.deltaTime;

        isWalking = moveDirection != Vector3.zero;
        anim.SetBool("IsWalking", isWalking);

        if (isWalking)
        {
            //朝“移动方向”转身，而不是把世界坐标 position 当成方向
            float rotateSpeed = 15f;
            float t = 1f - Mathf.Exp(-rotateSpeed * Time.deltaTime);
            transform.forward = Vector3.Slerp(transform.forward, moveDirection, t);
        }
    }

    private void HandleInteraction()
    {
        bool isCollison = Physics.Raycast(transform.position, transform.forward, out RaycastHit hitInfo, 2f, counterLayerMask);
        if (isCollison)
        {
            if (hitInfo.transform.TryGetComponent<BaseCounter>(out BaseCounter counter))
            {
                SetSelectedCounter(counter);
            }
            else
            {
                SetSelectedCounter(null);
            }
        }
        else
        {
            SetSelectedCounter(null);
        }
    }

    public void SetSelectedCounter(BaseCounter counter)//射线检测目标高亮
    {
        if (counter != selectedCounter)
        {
            selectedCounter?.CancelSelect();
            counter?.SelectCounter();
            this.selectedCounter = counter;
        }
    }
}
