using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoatManager : MonoBehaviour
{
    public float BoatSpeed;

    public GameObject CrushFx;
    public GameObject[] fxWaterDrops;

    private bool _isCrushFx;

    private Transform DropPos;


    public float FxFrequency;
    private float _fxTime;

    private float BoatPow = 0;

    private Animator _fxBooster;

    private CameraLookAt _CM;
    private WatermillManager _WM;

    void Start()
    {
        _CM = GameObject.Find("CameraLook").GetComponent<CameraLookAt>();
        _WM = GetComponent<WatermillManager>();
        _fxBooster = transform.GetChild(0).GetChild(0).GetComponent<Animator>();
        DropPos = transform.GetChild(0).GetChild(1);
    }


    void Update()
    {


        // 신호가 있다면
        if (Mathf.Abs(_WM.wheelPow) > 0)
        {
            // 이펙트
            _fxTime += Time.deltaTime;
            if (_fxTime > FxFrequency)
            {
                Instantiate(fxWaterDrops[Random.Range(0, 2)]
                    , Vector2.right * Random.Range(-1.5f, 1.5f) + (Vector2)DropPos.position
                    , transform.rotation); _fxTime = 0;
            }

            _fxBooster.SetBool("On", true);

            // 보트 충돌
            int layerMask = 1 << LayerMask.NameToLayer("Platform");
            RaycastHit2D hit = Physics2D.Raycast(transform.position + Vector3.right * 2.4f, Vector2.right * Mathf.Abs(_WM.wheelPow), 0.1f, layerMask);
            if (hit)
            {
                _WM.wheelPow = 0; _WM.soundTime = 0;  _CM.CState = CameraState.Horizon;
                if (!_isCrushFx) { Instantiate(CrushFx, hit.point, transform.rotation);_CM.timer = 0.25f; _isCrushFx = true; }
            }
            else
            {
                _isCrushFx = false;
                // 플레이어 탑승하지 않았다면 파워0
                if (!transform.GetComponentInChildren<PlayerManager>()) { _WM.wheelPow = 0; }
                BoatPow = Mathf.Abs(_WM.wheelPow);
                transform.position += Vector3.right * BoatPow * Time.deltaTime * BoatSpeed;
            }
        }
        else { _fxBooster.SetBool("On", false); }
    }
}
