using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class FloatingScript : MonoBehaviour
{
    [SerializeField] float floatHeight = 1f;
    Vector3 floatPos; 
    XRGrabInteractable interactable;
    [SerializeField] GameObject pillar = null;
    Rigidbody rb;
    [SerializeField] bool floating;
    ColumnScript pillarScript;

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        interactable = gameObject.GetComponent<XRGrabInteractable>();
        interactable.selectEntered.AddListener(OnGrabbed);
        interactable.selectExited.AddListener(OnDropped);
        if (pillar != null)
        {
            pillarScript = pillar.GetComponent<ColumnScript>();
        }
    }

    private void FixedUpdate()
    {
        if (floating)
        {
            transform.Rotate(new Vector3(0, 1));
            rb.linearVelocity = Vector3.zero;

            transform.position = floatPos;
        }
    }

    public void EnterPillar(GameObject _pillar)
    {
        pillar = _pillar;
        pillarScript = pillar.GetComponent<ColumnScript>();
    }

    public void ExitPillar()
    {
        pillar = null;
        pillarScript = null;
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        if (floating)
        {
            floating = false;
            pillarScript.filled = false;
        }
    }

    void OnDropped(SelectExitEventArgs args)
    {
        Debug.Log("dropped");
        if(pillar != null && !pillarScript.filled)
        {
            floating = true;
            floatPos = new Vector3(pillar.transform.position.x, pillar.transform.position.y + floatHeight, pillar.transform.position.z);
            pillarScript.filled = true;
        }
        else
        {
            //Return to pillar, maybe?

            //Add that it can fall into floating!!!
        }
    }
}
