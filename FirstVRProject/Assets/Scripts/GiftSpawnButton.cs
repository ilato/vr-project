using System.Collections;
using UnityEngine;
 
public class GiftSpawnButton : MonoBehaviour
{
    [Header("Interação")]
    public Camera playerCamera;
    public float interactionDistance = 3f;
 
    [Header("Botão")]
    public Transform cap;
    public float pressedY = -0.07f;
    public float releasedY = 0f;
 
    [Header("Spawn")]
    public GameObject[] presentPrefabs;
    public Transform spawnPoint;
 
    [Header("Física do presente")]
    public bool forcarPresetPegavel = true;
    public Vector3 colliderSize = new Vector3(0.7f, 0.7f, 0.7f);
    public Vector3 colliderCenter = Vector3.zero;
 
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
 
        SetCapY(releasedY);
    }
 
    // ✅ MÉTODO PÚBLICO — conecte este no GazeButton > Ao Ativar
    public void AtivarPorOlhar()
    {
        if (!emCooldown)
            StartCoroutine(PressRoutine());
    }
 
    bool EstaMirandoNesteObjeto()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            return hit.transform == transform || hit.transform.IsChildOf(transform);
        return false;
    }
 
    IEnumerator PressRoutine()
    {
        emCooldown = true;
        SetCapY(pressedY);
 
        if (audioSource != null && clickClip != null)
            audioSource.PlayOneShot(clickClip);
 
        SpawnRandomPresent();
 
        yield return new WaitForSeconds(cooldown);
 
        SetCapY(releasedY);
        emCooldown = false;
    }
 
    void SpawnRandomPresent()
    {
        if (spawnPoint == null) { Debug.LogWarning($"[{name}] SpawnPoint não atribuído."); return; }
 
        GameObject prefabEscolhido = EscolherPrefabValido();
        if (prefabEscolhido == null) { Debug.LogWarning($"[{name}] Nenhum prefab válido."); return; }
 
        GameObject presente = Instantiate(prefabEscolhido, spawnPoint.position, prefabEscolhido.transform.rotation);
 
        if (forcarPresetPegavel)
            PrepararComoPresentePegavel(presente);
    }
 
    GameObject EscolherPrefabValido()
    {
        if (presentPrefabs == null || presentPrefabs.Length == 0) return null;
        int tentativas = 0;
        while (tentativas < 20)
        {
            GameObject candidato = presentPrefabs[Random.Range(0, presentPrefabs.Length)];
            if (candidato != null) return candidato;
            tentativas++;
        }
        return null;
    }
 
    void PrepararComoPresentePegavel(GameObject presente)
    {
        presente.tag = "Present"; // ✅ tag correta pro SleighTrigger detectar
 
        MeshCollider[] meshColliders = presente.GetComponentsInChildren<MeshCollider>(true);
        foreach (MeshCollider mc in meshColliders) mc.enabled = false;
 
        BoxCollider box = presente.GetComponent<BoxCollider>();
        if (box == null) box = presente.AddComponent<BoxCollider>();
        box.isTrigger = false;
 
        Renderer[] renderers = presente.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            box.center = presente.transform.InverseTransformPoint(bounds.center);
            box.size = bounds.size;
        }
        else { box.center = Vector3.zero; box.size = new Vector3(0.7f, 0.7f, 0.7f); }
 
        Rigidbody rb = presente.GetComponent<Rigidbody>();
        if (rb == null) rb = presente.AddComponent<Rigidbody>();
        rb.mass = 1f; rb.drag = 0f; rb.angularDrag = 0.05f;
        rb.useGravity = true; rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }
 
    void SetCapY(float y)
    {
        if (cap == null) return;
        Vector3 pos = cap.localPosition;
        pos.y = y;
        cap.localPosition = pos;
    }
}