using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CarAttack : MonoBehaviour
{
  [NonSerialized] public int _health = 100;
  public float radius = 70f;
  public GameObject bullet;
  private Coroutine _coroutine = null;

  private void Update()
  {
    DetectCollision();
  }

  private void DetectCollision()
  {
    var hitColliders = Physics.OverlapSphere(transform.position, radius);

    if (hitColliders.Length == 0 && _coroutine != null)
    {
      StopCoroutine(_coroutine);
      _coroutine = null;
      if (gameObject.CompareTag("Enemy"))
        GetComponent<NavMeshAgent>().SetDestination(transform.position);
    }

    foreach (var e in hitColliders)
    {
      if ((gameObject.CompareTag("Player") && e.gameObject.CompareTag("Enemy")) ||
          (gameObject.CompareTag("Enemy") && e.gameObject.CompareTag("Player")))
      {
        if (gameObject.CompareTag("Enemy"))
          GetComponent<NavMeshAgent>().SetDestination(e.transform.position);

        if (_coroutine == null)
          _coroutine = StartCoroutine(StartAttack(e));
      }
    }
  }

  IEnumerator StartAttack(Collider enemyPos)
  {
    var obj = Instantiate(bullet, transform.GetChild(1).position, Quaternion.identity);
    obj.GetComponent<BulletController>().position = enemyPos.transform.position;
    yield return new WaitForSeconds(2f);
    StopCoroutine(_coroutine);
    _coroutine = null;
  }
}