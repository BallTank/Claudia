using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{

    private SoundBankManager SBM;

    public GameObject SoundUI;

    private Slider BGMSlider;
    private GameObject BGMMute;
    private float BGMValue;

    private Slider SFXSlider;
    private GameObject SFXMute;
    private float SFXValue;



    void Start()
    {
        SBM = SoundBankManager.Instance;

        BGMSlider = SoundUI // Panel
                .transform.GetChild(0) // OptionWindow
                .GetChild(0).GetComponent<Slider>(); // BGM
        BGMMute = BGMSlider.GetComponentInChildren<Button>().transform.GetChild(0).gameObject;

        SFXSlider = SoundUI // Panel
                .transform.GetChild(0) // OptionWindow
                .GetChild(1).GetComponent<Slider>(); // SFX
        SFXMute = SFXSlider.GetComponentInChildren<Button>().transform.GetChild(0).gameObject;

        BGMSlider.value = SBM.BGMRange;
        SFXSlider.value = SBM.SFXRange;
    }


    void Update()
    {
        if (SoundUI.activeSelf)
        {
            SBM.BGMRange = BGMSlider.value;
            SBM.SFXRange = SFXSlider.value;

            if (BGMSlider.value == 0) { BGMMute.SetActive(true); }
            else { BGMMute.SetActive(false); }
            if (SFXSlider.value == 0) { SFXMute.SetActive(true); }
            else { SFXMute.SetActive(false); }

        }
    }
    public void BGMButton()
    {
        if (BGMSlider.value == 0)
        {
            BGMSlider.value = BGMValue;
        }
        else
        {
            BGMValue = BGMSlider.value;
            BGMSlider.value = 0;
        }
    }
    public void SFXButton()
    {
        if (SFXSlider.value == 0)
        {
            SFXSlider.value = SFXValue;
        }
        else
        {
            SFXValue = SFXSlider.value;
            SFXSlider.value = 0;
        }
    }

    public void XButton() { SoundUI.SetActive(false); GetComponent<BasicFunc>()._object = transform.Find("PauseUI").gameObject; }
    public void SoundButton() { SoundUI.SetActive(true); GetComponent<BasicFunc>()._object = SoundUI; }
}
