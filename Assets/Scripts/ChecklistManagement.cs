using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChecklistManagement : MonoBehaviour
{
    public GameObject panel;
    public GameObject togglePrefab;

    public bool fireSpotted;
    public bool backToFireScene;

    private List<Toggle> toggles = new List<Toggle>();
    private string[] objectives = { "Spot the fire", "Grab the fire extinguisher", "Return to the fire scene", "Pull the pin", "Aim the nozzle", "Squeeze the handle", "Sweep the nozzle", "Fully extinguish the fire" };

    // Start is called before the first frame update
    void Start()
    {
        foreach(string objectiveText in objectives)
        {
            CreateChecklistItem(objectiveText);
        }

        fireSpotted = false;
        backToFireScene = false;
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
