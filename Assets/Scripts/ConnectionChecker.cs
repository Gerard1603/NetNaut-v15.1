using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class ConnectionChecker : MonoBehaviour
{

    public ObjectiveScriptable objective;

    public List<ObjectiveScriptable.Requirements> CompiledRequirements;

    public List<ObjectiveScriptable.Requirements> CreatedForms;

    public List<ObjectiveScriptable.Requirements> EliminatedObjectiveList;

    public List<ObjectiveScriptable.Requirements> EliminatedCreatedList;

    bool isCorrect;

    public event Action OnDeclareWin;
    public event Action OnDeclareFail;

    public void Start()
    {
 
    }
    public void SetNewObjective(ObjectiveScriptable objectiveScriptable)
    {
        objective = objectiveScriptable;
    }
    public void CheckTheConnections(List<GameObject> objectsinField)
    {
        StartCoroutine(CheckConnections(objectsinField));
    }
    IEnumerator CheckConnections(List<GameObject> objectsinField)
    {
        CompiledRequirements.Clear();
        CreatedForms.Clear();
        EliminatedCreatedList.Clear();
        EliminatedObjectiveList.Clear();
        yield return GatherObjectiveGoalNumbers();
        yield return GatherFieldData(objectsinField);
        yield return CompareAndEliminate();
       
    }

    IEnumerator GatherFieldData(List<GameObject> objectsinField)
    {
        foreach (GameObject _item in objectsinField)
        {
            ItemProperty property = _item.GetComponent<ItemProperty>();
            List<ObjectiveScriptable.ConnectedTo> createdConnections = new List<ObjectiveScriptable.ConnectedTo>();


            ConnectionInfo conInfo = new ConnectionInfo();
            foreach (ItemID connection in property.IdConnectedTo)
            {
                if (connection == ItemID.Desktop) conInfo.desktopConnectedTo++;
                if (connection == ItemID.Laptop) conInfo.laptopConnectedTo++;
                if (connection == ItemID.Servers) conInfo.serverConnectedTo++;
                if (connection == ItemID.Routers) conInfo.routerconnectedTo++;
                if (connection == ItemID.Phones) conInfo.phoneconnectedTo++;
            }
            ObjectiveScriptable.ConnectedTo deskTopConnction = new ObjectiveScriptable.ConnectedTo()
            {
                targetconnections = ItemID.Desktop,
                amount = conInfo.desktopConnectedTo
            };
            if (conInfo.desktopConnectedTo > 0) createdConnections.Add(deskTopConnction);

            ObjectiveScriptable.ConnectedTo laptopConnection = new ObjectiveScriptable.ConnectedTo()
            {
                targetconnections = ItemID.Laptop,
                amount = conInfo.laptopConnectedTo
            };
            if (conInfo.laptopConnectedTo > 0) createdConnections.Add(laptopConnection);

            ObjectiveScriptable.ConnectedTo serverConnection = new ObjectiveScriptable.ConnectedTo()
            {
                targetconnections = ItemID.Servers,
                amount = conInfo.serverConnectedTo
            };
            if (conInfo.serverConnectedTo > 0) createdConnections.Add(serverConnection);

            ObjectiveScriptable.ConnectedTo routerConnection = new ObjectiveScriptable.ConnectedTo()
            {
                targetconnections = ItemID.Routers,
                amount = conInfo.routerconnectedTo
            };
            if (conInfo.routerconnectedTo > 0) createdConnections.Add(routerConnection);

            ObjectiveScriptable.ConnectedTo phoneConnection = new ObjectiveScriptable.ConnectedTo()
            {
                targetconnections = ItemID.Phones,
                amount = conInfo.phoneconnectedTo
            };
            if (conInfo.phoneconnectedTo > 0) createdConnections.Add(phoneConnection);

            //Modify
            ObjectiveScriptable.ConnectedTo WifiConnection = new ObjectiveScriptable.ConnectedTo()
            {
                targetconnections = ItemID.Wifi,
                amount = conInfo.WifiConnectedTo
            };
            if (conInfo.WifiConnectedTo > 0) createdConnections.Add(WifiConnection);

            ObjectiveScriptable.Requirements createdRequirements = new ObjectiveScriptable.Requirements()
            {
                item = property.GetItemID(),
                connections = createdConnections
            };
            CreatedForms.Add(createdRequirements);
            yield return null;
        }
        EliminatedCreatedList = CreatedForms;
    }
    IEnumerator GatherObjectiveGoalNumbers()
    {
        foreach (ObjectiveScriptable.Requirements required in objective.requirement)
        {
            CompiledRequirements.Add(required);
            yield return null;
            
        }
    }
    IEnumerator CompareAndEliminate()
    {
        int prerequisite = CompiledRequirements.Count;
        int score = 0;
        EliminatedObjectiveList = CompiledRequirements;

        foreach (ObjectiveScriptable.Requirements requirements in CompiledRequirements)
        {
            foreach (ObjectiveScriptable.Requirements haves in CreatedForms)
            {
                if (CheckIfAllConnectionsMatches(haves, requirements))
                {
                    CompiledRequirements.Remove(haves);
                    score++;
                    break;
                }
                yield return null;
            }
        }
        if (score == prerequisite)
        {
            OnDeclareWin?.Invoke();
        }
        else
        {
            OnDeclareFail?.Invoke();
            Debug.Log($"Try again! {score} out of {prerequisite}");
        }

    }

    bool CheckIfAllConnectionsMatches(ObjectiveScriptable.Requirements have, ObjectiveScriptable.Requirements requirements)
    {
       
        if (have.item == requirements.item)
        {
            int prerequisite = requirements.connections.Count;
            int score = 0;
            for (int x = 0; x < requirements.connections.Count; x++)
            {
                for(int y = 0; y < have.connections.Count; y++)
                {
                    Debug.Log($"Target connection is requirement is {requirements.connections[x].targetconnections} have {have.connections[y].targetconnections}");
                    Debug.Log($"Amounr requirement is {requirements.connections[x].amount} have {have.connections[y].amount}");
                    if (requirements.connections[x].targetconnections == have.connections[y].targetconnections &&
                        requirements.connections[x].amount == have.connections[y].amount)
                    {
                        score++;
                        have.connections.RemoveAt(y);
                        break;
                    }

                }
            }
            if (score == prerequisite)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
        
    }
  
}



