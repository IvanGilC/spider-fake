using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    private CinemachineFramingTransposer transposer;
    CinemachineBasicMultiChannelPerlin multiChannelPerlin;
    // Start is called before the first frame update
    void Start()
    {
        transposer = GetComponent<CinemachineVirtualCamera>().GetCinemachineComponent<CinemachineFramingTransposer>();
        multiChannelPerlin = GetComponent<CinemachineVirtualCamera>().GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void changeLookCamera(float y)
    {
        transposer.m_TrackedObjectOffset.y = y;
    }

    public void restartOffset()
    {
        transposer.m_TrackedObjectOffset.y = 0;
    }

    public void menosVision()
    {
        transposer.m_CameraDistance = 8;
    }

    public void balanceoCamera()
    {
        transposer.m_CameraDistance = 8;
    }

    public void restartVision()
    {
        transposer.m_CameraDistance = 10;
    }

    public void caidaCamera()
    {
        multiChannelPerlin.m_AmplitudeGain = 1;
        multiChannelPerlin.m_FrequencyGain = 1;
    }

    public void restartShake()
    {
        multiChannelPerlin.m_AmplitudeGain = 0;
    }
}
