using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CloudState
{
    IDLE = 0,   // IDLE
    FIND,
    MOVE,
    TELEPORT,
    LIGHT,
    RAIN,
    BOX
}
public enum CloudSkill
{
    LIGHT = 0,
    RAIN,
    BOX
}

public class CloudManager : MonoBehaviour
{
    public CloudData _CD;
    private LayerMask CloudLayer;

    public CloudState CState = 0;
    public CloudSkill CSkill = 0;
    
    public bool[] getSkill = new bool[3];


    [Range(0, 100)] public float gaugeLight = 100;
    [Range(0, 100)] public float gaugeRain = 100;
    [Range(0, 100)] public float gaugeBox = 100;

    [HideInInspector] public GameObject Player;

    [HideInInspector]
    public GameProgress GP;

    private float _rainTime;
    private Camera cam;
    private Vector3 MousePos;
    private SpriteRenderer _renderer;
    private Animator _anim;

    [HideInInspector]
    public GameObject BoxStuff;
    [HideInInspector]
    public int StuffLayer;
    private bool _flip = true; // true = R
    private bool _startBox = false; // void Start처럼 사용

    private void Start()
    {
        if (GameObject.Find("GameProgress")) { GP = GameObject.Find("GameProgress").GetComponent<GameProgress>(); getSkill = GP.SkillProgress; }
        Player = PlayerManager.Instance.gameObject;
        cam = Camera.main;
        _renderer = GetComponentInChildren<SpriteRenderer>();
        _anim = GetComponentInChildren<Animator>();
        CloudLayer = gameObject.layer;
        gameObject.layer = 0;
    }

    private void FixedUpdate()
    {
        _rainTime += Time.deltaTime;

        gaugeLight += Time.deltaTime * _CD.chargeSpeed;
        if (CState == CloudState.RAIN) { gaugeRain -= Time.deltaTime * _CD.RainUseGauge; }
        else { gaugeRain += Time.deltaTime * _CD.chargeSpeed; }
        if (CState == CloudState.BOX) { gaugeBox -= Time.deltaTime * _CD.BoxUseGauge; }
        else { gaugeBox += Time.deltaTime * _CD.chargeSpeed; }

        if (gaugeLight > 100) { gaugeLight = 100; }
        else if (gaugeLight < 0) { gaugeLight = 0; }

        if (gaugeBox > 100) { gaugeBox = 100; }
        else if (gaugeBox < 0) { gaugeBox = 0; }

        if (gaugeRain > 100) { gaugeRain = 100; }
        else if (gaugeRain < 0) { gaugeRain = 0; }

    }
    private void Update()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);
        switch (CState)
        {
            case CloudState.IDLE: StateIDLE(); break;
            case CloudState.FIND: StateFind(); break;
            case CloudState.MOVE: StateMOVE(); break;
            case CloudState.TELEPORT: StateTELEPORT(); break;
            case CloudState.LIGHT: StateLIGHT(); break;
            case CloudState.RAIN: StateSwtichRAIN(); break;
            case CloudState.BOX: StateSwtichBOX(); break;
        }
        DrawAnim();
        SkillShort();
    }
    void StateIDLE()
    {
        // 공격 입력 가능
        UsebleSkill();
        // 이동 입력 가능
        UsebleMove();
        // 텔레포트 입력 가능
        UsebleTeleport();
        // 마우스로 천천히 이동
        SlowlyMove();
        // 플레이어 탐색
        if (Vector2.Distance(Player.transform.position, transform.position) >= _CD.findDiatance) { CState = CloudState.FIND; }
        UnBoxing();
    }
    void StateFind()
    {
        // 공격 입력 가능
        UsebleSkill();
        // 이동 입력 가능
        UsebleMove();
        // 텔레포트 입력 가능
        UsebleTeleport();
        // 마우스로 천천히 이동
        SlowlyMove();
        // 플레이어 탐색
        if (Vector2.Distance(Player.transform.position, transform.position) < _CD.findDiatance) { CState = CloudState.IDLE; }

    }
    void StateMOVE()
    {
        // 공격 입력 가능
        UsebleSkill();
        // 텔레포트 입력 가능
        UsebleTeleport();

        // 이동계산 
        if (Input.GetMouseButton(0)) { MousePos = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z)); }
        Vector3 moveDir = MousePos - transform.position;

        
        // 밀기 가능
        PushFunc(moveDir);

        // 플립
        if (_flip) { if (moveDir.x < 0) { _flip = false; } }
        else { if (moveDir.x > 0) { _flip = true; } }

        // 이동
        transform.position += Time.deltaTime * moveDir * _CD.moveSpeed;

        // 어느정도 도착하면 IDLE
        if (Vector3.Distance(moveDir, Vector3.zero) < 0.5f) { CState = CloudState.IDLE; }
    }
    void StateTELEPORT()
    {
        // 애니메이션으로 이동, 매니저에서 할 필요 없다
    }
    void StateLIGHT()
    {
        // 애니메이션으로 IDLE, 매니저에서 할 필요 없다
        // 애니메이션으로 번개발사, 매니저에서 할 필요 없다.

        // 이동
        SkillMove(transform.position);

    }
    void StateRAIN()
    {
        // 우클릭 떼면 IDLE 게이지를 전부 소모해도
        if (Input.GetMouseButtonUp(1) || gaugeRain <= 0) { CState = CloudState.IDLE; }

        // 이동
        SkillMove(transform.position);

        // X범위 내 랜덤 출력
        if (_rainTime > _CD.RainFrequency)
        {
            _rainTime = 0;
            Instantiate<GameObject>(_CD.RainPrefab, new Vector3(transform.position.x + Random.Range(-1.0f, 1.0f), transform.position.y, transform.position.z), transform.rotation);
        }
    }
    void StateSwtichRAIN()
    {
        // 우클릭 떼면 IDLE 게이지를 전부 소모해도
        if (Input.GetMouseButtonDown(1) || gaugeRain <= 0) { CState = CloudState.IDLE; }

        // 이동
        SkillMove(transform.position);

        // X범위 내 랜덤 출력
        if (_rainTime > _CD.RainFrequency)
        {
            _rainTime = 0;
            Instantiate<GameObject>(_CD.RainPrefab, new Vector3(transform.position.x + Random.Range(-1.0f, 1.0f), transform.position.y, transform.position.z), transform.rotation);
        }
    }
    void UnBoxing()
    {
        gameObject.layer = 0;
        GetComponent<BoxCollider2D>().isTrigger = true;
        if (BoxStuff)
        {
            BoxStuff.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            if (BoxStuff != Player) { BoxStuff.GetComponent<BoxCollider2D>().isTrigger = false; }
            BoxStuff.layer = StuffLayer; BoxStuff = null;
        }
    }
    void StateBOX()
    {
        // 텔레포트 입력 가능
        UsebleTeleport();

        // 우클릭 떼거나 IDLE 게이지를 전부 소모하면
        if (Input.GetMouseButtonUp(1) || !Input.GetMouseButton(1) || gaugeBox <= 0) { CState = CloudState.IDLE; }


        if (!BoxStuff)
        {
            // 플레이어 태우기 가능
            GetComponent<BoxCollider2D>().isTrigger = false;

            // 이동
            // 이동계산 
            if (Input.GetMouseButton(0)) { MousePos = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z)); }
            Vector3 moveDir = MousePos - transform.position;
            
            // 플립
            if (_flip) { if (moveDir.x < 0) { _flip = false; } }
            else { if (moveDir.x > 0) { _flip = true; } }

            // 이동
            transform.position += Time.deltaTime * moveDir * _CD.moveSpeed;

            // 오브젝트 태우기
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position + Vector3.up * 1.2f, 1f);

            for (int i = 0; i < colliders.Length; i++)
            {
                for(int j=0; j<_CD.BoxingTag.Length;j++)
                {
                    if (colliders[i].gameObject.tag == _CD.BoxingTag[j])
                    {
                        BoxStuff = colliders[i].gameObject;

                        // 물건 초기설정
                        // 물건이 플레이어일때
                        if (BoxStuff.tag == "Player") { StuffLayer = BoxStuff.layer; }
                        // 물건이 오브젝트일때
                        else
                        {
                            StuffLayer = BoxStuff.layer;
                            BoxStuff.layer = 0;
                            BoxStuff.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                            BoxStuff.GetComponent<BoxCollider2D>().isTrigger = true;
                            GetComponent<BoxCollider2D>().isTrigger = true;
                        }
                        return;
                    }
                }
            } 
        }
        else
        {
            if(BoxStuff.tag=="Player")
            {
                gameObject.layer = CloudLayer;
                // 점프하면 해제
                if (Input.GetMouseButtonUp(1)|| !Input.GetMouseButton(1))
                {
                    CState = CloudState.TELEPORT;
                    GetComponent<BoxCollider2D>().isTrigger = true;
                }
            }
            // 플레이어가 아닌 물건
            else
            {
                // 이동
                SkillMove(BoxStuff.transform.position);
                BoxStuff.transform.position = transform.position + Vector3.up * 1.5f;
            }
        }


    }

    void StateSwtichBOX()
    {
        // 텔레포트 입력 가능
        UsebleTeleport();

        // 우클릭 다시 누르거나 IDLE 게이지를 전부 소모하면 스킬 해제
        if (Input.GetMouseButtonDown(1) || gaugeBox <= 0) { CState = CloudState.IDLE; }


        if (!BoxStuff)
        {
            // 플레이어 태우기 가능
            GetComponent<BoxCollider2D>().isTrigger = false;

            // 이동
            // 이동계산 
            if (Input.GetMouseButton(0)) { MousePos = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z)); }
            Vector3 moveDir = MousePos - transform.position;

            // 플립
            if (_flip) { if (moveDir.x < 0) { _flip = false; } }
            else { if (moveDir.x > 0) { _flip = true; } }

            // 이동
            transform.position += Time.deltaTime * moveDir * _CD.moveSpeed;

            // 오브젝트 태우기
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position + Vector3.up * 1.2f, 1f);

            GameObject _nearTemp = null;
            float _nearDistance = 5;
            Vector2 TargetPos = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z));

            // 범위내에 들어온 오브젝트 중에
            for (int i = 0; i < colliders.Length; i++)
            {
                // 태그와 적합한 오브젝트를 찾는다
                for (int j = 0; j < _CD.BoxingTag.Length; j++)
                {
                    // 찾았다면 가까운지 판단
                    if (colliders[i].gameObject.tag == _CD.BoxingTag[j])
                    {
                        // 가까우면 near변수 갱신
                        if (_nearDistance > Vector2.Distance(TargetPos, colliders[i].transform.position))
                        {
                            _nearTemp = colliders[i].gameObject;
                            _nearDistance = Vector2.Distance(TargetPos, colliders[i].transform.position);
                        }
                    }

                }
            }

            // 다 돌았을때 near가 있으면 담기
            if (_nearTemp != null)
            {
                BoxStuff = _nearTemp;

                // 물건 초기설정
                // 물건이 플레이어일때
                if (BoxStuff.tag == "Player") { StuffLayer = BoxStuff.layer; }
                // 물건이 오브젝트일때
                else
                {
                    StuffLayer = BoxStuff.layer;
                    BoxStuff.layer = 0;
                    BoxStuff.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                    BoxStuff.GetComponent<BoxCollider2D>().isTrigger = true;
                    GetComponent<BoxCollider2D>().isTrigger = true;
                }
                return;
            }
        }
        else
        {
            if (BoxStuff.tag == "Player")
            {
                gameObject.layer = CloudLayer;
                // 마우스를 누르면 해제
                if (Input.GetMouseButtonDown(1))
                {
                    CState = CloudState.TELEPORT;
                    GetComponent<BoxCollider2D>().isTrigger = true;
                }
                // 멀어지면 이동해도 해제
                if (Input.GetMouseButtonDown(0) && Vector2.Distance(transform.position, BoxStuff.transform.position) > 3)
                {
                    CState = CloudState.TELEPORT;
                    GetComponent<BoxCollider2D>().isTrigger = true;
                }
            }
            // 플레이어가 아닌 물건
            else
            {
                // 이동
                SkillMove(BoxStuff.transform.position);
                BoxStuff.transform.position = transform.position + Vector3.up * 1.5f;
            }
        }



    }

    // 스킬상태의 제한적인 이동
    void SkillMove(Vector3 startpos)
    {
        // 이동 : 계산
        if (Input.GetMouseButton(0)) { MousePos = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z)); }
        Vector3 moveDir = MousePos - transform.position;

        // 이동 : 목적지 레이
        RaycastHit2D hit = Physics2D.Raycast(startpos, moveDir, Vector3.Distance(transform.position, MousePos), _CD.CantPassLayer);

        // 이동 : 목적지 수정
        if (hit) { moveDir = (Vector3)hit.point - transform.position; }

        // 이동 : 플립
        if (_flip) { if (moveDir.x < 0) { _flip = false; } }
        else { if (moveDir.x > 0) { _flip = true; } }

        // 이동
        transform.position += Time.deltaTime * moveDir * _CD.moveSpeed;

        // 이동 : 어느정도 도착하면 멈춤
        if (Vector3.Distance(moveDir, Vector3.zero) < 0.5f) { moveDir = Vector3.zero; }
    }

    void UsebleMove()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CState = CloudState.MOVE;
        }
    }
    void UsebleSkill()
    {

        if (Input.GetMouseButtonDown(1))
        {
            _rainTime = 0;
            //CState = (CloudState) System.Enum.Parse(typeof(CloudState),CSkill.ToString());

            switch (CSkill)
            {
                case CloudSkill.LIGHT: if (gaugeLight >= _CD.LightUseGauge && getSkill[(int)CloudSkill.LIGHT]) { CState = CloudState.LIGHT; } break;
                case CloudSkill.RAIN: if (gaugeRain >= 5 && getSkill[(int)CloudSkill.RAIN]) { CState = CloudState.RAIN; } break;
                case CloudSkill.BOX: if (gaugeBox >= 10 && getSkill[(int)CloudSkill.BOX]) { CState = CloudState.BOX; } break;
            }
        }
    }

    void UsebleTeleport()
    {
        if (Input.GetButtonDown("Teleport"))
        {
            CState = CloudState.TELEPORT;
        }
    }

    void PushFunc(Vector3 moveDir)
    {
        // 탐색레이
        // int layerMask = 1 << LayerMask.NameToLayer("Movable")  LayerMask.NameToLayer("CloudMovable");
        //RaycastHit2D hit = Physics2D.Raycast(transform.position, moveDir, 1, layerMask);

        // 밀기
        //if (hit) { hit.transform.position += moveDir * Time.deltaTime; }

    }

    void SlowlyMove()
    {

        MousePos = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z));
        Vector3 moveDir = (MousePos - transform.position).normalized;

        if (Vector3.Distance(transform.position, MousePos) > 1f)
        {
            // 이동
            transform.position += Time.deltaTime * moveDir * _CD.slowSpeed;
        }

        // 플립
        if (_flip) { if (moveDir.x < 0) { _flip = false; } }
        else { if (moveDir.x > 0) { _flip = true; } }

    }

    void DrawAnim()
    {
        _renderer.flipX = !_flip;
        _anim.SetInteger("CState", (int)CState);
    }


    void SkillShort()
    {
        // 구름 스킬 단축키
        if (Input.GetKey(KeyCode.Alpha1)) { CSkill = CloudSkill.LIGHT; }
        if (Input.GetKey(KeyCode.Alpha2)) { CSkill = CloudSkill.RAIN; }
        if (Input.GetKey(KeyCode.Alpha3)) { CSkill = CloudSkill.BOX; }
    }

}
