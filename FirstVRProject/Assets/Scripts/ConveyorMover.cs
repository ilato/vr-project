using UnityEngine;

public class ConveyorMover : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidadeEsteira = 3f;
    public Vector3 direcao = Vector3.forward;

    [Header("Detecção")]
    public BoxCollider areaDeteccao;

    private ConveyorController controller;

    void Start()
    {
        controller = GetComponent<ConveyorController>();

        if (areaDeteccao == null)
        {
            Debug.LogWarning($"[{name}] Area de deteccao nao foi atribuida no ConveyorMover.");
        }
    }

    void FixedUpdate()
    {
        if (controller == null)
        {
            Debug.LogWarning($"[{name}] ConveyorController nao encontrado.");
            return;
        }

        if (!controller.ligada)
            return;

        if (areaDeteccao == null)
            return;

        Vector3 escalaReal = areaDeteccao.transform.lossyScale;
        escalaReal = new Vector3(
            Mathf.Abs(escalaReal.x),
            Mathf.Abs(escalaReal.y),
            Mathf.Abs(escalaReal.z)
        );

        Vector3 centroMundo = areaDeteccao.transform.TransformPoint(areaDeteccao.center);
        Vector3 meiaExtensao = Vector3.Scale(areaDeteccao.size, escalaReal) * 0.5f;

        Collider[] colliders = Physics.OverlapBox(
            centroMundo,
            meiaExtensao,
            areaDeteccao.transform.rotation,
            Physics.AllLayers,
            QueryTriggerInteraction.Ignore
        );

        bool encontrouRigidbody = false;

        foreach (Collider col in colliders)
        {
            if (col.gameObject == gameObject)
                continue;

            Rigidbody rb = col.attachedRigidbody;

            if (rb != null && !rb.isKinematic)
            {
                encontrouRigidbody = true;

                Debug.Log($"[{name}] Detectou: {col.name}");

                Vector3 direcaoMundo = transform.TransformDirection(direcao).normalized;

                rb.velocity = new Vector3(
                    direcaoMundo.x * velocidadeEsteira,
                    rb.velocity.y,
                    direcaoMundo.z * velocidadeEsteira
                );

                rb.angularVelocity = Vector3.zero;
            }
        }

        if (!encontrouRigidbody)
        {
            Debug.Log($"[{name}] Nenhum Rigidbody detectado na AreaDeteccao.");
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (areaDeteccao == null) return;

        Gizmos.color = Color.green;
        Matrix4x4 matrizAntiga = Gizmos.matrix;
        Gizmos.matrix = areaDeteccao.transform.localToWorldMatrix;
        Gizmos.DrawWireCube(areaDeteccao.center, areaDeteccao.size);
        Gizmos.matrix = matrizAntiga;
    }
#endif
}