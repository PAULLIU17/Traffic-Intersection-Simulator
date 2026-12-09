using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    [SerializeField] private GameObject selectionPanel;

    [SerializeField] private SpawnManager spawnManager;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private LogicManager logicManager;

    private List<GameObject> listOfSelectedCars;
    private int numOfSelectedCars;
    private bool wasSubmitButtonPressed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        listOfSelectedCars = new List<GameObject>();
    }

    // Updates the choices in the Selection Panel
    // remove  = an element was removed and the last element before the removal must be updated post-removal
    // display = updates all elements
    // clear   = clears all elements
    public void UpdateSelectionPanel(string type)
    {
        switch(type)
        {
            case "remove":
                selectionPanel.transform.GetChild(listOfSelectedCars.Count).GetComponent<TMPro.TextMeshProUGUI>().text = listOfSelectedCars.Count + 1 + ".";
                break;
            case "display":
                for (int i = 0; i < listOfSelectedCars.Count; i++)
                {
                    selectionPanel.transform.GetChild(i).GetComponent<TMPro.TextMeshProUGUI>().text = i + 1 + ". " + listOfSelectedCars[i].name;
                }
                break;
            case "clear":
                for (int i = 0; i < listOfSelectedCars.Count; i++)
                {
                    selectionPanel.transform.GetChild(i).GetComponent<TMPro.TextMeshProUGUI>().text = i + 1 + ".";
                }
                break;
            default:
                break;
        }

    }

    // Adds car to list (selects)
    // Or removes car from list if car already exists (unselects)
    public void AddCar(GameObject selectedCar)
    {
        // If list contain car, then remove it
        if(listOfSelectedCars.Contains(selectedCar))
        {
            listOfSelectedCars.Remove(selectedCar);
            UpdateSelectionPanel("remove");
        }
        // Else, add car to list
        else
        {
            listOfSelectedCars.Add(selectedCar);
        }

        UpdateSelectionPanel("display");
    }

    // Callled by "Clear All" button on Selection Panel in Canvas
    public void ClearSelection()
    {
        UpdateSelectionPanel("clear");
        listOfSelectedCars.Clear();
    }

    // Return wasSubmitButtonPressed
    // Used by GameManager for timer countdown
    public bool ReturnSubmitButtonState()
    {
        return wasSubmitButtonPressed;
    }

    // Will be called after "Submit" Button is pressed
    // Checks to make sure player has chosen all cars
    // Runs the game after player submits their choices
    // And allows cars to move one by one
    public void RunGame()
    {
        if(listOfSelectedCars.Count == spawnManager.ReturnNumOfCarsSpawned())
        {
            wasSubmitButtonPressed = true;
            spawnManager.DeleteAllArrows();
            StartCoroutine(GoThroughCarQueue());
        }
    }

    // Iterates through a "queue" of car using listOfSelectedCars
    // Cars leave in order designated by the Player
    IEnumerator GoThroughCarQueue()
    {
        List<GameObject> correctList = logicManager.GetCorrectList();

        while (listOfSelectedCars.Count > 0)
        {
            listOfSelectedCars[0].gameObject.GetComponent<CarController>().AllowToMove();

            // Check with List from LogicManager
            if (listOfSelectedCars[0] == correctList[0])
                gameManager.UpdateScore();

            listOfSelectedCars.Remove(listOfSelectedCars[0]);
            correctList.Remove(correctList[0]);

            yield return new WaitForSeconds(3);
        }
    }
}
