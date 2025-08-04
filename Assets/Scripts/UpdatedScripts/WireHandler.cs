using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WireHandler : MonoBehaviour
{
    public AudioSource audiowire;
    private Vector3 offset;
    [SerializeField] GameObject wireprefab;
    [SerializeField] GameObject lineObject;
    [SerializeField] LineRenderer lineRenderer;
    [SerializeField] Vector3 WireStart;
    [SerializeField] Vector3 WireEnd;

    bool draggingWire;
    public GameObject _referenceObject;
    public List<GameObject> wires;

    private void Start()
    {
        lineObject.SetActive(false);
    }

    private void Update()
    {
        if (!draggingWire) return;
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10f)); // Adjust Z if necessary
            if (touch.phase == TouchPhase.Moved)
            {
                WireEnd = touchPosition;
                lineRenderer.SetPosition(0, WireStart);
                lineRenderer.SetPosition(1, WireEnd);
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                RaycastHit2D hit = Physics2D.Raycast(touchPosition, Vector2.zero);
                if (hit.collider != null)
                {
                    if (!_referenceObject) return;
                    if (hit.transform.gameObject == _referenceObject) return;
                    ItemProperty property = _referenceObject.GetComponent<ItemProperty>();
                    if (property.IsConnectedAlready(hit.transform.gameObject)) return;
                    ItemProperty otherProperty = hit.collider.transform.gameObject.GetComponent<ItemProperty>();
                    if (property.connections < property.connectionPorts.Count && otherProperty.connections < otherProperty.connectionPorts.Count)
                    {
                        audiowire.Play();
                        GameObject newWire = Instantiate(wireprefab, transform.position, Quaternion.identity);
                        LineRenderer newLine = newWire.GetComponent<LineRenderer>();
                        newLine.SetPosition(0, property.connectionPorts[property.connections].position);
                        newLine.SetPosition(1, otherProperty.connectionPorts[otherProperty.connections].position);
                        property.connections++;
                        otherProperty.connections++;
                        property.connectedTo.Add(otherProperty.GetGameObject());
                        property.IdConnectedTo.Add(otherProperty.GetItemID());
                        otherProperty.IdConnectedTo.Add(property.GetItemID());
                        wires.Add(newWire);
                    }
                    else
                    {
                        Debug.Log("Too much Connections");
                    }

                    // Debug.Log($"CONNECTED WITH{hit.collider.gameObject}");

                }
                lineObject.SetActive(false);
            }
        }
        else if (Input.GetMouseButton(0))
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));
            mousePosition.z = -1;
            WireEnd = mousePosition;
            lineRenderer.SetPosition(0, WireStart);
            lineRenderer.SetPosition(1, WireEnd);
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
            if (hit.collider != null)
            {
                if (hit.transform.gameObject == _referenceObject) return;
                ItemProperty property = _referenceObject.GetComponent<ItemProperty>();
                if (property.IsConnectedAlready(hit.transform.gameObject))
                {
                    lineObject.SetActive(false);
                    return;
                }
                ItemProperty otherProperty = hit.collider.transform.gameObject.GetComponent<ItemProperty>();
                if (property.connections < property.connectionPorts.Count && otherProperty.connections < otherProperty.connectionPorts.Count)
                {
                    GameObject newWire = Instantiate(wireprefab, transform.position, Quaternion.identity);
                    LineRenderer newLine = newWire.GetComponent<LineRenderer>();
                    newLine.SetPosition(0, property.connectionPorts[property.connections].position);
                    newLine.SetPosition(1, otherProperty.connectionPorts[otherProperty.connections].position);
                    property.connections++;
                    otherProperty.connections++;
                    property.connectedTo.Add(otherProperty.GetGameObject());
                    property.IdConnectedTo.Add(otherProperty.GetItemID());
                    otherProperty.IdConnectedTo.Add(property.GetItemID());
                    wires.Add(newWire);
                }
                else
                {
                    Debug.Log("Too much Connections");
                }
               // Debug.Log($"CONNECTED WITH{hit.collider.gameObject}");
            }
            lineObject.SetActive(false);
        }

    }

    public void StartDragging(Vector3 inputPosition , GameObject referenceObject)
    {
        lineObject.SetActive(true);
        draggingWire = true;
        inputPosition.z = -1;
        WireStart = inputPosition;
        _referenceObject = referenceObject;
    }
    public void ClearWire()
    {
        _referenceObject = null;
        foreach (GameObject wire in wires)
        {
            Destroy(wire);
        }
        wires.Clear();
        
    }
}
