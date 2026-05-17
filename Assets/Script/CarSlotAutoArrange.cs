using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.NetworkInformation;
// using Unity.PlasticSCM.Editor.WebApi;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Video;

public class CarSlotAutoArrange : MonoBehaviour
{
    public float rayDis = 8;
    public bool isBlocked = true;
    public float movespeed = 10f;
    private float dis = 4.7f;

    private Vector3? currnetTarget; // nullable vector3 value

    // Update is called once per frame
    void Update()
    {
        // Ray ray = new Ray(transform.position , transform.forward);
        // RaycastHit hit;

        // // UnityEngine.Debug.DrawRay(ray.origin, ray.direction * rayDis, Color.red);
        // if(Physics.Raycast(ray, out hit, rayDis))
        // {
        //     isBlocked = hit.collider.CompareTag("car");
        //     Nextpos = hit.collider.CompareTag("pos");
        // }       
        // else
        // {
        //     isBlocked = false;
        //     transform.position = 
        // } 

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Debug line to see the ray in the Scene view
        UnityEngine.Debug.DrawRay(ray.origin, ray.direction * rayDis, Color.red);
        if(currnetTarget == null)
        {
            if (Physics.Raycast(ray, out hit, rayDis))
            {
                // Check if what we hit is a car
                isBlocked = hit.collider.CompareTag("car");

                // If it's a spot ("pos") AND no car is blocking us, move to it
                if (!isBlocked && hit.collider.CompareTag("Respawn"))
                {
                    // Smoothly move toward the spot position
                    // var targetPosition = transform.position + transform.forward * dis;

                    // Vector3 targetPos = hit.collider.transform.position;
                    // Vector3 targetPos = transform.position += Vector3.forward * dis;
                    currnetTarget = transform.position + (transform.forward * dis);
                    
                    // transform.position = Vector3.MoveTowards(transform.position, targetPos, movespeed * Time.deltaTime);
                }
            }
            
        }
        if(currnetTarget != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, currnetTarget.Value, movespeed * Time.deltaTime);

            if(Vector3.Distance(transform.position , currnetTarget.Value) < 0.01f)
            {
                transform.position = currnetTarget.Value;
                currnetTarget = null;
            }
        }
        else
        {
            isBlocked = false;
        }
    }

}
