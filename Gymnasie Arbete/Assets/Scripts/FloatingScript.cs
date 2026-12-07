using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

enum ObjState
{
    floating, 
    falling, 
    grabbed
}

public class FloatingScript : MonoBehaviour
{
    [SerializeField] float floatHeight = 1f;
    Vector3 floatPos; 
    XRGrabInteractable interactable;
    [SerializeField] GameObject pillar = null;
    Rigidbody rb;
    [SerializeField] ObjState objState = ObjState.falling;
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
        if (objState == ObjState.floating)
        {
            floatPos = new Vector3(pillar.transform.position.x, pillar.transform.position.y + floatHeight, pillar.transform.position.z);
            pillarScript.filled = true;
        }
    }

    private void Update()
    {
        if (objState != ObjState.floating && pillar != null && !pillarScript.filled)
        {
            objState = ObjState.floating;
            floatPos = new Vector3(pillar.transform.position.x, pillar.transform.position.y + floatHeight, pillar.transform.position.z);
            pillarScript.filled = true;
        }
    }

    private void FixedUpdate()
    {
        if (objState == ObjState.floating)
        {
            transform.Rotate(new Vector3(0, 1));
            rb.linearVelocity = Vector3.zero;

            transform.position = floatPos;
        }
    }

    public void EnterPillar(GameObject _pillar)
    {
        if (objState == ObjState.falling || objState == ObjState.grabbed)
        {
            pillar = _pillar;
            pillarScript = pillar.GetComponent<ColumnScript>();
        }
    }

    public void ExitPillar()
    {
        pillar = null;
        pillarScript = null;
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        objState = ObjState.grabbed;
        if (objState == ObjState.floating)
        {
            pillarScript.filled = false;
        }
    }

    void OnDropped(SelectExitEventArgs args)
    {
        objState = ObjState.falling;

        //Return to pillar, maybe?

        //Add that it can fall into floating!!!
    }
}
