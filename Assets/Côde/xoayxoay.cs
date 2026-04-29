using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
public class xoayxoay : MonoBehaviour
{
    [Range(1f, 200f)]
    [SerializeField] 
    private float speed = 100f;

    void Update()
    {
        transform.localRotation = Quaternion.Euler(90f, Time.time * speed, 0);
    }
}
