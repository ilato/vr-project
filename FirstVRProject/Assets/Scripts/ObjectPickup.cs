using UnityEngine;

public class ObjectPickup : MonoBehaviour
{
    public float distanciaMaxima = 5f;
    public Transform pontoSegurar;

    private GameObject objetoSegurado;
    private Rigidbody rbObjeto;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (objetoSegurado == null)
                Pegar();
            else
                Soltar();
        }
    }

    void Pegar()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, distanciaMaxima))
        {
            if (!hit.collider.CompareTag("Interactable"))
                return;

            Rigidbody rbEncontrado = hit.collider.attachedRigidbody;

            if (rbEncontrado == null)
                rbEncontrado = hit.collider.GetComponentInParent<Rigidbody>();

            if (rbEncontrado == null)
            {
                Debug.LogWarning($"[{hit.collider.name}] Não foi encontrado Rigidbody para pickup.");
                return;
            }

            rbObjeto = rbEncontrado;
            objetoSegurado = rbObjeto.gameObject;

            // Primeiro zera movimento
            rbObjeto.velocity = Vector3.zero;
            rbObjeto.angularVelocity = Vector3.zero;
            rbObjeto.useGravity = false;

            // Depois torna kinematic
            rbObjeto.isKinematic = true;

            // Só então prende no ponto da mão
            objetoSegurado.transform.SetParent(pontoSegurar);
            objetoSegurado.transform.localPosition = Vector3.zero;
            objetoSegurado.transform.localRotation = Quaternion.identity;
        }
    }

    void Soltar()
    {
        if (objetoSegurado == null)
            return;

        objetoSegurado.transform.SetParent(null);

        if (rbObjeto != null)
        {
            rbObjeto.isKinematic = false;
            rbObjeto.useGravity = true;
        }

        objetoSegurado = null;
        rbObjeto = null;
    }
}