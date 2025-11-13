using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class SelectController : MonoBehaviour
{
  public GameObject cube;
  public LayerMask layer, layerMask;
  public List<GameObject> players;

  private Camera _camera;
  private GameObject _cubeSelection;
  private bool isCubeCreated = false;
  private RaycastHit _hit;

  private void Awake()
  {
    _camera = Camera.main;
  }

  private void Update()
  {
    if (Mouse.current.rightButton.isPressed && players.Count > 0)
    {
      var mousePosition = Mouse.current.position.ReadValue();
      var ray = _camera.ScreenPointToRay(mousePosition);

      if (Physics.Raycast(ray, out RaycastHit agentTarget, 1000f, layer))
      {
        foreach (var e in players)
        {
          if (e != null)
            e.GetComponent<NavMeshAgent>().SetDestination(agentTarget.point);
        }
      }
    }

    if (Mouse.current.leftButton.wasPressedThisFrame && !isCubeCreated)
    {
      foreach (var e in players.ToArray()) 
      {
        if (e != null)
          e.transform.GetChild(0).gameObject.SetActive(false);
      }

      players.Clear();
      var mousePosition = Mouse.current.position.ReadValue();
      var ray = _camera.ScreenPointToRay(mousePosition);

      if (Physics.Raycast(ray, out _hit, 1000f, layer))
      {
        _cubeSelection = Instantiate(cube, new Vector3(_hit.point.x, 1, _hit.point.z), Quaternion.identity);
        isCubeCreated = true;
        Debug.Log("Cube created: " + _cubeSelection.name);
      }
    }

    if (isCubeCreated && _cubeSelection != null)
    {
      var mousePosition = Mouse.current.position.ReadValue();
      var ray = _camera.ScreenPointToRay(mousePosition);

      if (Physics.Raycast(ray, out RaycastHit hitDrag, 1000f, layer))
      {
        var xScale = hitDrag.point.x - _hit.point.x;
        var zScale = _hit.point.z - hitDrag.point.z;
        if (xScale < 0.0f && zScale < 0.0f)
          _cubeSelection.transform.localRotation = Quaternion.Euler(new Vector3(0, 180, 0));
        else if (xScale < 0.0f)
          _cubeSelection.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, 180));
        else if (zScale < 0.0f)
          _cubeSelection.transform.localRotation = Quaternion.Euler(new Vector3(180, 0, 0));
        else
          _cubeSelection.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, 0));

        _cubeSelection.transform.localScale = new Vector3(Mathf.Abs(xScale), 1, Mathf.Abs(zScale));
      }
    }

    if (Mouse.current.leftButton.wasReleasedThisFrame && _cubeSelection != null)
    {
      RaycastHit[] hits = Physics.BoxCastAll(
        _cubeSelection.transform.position,
        _cubeSelection.transform.localScale,
        Vector3.up,
        Quaternion.identity,
        0,
        layerMask
      );

      foreach (var e in hits)
      {
        if (e.collider.CompareTag("Enemy"))
          continue;

        players.Add(e.transform.gameObject);
        e.transform.GetChild(0).gameObject.SetActive(true);
      }

      Debug.Log("Cube to destroy: " + _cubeSelection.name);
      Destroy(_cubeSelection);
      _cubeSelection = null;
      isCubeCreated = false;
      Debug.Log("Cube destroyed: " + _cubeSelection);
    }
  }
}
