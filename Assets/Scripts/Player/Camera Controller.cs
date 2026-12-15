using System.Collections;
using UnityEngine;
using Unity.Cinemachine;
using System;

public class CameraController : MonoBehaviour
{
    [SerializeField] ParticleSystem speedupParticleSystem;
    [SerializeField]  float minFOV = 20f;
    [SerializeField] float maxFOV = 120f;
    [SerializeField] float zoomDuraition = 1f;
    [SerializeField] float zoomSpeedModifer = 5f;
    Camera gameCamera;

    void Awake()
    {
        gameCamera = GetComponent<Camera>();
    }
    public void ChangeCameraFov(float speedAmount)
    {
        StopAllCoroutines();
        StartCoroutine(ChangeFORVRoutine(speedAmount));

        if (speedAmount > 0 && speedupParticleSystem != null)
        {
           speedupParticleSystem.Play();
        }
    }
    IEnumerator ChangeFORVRoutine(float speedAmount)
    {
        float startFOV = gameCamera.fieldOfView;
        float targetFOV = Mathf.Clamp(startFOV + speedAmount * zoomSpeedModifer, minFOV, maxFOV);
        
        float elapsedTime = 0f;

        while (elapsedTime < zoomDuraition)
        {
            float t = elapsedTime / zoomDuraition;
            elapsedTime += Time.deltaTime;
            gameCamera.fieldOfView = Mathf.Lerp(startFOV, targetFOV, t);
            yield return null;
        }

        gameCamera.fieldOfView = targetFOV;
       
    }
}
