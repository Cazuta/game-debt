using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
  private float _mult = 1f;
  public float rotateSpeed = 10.0f, speed = 10.0f , zoomSpeed = 1000.0f;


  private void Update()
  {
    var horizontal = 0f;
    var vertical = 0f;

    if (Keyboard.current.wKey.isPressed)
      vertical = 1f;
    else if (Keyboard.current.sKey.isPressed)
      vertical = -1f;

    if (Keyboard.current.aKey.isPressed)
      horizontal = -1f;
    else if (Keyboard.current.dKey.isPressed)
      horizontal = 1f;

    var rotate = 0f;
    if (Keyboard.current.qKey.isPressed)
      rotate = -1f;
    else if (Keyboard.current.eKey.isPressed)
      rotate = 1f;
    _mult = (Keyboard.current.leftShiftKey.isPressed) ? 2f : 1f;

    transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime * rotate * _mult,Space.World);
    transform.Translate(new Vector3(horizontal,0,vertical) * Time.deltaTime * _mult * speed,Space.Self );
    transform.position += transform.up * zoomSpeed * Time.deltaTime * -Mouse.current.scroll.ReadValue().y;
    transform.position = new Vector3(
      transform.position.x,
      Mathf.Clamp(transform.position.y, -20f, 30f),
      transform.position.z);
  }
}
