using UnityEngine;
using System;
using UnityEngine.Rendering;
public class PlayerController : MonoBehaviour
{
    private float playerSpeed = 15.0f;
    private float rotationSpeed = 90;
    private float horizontalInput;
    private float verticalInput;
    private float xRange = 17.5f;
    private float zRangeTop = 16.0f;
    private float zRangeBottom;
    public GameObject projectilePrefab;
    KeyCode shootKey = KeyCode.Space;
    
    void Update()
    {
        if (transform.position.z >= zRangeTop)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeTop);
        }
        else if (transform.position.z <= zRangeBottom)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeBottom);
        }
        // transform.position = new Vector3(Mathf.Clamp(transform.position.x, -xRange, xRange), transform.position.y, transform.position.z);
        // transform.position = new Vector3(transform.position.x < xRange ? -xRange : transform.position.x, transform.position.y, 0);#
        if (transform.position.x  < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        } 
        else if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }
        if (Input.GetKeyDown(shootKey))
        {
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }

        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * playerSpeed);
        transform.Translate(Vector3.forward * verticalInput * Time.deltaTime * playerSpeed);
    }
}
