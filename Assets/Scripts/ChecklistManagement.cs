using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChecklistManagement : MonoBehaviour
{
    public GameObject panel;
    public GameObject togglePrefab;

    private List<Toggle> toggles = new List<Toggle>();
    private string[] objectives = { "Spot the fire", "Find fire extinguisher", "Pull off pin", "Go back to the fire scene", "Aim the nozzle", "Squeeze the handle", "Sweep the nozzle" };

    // Start is called before the first frame update
    void Start()
    {
        foreach(string objectiveText in objectives)
        {
            CreateChecklistItem(objectiveText);
        } 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CreateChecklistItem(string objectiveText)
    {
        GameObject newToggle = Instantiate(togglePrefab, panel.transform);
        newToggle.GetComponentInChildren<Text>().text = objectiveText;
        toggles.Add(newToggle.GetComponent<Toggle>());
    }

    public void CheckObjective(int index)
    {
        if(index >= 0 && index < toggles.Count)
        {
            toggles[index].isOn = true;
        }
    }
}
