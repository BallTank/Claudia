using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundBankManager : MonoBehaviour
{
    public static SoundBankManager Instance;

    [Range(0f, 100f)]
    public float SFXRange = 100;
    public AK.Wwise.RTPC SFX;

    [Range(0f, 100f)]
    public float BGMRange = 100;
    public AK.Wwise.RTPC BGM;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        SFX.SetGlobalValue(SFXRange);
        BGM.SetGlobalValue(BGMRange);
    }
}
