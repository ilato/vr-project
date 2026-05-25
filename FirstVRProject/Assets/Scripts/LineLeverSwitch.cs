using System.Collections;
using UnityEngine;
 
public class LineLeverSwitch : MonoBehaviour
{
    [Header("Interação")]
    public Camera playerCamera;
    public float interactionDistance = 3f;
 
    [Header("Alavanca")]
    public Transform arm;
    public float onX = 15f;
    public float offX = -15f;
    public float neutralX = 0f;
 
    [Header("Linha")]
    public bool linhaLigada = true;
    public ConveyorController[] conveyors;
 
    [Header("Cooldown")]
    public float cooldown = 5f;
 
    [Header("Áudio")]
    public AudioSource audioSource;
    public AudioClip clickClip;
 
    private bool emCooldown = false;
 
    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
        AplicarEstadoLinha();
        SetArmX(neutralX);
    }
 
    // ✅ MÉTODO PÚBLICO — conecte este no GazeButton > Ao Ativar
    public void AtivarPorOlhar()
    {
        if (!emCooldown)
            StartCoroutine(ToggleRoutine());
    }
 
    bool EstaMirandoNesteObjeto()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            return hit.transform == transform || hit.transform.IsChildOf(transform);
        return false;
    }
 
    IEnumerator ToggleRoutine()
    {
        emCooldown = true;
        linhaLigada = !linhaLigada;
        AplicarEstadoLinha();
 
        if (linhaLigada) SetArmX(onX);
        else SetArmX(offX);
 
        if (audioSource != null && clickClip != null)
            audioSource.PlayOneShot(clickClip);
 
        yield return new WaitForSeconds(cooldown);
        SetArmX(neutralX);
        emCooldown = false;
    }
 
    void AplicarEstadoLinha()
    {
        if (conveyors == null) return;
        foreach (ConveyorController conveyor in conveyors)
            if (conveyor != null) conveyor.SetLigada(linhaLigada);
    }
 
    void SetArmX(float x)
    {
        if (arm == null) return;
        Vector3 rot = arm.localEulerAngles;
        rot.x = x;
        arm.localEulerAngles = rot;
    }
}