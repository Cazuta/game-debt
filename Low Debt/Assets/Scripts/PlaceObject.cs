using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlaceObject : MonoBehaviour
{
  public LayerMask layer;
  public float rotateSpeed = 60f;

  private void Update()
  {
    PositionObject(); 

    if (Mouse.current.leftButton.wasPressedThisFrame)
    {
      gameObject.GetComponent<AutoCarCreate>().enabled = true;
      Destroy(gameObject.GetComponent<PlaceObject>()); 
    }

    if (Keyboard.current.leftAltKey.isPressed)
    {
      transform.Rotate(Vector3.up * Time.deltaTime * rotateSpeed); 
    }
  }

  private void PositionObject()
  {
    var mousePosition = Mouse.current.position.ReadValue();
    var ray = Camera.main.ScreenPointToRay(mousePosition);
    RaycastHit hit;
    if (Physics.Raycast(ray, out hit, 1000f, layer)) 
    {
      transform.position = hit.point; 
    }
  }
}