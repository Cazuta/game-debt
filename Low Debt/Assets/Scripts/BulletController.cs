using System;
using UnityEngine;

public class BulletController : MonoBehaviour
{
  [NonSerialized]
  public Vector3 position;
  public float speed = 30f;
  public int damage = 20;

  private void Update()
  {
    float step = speed * Time.deltaTime;
    transform.position = Vector3.MoveTowards(transform.position, position, step);
    if (transform.position == position)
      Destroy(gameObject);
  }

  private void OnTriggerEnter(Collider other)
  {
    if (other.CompareTag("Enemy") || other.CompareTag("Player"))
    {
      var attack = other.GetComponent<CarAttack>();
      if (attack != null) 
        attack._health -= damage;

      var healthBar = other.transform.GetChild(0)?.transform; 
      if (healthBar != null)
      {
        healthBar.localScale = new Vector3(
          healthBar.localScale.x - 0.3f,
          healthBar.localScale.y,
          healthBar.localScale.z
        );
      }

      if (attack != null && attack._health <= 0)
        Destroy(other.gameObject);
    }
  }
}