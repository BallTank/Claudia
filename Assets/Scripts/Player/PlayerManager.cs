using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public delegate void DeadEventHandler();        //죽음 핸들러다. delegate: 유동적인 함수라고 보면 된다. 자세한 사항은 여기 참조, https://itmining.tistory.com/43

public class PlayerManager : Character
{
    public event DeadEventHandler Dead;         //delegate 쓰는 곳이다.

    [Header("받는 데미지 양")]
    [SerializeField]
    private int damageTaken;

    [Header("리스폰 데미지 양")]
    [SerializeField]
    private int _respawnDamage;

    [Range(0, 10)]
    [Header("넉백 조절양")]
    [SerializeField]
    private float _knockBack;
    public float KnockBack { get { return _knockBack; } }

    [Header("무적시간")]
    [SerializeField]
    private float noHitTime;

    private static PlayerManager instance;            //플레이어 인스턴스, 다른 스크립트에서 편하게 끌어다  쓸 수 있다.
    public static PlayerManager Instance
    { get
        {
            if(instance == null) { instance = GameObject.FindObjectOfType<PlayerManager>(); }
            return instance;
        }
    }
    // 체력
    private GameObject _HP;
    private Animator[] _HPAnim;
    [HideInInspector]
    public int _maxHP;
    [HideInInspector]
    public int _currentHP;
    private int _currentUIHP;

    // KYH : 이동상태 제어
    public bool isMovable = true;
    public bool isGet = false;
    private PlayerSound PS;

    // KYH : 이펙트 생성
    public GameObject landFx;
    public GameObject moveFx;
    float _fxTime = 0;
    bool _isLandFx;

    // OJS : 이펙트 생성
    public GameObject RespawnFx;

    // KYH : 슬로우 (거미줄이 건드림)
    public float slowPow = 1;


    //땅 관련
    private Transform[] _groundPoints;
    public LayerMask groundLayer;
    public LayerMask MovableLayer;

    //점프 관련
    public float _jumpForce;
    public float _jumpDelay;

    private SpriteRenderer spriteRenderer;

    private bool immortal = false;      //무적

    public Rigidbody2D MyRigidbody2D { get; set; }

    public bool Jump { get; set; }
    public bool OnGround { get; set; }
    private CinemachineVirtualCamera _virtualCamera;
    private CinemachineBrain _brainCamera;

    public override bool IsDead                         //프로퍼티 : 죽었나
    {
        get
        {
            if (_currentHP <= 0) { OnDead(); }   //현재 체력이 0보다 작으면 OnDead() 함수 호출
            return _currentHP <= 0;              // 참 거짓을 0 기준으로 세운다.
        }
    }

    public bool IsFalling                               //프로퍼티 : 떨어지냐
    {
        get
        {
            return OnGround && MyRigidbody2D.velocity.y < 0;         // 참거짓을 OnGround 안했냐와 속력이 음수일 때로 판단한다.
        }
    }

    private Transform _startPos;    //시작 위치


    public override void Start()
    {
        base.Start();           //Character.cs에 있는 Start 함수 내용을 따온다, 오른쪽 보는지, 애니메이터 참조
        MyRigidbody2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        PS = GetComponent<PlayerSound>();
        _virtualCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Cinemachine.CinemachineVirtualCamera>();
        _brainCamera = Camera.main.GetComponent<CinemachineBrain>();
        // 발바닥 탐색
        _groundPoints = new Transform[transform.GetChild(0).childCount];
        for (int i = 0; i < _groundPoints.Length; i++) { _groundPoints[i] = transform.GetChild(0).GetChild(i); }
        // HP 세팅
        _HP = GameObject.Find("HP_Heart");
        _HPAnim = new Animator[_HP.transform.childCount];
        for (int i = 0; i < _HPAnim.Length; i++) { _HPAnim[i] = _HP.transform.GetChild(i).GetComponent<Animator>(); }
        _maxHP = _HP.transform.childCount;
        _currentHP = _maxHP;
        _currentUIHP = _currentHP;
    }
    private void Update()
    {
        // KYH : 움직일 수 있는 상태면 동작 입력 가능
        if (isMovable) { InputManager(); }
        else if (!isGet)
        {
            Move(0);
            if (!MyAnimator.GetCurrentAnimatorStateInfo(0).IsName("idle")) { MyAnimator.SetTrigger("idle"); }
        }

        else { Move(0); }

        // KYH : 추락시 밟기 판단
        if (MyRigidbody2D.velocity.y < 0) { StepAttack(); }

        // KYH : 테스트키  회복기, 순간이동기
        if (Input.GetKey(KeyCode.PageUp)) { _currentHP = _maxHP; }
        if (Input.GetKeyDown(KeyCode.Delete)) { _HP.transform.parent.gameObject.SetActive(_HP.transform.parent.gameObject.activeSelf ? false : true); }
        if (Input.GetKey(KeyCode.Alpha7)) { transform.parent.position =new Vector3(700,-40,0); }

        // KYH : HP 그리기
        DrawHP();
    }

    void FixedUpdate()
    {
        if (!TakingDamage && !IsDead)       //데미지 안받고 죽지 않았더라면
        {
            OnGround = IsGrounded();        //OnGround은 IsGrounded()로 대입

            float horizontal = Input.GetAxis("Horizontal");     

            // KYH : 움직일 수 있는 상태면 이동 입력 가능, 이펙트 생성
            if (isMovable) { Move(horizontal); Flip(horizontal); CreateFx(horizontal); }

            ManageAnimationLayers();

        }

        if (_jumpDelay > 0) { _jumpDelay -= Time.deltaTime; }
    }

    public void OnDead()
    {
        if (Dead != null)
        {
            Dead();
        }
    }

    void Respawn()      //리스폰이다. 트리거에 집어넣자
    {
        MyRigidbody2D.velocity = Vector2.zero;
        transform.position = _startPos.position;
    }

    void CreateFx(float horizontal)
    {
        // KYH : 착지 했을때
        if (OnGround)
        {
            if(!_isLandFx)
            {
                GameObject Fx_Land = Instantiate(landFx, _groundPoints[1].position, transform.rotation);
                Destroy(Fx_Land, 2.0f);
                _isLandFx = true;
            }
            // KYH : 이동할때
            if (horizontal != 0)
            {
                _fxTime += Time.deltaTime;

                if (_fxTime > 0.1f)
                {
                    // 0 = 오른쪽으로 갈때
                    // 2 = 왼쪽으로 갈때
                    int _childNum = horizontal > 0 ? 0 : 2;

                    GameObject Fx_Move = Instantiate(moveFx, _groundPoints[_childNum].position, transform.rotation, _groundPoints[_childNum]);
                    Destroy(Fx_Move, 1.0f); _fxTime = 0;
                }
            }
        }
        else { _isLandFx = false; }

    }
    void Move(float horizontal)
    {
        // 점프 처리인거같다.
        if (Jump && OnGround)
        {
            PS.JumpSound();
            MyRigidbody2D.velocity = new Vector2(MyRigidbody2D.velocity.x, 0);
            MyRigidbody2D.AddForce(new Vector2(0, _jumpForce), ForceMode2D.Impulse);
        }

        // 벽에 비비면 속도 주지 않음
        RaycastHit2D hitMovableUp = Physics2D.Raycast(_groundPoints[horizontal < 0 ? 0 : 2].position, Vector3.right, horizontal, groundLayer);
        RaycastHit2D hitMovableDown = Physics2D.Raycast(_groundPoints[horizontal < 0 ? 0 : 2].position + Vector3.up * 0.35f, Vector3.right, horizontal, groundLayer);

        //떨어질 때
        if (IsFalling) { MyAnimator.SetBool("land", true); }
        if (!Teleport)//&& OnGround || !OnGround)    
        {
            if (!hitMovableUp && !hitMovableDown) { MyRigidbody2D.velocity = new Vector2(horizontal * _moveSpeed * slowPow, MyRigidbody2D.velocity.y * slowPow); }
            else if (OnGround) { MyRigidbody2D.velocity = new Vector2(horizontal * _moveSpeed * slowPow, MyRigidbody2D.velocity.y * slowPow);  }
        }
        MyAnimator.SetFloat("speed", Mathf.Abs(horizontal));

        Push();
    }

    void StepAttack()
    {
        if (MyRigidbody2D.velocity.y < 0)
        {
            int layerMask = 1 << LayerMask.NameToLayer("Platform");

            for (int i = 0; i < 3; i++)
            {
                RaycastHit2D hit = Physics2D.Raycast(_groundPoints[i].position, Vector3.up, 1.0f, layerMask);
                if (hit && hit.transform.GetComponent<PlatypusManager>())
                {
                    hit.transform.GetComponent<PlatypusManager>().isStepped = true;
                    MyRigidbody2D.velocity = new Vector2(MyRigidbody2D.velocity.x, 0);
                    MyRigidbody2D.AddForce(new Vector2(0, hit.transform.GetComponent<PlatypusManager>().JumpForce), ForceMode2D.Impulse);
                }
                if (hit && hit.transform.GetComponent<FloatPlatform>()&& hit.transform.GetComponent<FloatPlatform>().jumpPlatform)
                {
                    hit.transform.GetComponent<FloatPlatform>().SoundEvent.Post(hit.transform.gameObject);
                    MyRigidbody2D.velocity = new Vector2(MyRigidbody2D.velocity.x, 0);
                    MyRigidbody2D.AddForce(new Vector2(0, hit.transform.GetComponent<FloatPlatform>().JumpForce), ForceMode2D.Impulse);
                }
            }

        }
    }
    private void InputManager()
    {
        //Debug.Log(Mathf.Abs(MyRigidbody2D.velocity.x)< 2);
        //if (Input.GetButton("Attack") && Mathf.Abs(MyRigidbody2D.velocity.x) < 2f)
        //{
        //    MyAnimator.SetTrigger("attack"); 
        //}
        // GetComponent<SpriteRenderer>().color = _jumpDelay <= 0 ? Color.red : Color.white;

        if (Input.GetButtonDown("Jump") && OnGround && _jumpDelay <= 0)
        {
            _jumpDelay = 0.1f;
            MyAnimator.SetTrigger("jump");
            Jump = true;
        }
        if (Input.GetAxis("Jump") == 0) { Jump = false; }
        if (Input.GetButtonDown("Down"))
        {
            RaycastHit2D hit = Physics2D.Raycast(_groundPoints[1].position, Vector3.up, 1.0f, groundLayer);
            {
                if (hit && hit.transform.GetComponent<PassdownPlatform>())
                {
                    hit.transform.GetComponent<PassdownPlatform>()._isDown = true;
                    return;
                }

            }
        }

        if (Input.GetButtonDown("Teleport"))
        {
            MyAnimator.SetTrigger("teleport");
        }
    }
    

    void Flip(float horizontal)
    {
        if ((horizontal < 0 && FacingRight) || ( 0 < horizontal && !FacingRight))
        {
            if (!Teleport)
            {
                ChangeDirection();
            }
        }
    }

    private bool IsGrounded()
    {
        foreach (Transform point in _groundPoints)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(point.position, 0.06f, groundLayer);   //콜라이더 동그라미가

            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].gameObject != gameObject)      // 플레이어가 아니면
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void ManageAnimationLayers()    //공중 애니메이션 관리, 캐릭터가 공중에 있으면 실행, 공중애니메이션레이어를 끈다
    {
        if (!OnGround) { MyAnimator.SetLayerWeight(1, 1); } //땅에 없다면, 레이어1번(공중 애니메이션)의 무게(weight)를 1로 만든다, 실행하겠다는 뜻
        else if (OnGround)// && MyAnimator.GetCurrentAnimatorStateInfo(1).IsTag("Default State"))                    //만약 땅에 있다면   주석 내용: 현재공중(1은 공중을 뜻함, 지상은 0)애니메이션 상태에서 태그가 Default State 인 것이면
        {
            Jump = false;   // 점프 프로퍼티가 거짓이면
            MyAnimator.SetLayerWeight(1, 0);    //공중애니메이션의 무게를 0으로 한다, 공중애니메이션레이어를 끈다
        }
    }

    public override void Death()
    {
        if (!immortal) _currentHP -= _respawnDamage;                                            //현재 체력에서 리스폰 데미지 깎는다.
        MyRigidbody2D.velocity = Vector2.zero;                                          //속도 0으로 만들기
        MyAnimator.SetTrigger("idle");                                                  //애니메이션 idle 파라미터 상태로 한다.
        transform.position = Vector2.Lerp(transform.position, _startPos.position,5f);   //현재 포지션에서 스타트 포지션으로 5만큼 부드럽게 이동한다. 
        // 리스폰 폭발 이펙트
        GameObject Fx_Respawn = Instantiate(RespawnFx, transform.GetChild(1).position+Vector3.zero, transform.rotation);    //먼지이펙트를 자식오브젝트 2번째 것에서 생성한다.
        Destroy(Fx_Respawn, 2.0f);  


        if (MyAnimator.GetCurrentAnimatorStateInfo(1).IsTag("Falling"))     //만약 현재 애니메이션이 떨어지는 거라면
        {
            MyAnimator.SetBool("land", false);      //랜드 파라미터 거짓으로 해 놓고
            MyAnimator.SetLayerWeight(1, 0);        //공중 애니메이션 무게를 0으로 한다, 공중애니메이션레이어를 끈다
            if (_currentHP <= 0)             //현재 체력이 다 떨어지면
            {
                MyAnimator.SetTrigger("die");       //아이들 파라미터 트리거를 실행한다.
                Invoke("GameOverfunc", 1);          //1초 뒤에 GameOverfunc 함수를 실행한다.
            }
        }
    }

    //public void Push()              //밀기
    //{
    //    if (MyRigidbody2D.velocity.x > 0.01f)       //속력이 0.01f보다 많으면
    //        MyAnimator.SetBool("Push", true);       //밀기 파라미터 참
    //    MyAnimator.SetFloat("speed", 0);            //스피트 플롯 파라미터 0으로 설정
    //    if (MyRigidbody2D.velocity.x == 0)          //만약 정지해 있다면
    //        MyAnimator.SetBool("Push", false);      //밀기 파라미터 거짓
    //}

    public void Push()
    {
        Vector2 Raypos = transform.position + Vector3.up * 0.3f;
        

        if (Mathf.Abs(MyRigidbody2D.velocity.x) > 0)
        {
            float sign = 0;
            if (MyRigidbody2D.velocity.x > 0.01f) { Raypos += Vector2.right * 0.6f; sign = 1; }
            else if (MyRigidbody2D.velocity.x < -0.01f) { Raypos += Vector2.left * 0.6f; sign = -1; }

            RaycastHit2D hit = Physics2D.Raycast(Raypos, Vector3.right * sign, 0.1f, MovableLayer);

            if (hit) { MyAnimator.SetBool("Push", true); }
            else { MyAnimator.SetBool("Push", false); }
            
        }
        else { MyAnimator.SetBool("Push", false); }
    }

    private IEnumerator IndicateImmortal()          //무적 코루틱
    {
        while (immortal)                            //무적일 때
        {
            spriteRenderer.enabled = false;         //캐릭터 스프라이트 안보이게

            yield return new WaitForSeconds(.1f);   //0.1초 기다리고

            spriteRenderer.enabled = true;          //캐릭터 스프라이트 보이게

            yield return new WaitForSeconds(.1f);   //0.1초 기다리고
        }
    }
    public override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);

        if (other.tag == "DeadZone")     //데드존에 닿으면
        {
            _startPos = other.transform.GetChild(0).GetComponent<Transform>();  //스타트 포지션은 플레이어의 첫번째 자식오프젝트의 위치로 대입한다.
            // Invoke("Death", 1);                                                 //데스 함수 1초 뒤에 실행한다.

            Respawn();
        }
    }

    public override void OnCollisionEnter2D(Collision2D other)
    {
        base.OnCollisionEnter2D(other);

        if (other.gameObject.tag.Equals("MoveGround"))                    // 물레방아에 있다면
        {
            if (other.transform.position.y < transform.position.y)              // 플레이어가 더 위에있으면
            {
                this.transform.parent = other.transform;                            //물레방아 오브젝트를 부모오브젝트로 삼는다
                MyAnimator.SetLayerWeight(1, 0);                                    //공중 애니메이션 끄기
                _brainCamera.m_UpdateMethod = CinemachineBrain.UpdateMethod.SmartUpdate;
            }

        }
    }

    public override void OnCollisionStay2D(Collision2D other)
    {
        base.OnCollisionStay2D(other);
        //if (other.transform.tag == "Movable" && OnGround) { Push(); }

        if (other.gameObject.tag.Equals("MoveGround"))
        {
            if (other.transform.position.y < transform.position.y)              // 플레이어가 더 위에있으면
            {
                this.transform.parent = other.transform;
                _brainCamera.m_UpdateMethod = CinemachineBrain.UpdateMethod.SmartUpdate;
            }
        }
    }

    public override void OnCollisionExit2D(Collision2D other)
    {
        base.OnCollisionExit2D(other);
        if (other.gameObject.tag.Equals("MoveGround"))
        {
            this.transform.parent = null;           //물레방아를 부모오브젝트로 쓰지 않는다.
            _brainCamera.m_UpdateMethod = CinemachineBrain.UpdateMethod.FixedUpdate;
        }
    }

    public override IEnumerator TakeDamage()        //맞는 코루틴
    {
        if (isMovable && !immortal)            //무적상태가 아니라면
        {
            _currentHP -= damageTaken;       //현재 체력에서 데미지만큼 깎는다

            if (!IsDead)                            //안죽었더라면
            {
                MyAnimator.SetLayerWeight(1, 0);            //공중 애니메이션 끄고
                MyAnimator.SetTrigger("damage");            //데미지 트리거 발동
                immortal = true;                            //무적값 참으로 바꾸기

                StartCoroutine(IndicateImmortal());         //무적 코루틴 실행
                yield return new WaitForSeconds(noHitTime); //noHitTime 만큼 무적시간 발동

                immortal = false;                           //무적값 거짓, 무적 끄기
            }
            else                                    //죽었다면
            {
                MyAnimator.SetLayerWeight(1, 0);        //공중애니메이션 끄고
                MyAnimator.SetTrigger("die");           //idle 트리거 켜고
                Invoke("GameOverfunc", 1);              //게임오버함수 1초 뒤에 실행
            }

        }
    }

    private void DrawHP()
    {
        if (_currentHP != _currentUIHP)
        {
            for (int i = 0; i < _HPAnim.Length; i++) { _HPAnim[i].SetBool("OnHP", _currentHP >= i + 1); }
            _currentUIHP = _currentHP;
        }
    }

    void GameOverfunc()         //게임오버함수
    {
        GameOver.gameOver = true;   //참값으로 바꾸기
        if (GameProgress.Instance) { GameProgress.Instance.ResetAwake(); }
    }
}
