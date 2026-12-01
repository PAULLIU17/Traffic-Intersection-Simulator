using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LogicManager : MonoBehaviour
{
    [SerializeField] private TrafficLightManager trafficLightManager;

    // List of cars in correct order
    [SerializeField] private List<GameObject> correctList;
    [SerializeField] private List<GameObject> listOfCars;
    [SerializeField] private List<GameObject> firstHalf;
    [SerializeField] private List<GameObject> secondHalf;

    // Returns correctList for SelectionManager
    public List<GameObject> GetCorrectList()
    {
        GameObject.FindGameObjectsWithTag("Car", listOfCars);

        // "NW-SE Road" or "NE-SW Road"
        string startingRoad = trafficLightManager.ReturnStartingRoad();
        foreach(GameObject car in listOfCars)
        {
            if(car.name.Contains(startingRoad.Substring(0,2)) || car.name.Contains(startingRoad.Substring(3, 2)))
            {
                firstHalf.Add(car);
            }
            else
            {
                secondHalf.Add(car);
            }
        }

        // Sort firstHalf and secondHalf by names then exitDirection
        // Name Sorting by "XX Inner" >>> "XX Outer"
        // exitDirection sorting by 2 (turn right) >>> 1 (go straight) >>> 0 (turn left)
        firstHalf.Sort((a, b) => (a.name.Substring(3, 5).CompareTo(b.name.Substring(3,5))));
        for(int i = 0; i < firstHalf.Count-1; i++)
        {
            // If both are inner cars or both are outer cars
            if(firstHalf[i].name.Substring(3, 5) == firstHalf[i + 1].name.Substring(3, 5))
            {   
                // Sort by exitDirection in descending order if possible
                if (firstHalf[i].GetComponent<CarController>().ReturnExitDirection() < firstHalf[i + 1].GetComponent<CarController>().ReturnExitDirection())
                {
                    (firstHalf[i], firstHalf[i + 1]) = (firstHalf[i + 1], firstHalf[i]);
                }
                // Else sort by name NW >>> SE and NE >>> SW
                else if (firstHalf[i].name.CompareTo(firstHalf[i+1].name) > 0)
                {
                    (firstHalf[i], firstHalf[i + 1]) = (firstHalf[i + 1], firstHalf[i]);
                }
            }
        }

        secondHalf.Sort((a, b) => (a.name.Substring(3, 5).CompareTo(b.name.Substring(3, 5))));
        for (int i = 0; i < secondHalf.Count-1; i++)
        {
            if (secondHalf[i].GetComponent<CarController>().ReturnExitDirection() < secondHalf[i + 1].GetComponent<CarController>().ReturnExitDirection() && secondHalf[i].name.Substring(3, 5) == secondHalf[i + 1].name.Substring(3, 5))
            {
                (secondHalf[i], secondHalf[i + 1]) = (secondHalf[i + 1], secondHalf[i]);
            }
        }

        // Add to correctList
        foreach (GameObject car in firstHalf)
            correctList.Add(car);
        foreach (GameObject car in secondHalf)
            correctList.Add(car);

        return correctList;
    }
}
