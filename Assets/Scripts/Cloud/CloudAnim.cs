using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudAnim : MonoBehaviour
{
    private CloudManager _CM;
    private Animator _playerAnim;
    private PlayerManager _player;

    private void Start()
    {
        _CM = GetComponentInParent<CloudManager>();
        _player = PlayerManager.Instance;
        _playerAnim = PlayerManager.Instance.GetComponent<Animator>();
    }
    public void StateIdle() { _CM.CState = CloudState.IDLE; }
    public void AttackLightning()
    {
        _CM.gaugeLight -= _CM._CD.LightUseGauge;
        Instantiate<GameObject>(_CM._CD.LightPrefab, transform.position + Vector3.down * 0.5f, transform.rotation);
    }
    public void CloudTeleport()
    {
        _CM.transform.position = _CM.Player.transform.position + new Vector3(1, 2, 0);
        _CM.CState = CloudState.IDLE;
    }
    public void UnBoxing()
    {
        if (_CM.BoxStuff)
        {
            _CM.GetComponent<BoxCollider2D>().isTrigger = true;
            _CM.BoxStuff.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            if (_CM.BoxStuff != _player.gameObject) { _CM.BoxStuff.GetComponent<BoxCollider2D>().isTrigger = false; }
            _CM.BoxStuff.layer = _CM.StuffLayer; _CM.BoxStuff = null;
        }
    }

    public void PlayerAttack() { if(_player.MyRigidbody2D.velocity.x<1.5f) _playerAnim.SetTrigger("attack");  }
    public void PlayerAttackReset() { _playerAnim.ResetTrigger("attack"); }
}
