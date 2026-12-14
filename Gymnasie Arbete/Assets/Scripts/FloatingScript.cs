using Unity.VisualScripting;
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

    private void FixedUpdate()
    {
        if (objState == ObjState.floating)
        {
            //transform.Rotate(new Vector3(0,1));
            transform.eulerAngles = new Vector3(0,transform.eulerAngles.y +1);
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            transform.position = floatPos;
        }
    }

    public void EnterPillar(GameObject _pillar)
    {
        if (objState != ObjState.floating)
        {
            pillar = _pillar;
            pillarScript = pillar.GetComponent<ColumnScript>();
            if(objState != ObjState.grabbed && pillarScript.filled == false)
            {
                objState = ObjState.floating;
                transform.rotation = new Quaternion(0, 0, 0, 0);
                floatPos = new Vector3(pillar.transform.position.x, pillar.transform.position.y + floatHeight, pillar.transform.position.z);
                pillarScript.filled = true;
            }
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
        if (pillarScript != null)
        {
            pillarScript.filled = false;
        }
    }

    void OnDropped(SelectExitEventArgs args)
    {
        objState = ObjState.falling;

        if (pillar != null && pillarScript.filled == false)
        {
            objState = ObjState.floating;
            transform.rotation = new Quaternion(0, 0, 0, 0);
            floatPos = new Vector3(pillar.transform.position.x, pillar.transform.position.y + floatHeight, pillar.transform.position.z);
            pillarScript.filled = true;
        }

        //Return to pillar, maybe?

        //Add that it can fall into floating!!!
    }
}
