using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoRotation : MonoBehaviour
{
    public Transform enemy; // Przypisz przeciwnika w Inspectorze
    public Vector3 offset = new Vector3(0, 0.5f, 0); // Dostosuj wysokoœæ paska

    void Update()
    {
        transform.position = enemy.position + offset; // Pasek pod¹¿a za przeciwnikiem
        transform.rotation = Quaternion.identity; // Sta³a orientacja
    }
}
