using System;
using Unity.VisualScripting;
using UnityEngine;

public class pipe_script : MonoBehaviour
{
    [Header("0부터 상하좌우순서")]
    [SerializeField] private int[] way;
    [SerializeField] private Transform Exitpos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int returninputway()
    {
        return way[0];
    }

    public int returnoutputway()
    {
        return way[1];
    }

    public Transform returnexitpos()
    {
        return Exitpos;
    }
}
