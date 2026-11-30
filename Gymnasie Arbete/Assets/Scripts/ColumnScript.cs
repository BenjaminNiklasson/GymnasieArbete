using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ColumnScript : MonoBehaviour
{
    [SerializeField] public bool filled { get; set; }

    private void OnTriggerEnter(Collider other)
    {
        other.GetComponent<FloatingScript>().EnterPillar(gameObject);
    }

    private void OnTriggerExit(Collider other)
    {
        other.GetComponent<FloatingScript>().ExitPillar();
    }
}