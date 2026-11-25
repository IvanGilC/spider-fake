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
        CinemachineVirtualCamera virtualCamera = GetComponent<CinemachineVirtualCamera>();
        if (virtualCamera == null)
        {
            Debug.LogWarning("[CameraController] No se encontró CinemachineVirtualCamera en este objeto.");
            return;
        }

        transposer = virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
        multiChannelPerlin = virtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();

        if (transposer == null)
        {
            Debug.LogWarning("[CameraController] Falta CinemachineFramingTransposer en la cámara virtual.");
        }

        if (multiChannelPerlin == null)
        {
            Debug.LogWarning("[CameraController] Falta CinemachineBasicMultiChannelPerlin en la cámara virtual.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void changeLookCamera(float y)
    {
        if (transposer == null)
        {
            return;
        }

        transposer.m_TrackedObjectOffset.y = y;
    }

    public void restartOffset()
    {
        if (transposer == null)
        {
            return;
        }

        transposer.m_TrackedObjectOffset.y = 0;
    }

    public void menosVision()
    {
        if (transposer == null)
        {
            return;
        }

        transposer.m_CameraDistance = 8;
    }

    public void balanceoCamera()
    {
        if (transposer == null)
        {
            return;
        }

        transposer.m_CameraDistance = 8;
    }

    public void restartVision()
    {
        if (transposer == null)
        {
            return;
        }

        transposer.m_CameraDistance = 10;
    }

    public void caidaCamera()
    {
        if (multiChannelPerlin == null)
        {
            return;
        }

        multiChannelPerlin.m_AmplitudeGain = 1;
        multiChannelPerlin.m_FrequencyGain = 1;
    }

    public void restartShake()
    {
        if (multiChannelPerlin == null)
        {
            return;
        }

        multiChannelPerlin.m_AmplitudeGain = 0;
    }
}
