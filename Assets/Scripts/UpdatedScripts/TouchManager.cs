using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class TouchManager : MonoBehaviour // this is for each item in the game
{
    [SerializeField] PrefabMover prefabMover;
    [SerializeField] ItemProperty itemProperty;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10f)); // Adjust Z if necessary
       
            RaycastHit2D hit = Physics2D.Raycast(touchPosition, Vector2.zero);
            if (prefabMover.locked)
            {
                touchPosition.z = -1;
                if (touch.phase == TouchPhase.Began)
                {
                    if (hit.collider != null && hit.transform == transform)
                    {
                        itemProperty.PressingOnObject(touchPosition, gameObject);
                        Debug.Log($"Object {hit.collider.gameObject} detected!");
                    }
                }
                else if (touch.phase == TouchPhase.Moved && prefabMover.isDragging)
                {
                   
                }
                else if (touch.phase == TouchPhase.Ended)
                {
                   
                }
            }
            else
            {
                touchPosition.z = 0; // Ensure Z is zero for 2D
                if (touch.phase == TouchPhase.Began)
                {
                    prefabMover.TryStartDragging(hit);
                }
                else if (touch.phase == TouchPhase.Moved && prefabMover.isDragging)
                {
                    prefabMover.MoveObject(touchPosition);
                }
                else if (touch.phase == TouchPhase.Ended)
                {
                    prefabMover.StopDragging();
                }
            }
        }
        else if (Input.GetMouseButtonDown(0)) // Left mouse button
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero); // Cast a ray from the input position

            if (prefabMover.locked)
            {
                mousePosition.z = -1; 
                if (hit.collider != null && hit.transform == transform)
                {
                    itemProperty.PressingOnObject(mousePosition, gameObject);
                    Debug.Log($"Object {hit.collider.gameObject} detected!");
                }
            }
            else
            {
                mousePosition.z = 0; // Ensure Z is zero for 2D
                prefabMover.TryStartDragging(hit);
            }
        }
        else if (Input.GetMouseButton(0) && prefabMover.isDragging)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));

            if (prefabMover.locked)
            {
                mousePosition.z = -1; 
            }
            else
            {
                mousePosition.z = 0;
                prefabMover.MoveObject(mousePosition);
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            if (prefabMover.locked)
            {
            }
            else
            {
                prefabMover.StopDragging();
            }
        }
    }
}
