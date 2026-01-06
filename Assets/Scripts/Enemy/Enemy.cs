using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static List<Enemy> AllEnemies = new List<Enemy>();

    public float weight = 5f;
    public float pullSpeed = 8f;
    private Transform target;
    private bool beingPulled = false;

    private void OnEnable() => AllEnemies.Add(this);
    private void OnDisable() => AllEnemies.Remove(this);

    public void StartBeingPulled(Transform t)
    {
        target = t;
        beingPulled = true;
    }

    public void StopBeingPulled()
    {
        beingPulled = false;
        target = null;
    }

    private void Update()
    {
        if (beingPulled && target != null)
        {
            Vector3 dir = (target.position - transform.position);
            dir.z = 0; // 2.5D
            transform.position += dir.normalized * pullSpeed * Time.deltaTime;
        }
    }
}
