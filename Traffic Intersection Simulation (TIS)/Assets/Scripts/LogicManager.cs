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
        // Splits cars into two halves (one for first half and other for second half)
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

        // Sort firstHalf

        firstHalf.Sort((a, b) => (a.name.Substring(3, 5).CompareTo(b.name.Substring(3,5))));
        for(int a = 0; a < listOfCars.Count; a++)
        {
            for (int i = 0; i < firstHalf.Count - 1; i++)
            {
                // Inner Inner | Outer Outer
                if (firstHalf[i].name.Substring(3, 5) == firstHalf[i + 1].name.Substring(3, 5))
                {
                    // Makes sure NW and NE comes before SE and SW respectively
                    if (firstHalf[i].name.CompareTo(firstHalf[i + 1].name) > 0)
                    {
                        (firstHalf[i], firstHalf[i + 1]) = (firstHalf[i + 1], firstHalf[i]);
                    }

                    // Sort by exitDirection in descending order if possible (2 >>> 1 >>> 0)
                    if (firstHalf[i].GetComponent<CarController>().ReturnExitDirection() < firstHalf[i + 1].GetComponent<CarController>().ReturnExitDirection())
                    {
                        (firstHalf[i], firstHalf[i + 1]) = (firstHalf[i + 1], firstHalf[i]);
                    }
                }

                // Inner Outer
                else
                {
                    // Sort by exitDirection in descending order if possible (2 >>> 1 >>> 0) and makes sure inner goes before outer (ie SW Inner will not swap with SW Outer)
                    if (firstHalf[i].GetComponent<CarController>().ReturnExitDirection() < firstHalf[i + 1].GetComponent<CarController>().ReturnExitDirection() && firstHalf[i].name.Substring(0, 2).CompareTo(firstHalf[i + 1].name.Substring(0, 2)) != 0)
                    {
                        (firstHalf[i], firstHalf[i + 1]) = (firstHalf[i + 1], firstHalf[i]);
                    }
                }
            }
        }

        // Sort secondHalf

        secondHalf.Sort((a, b) => (a.name.Substring(3, 5).CompareTo(b.name.Substring(3, 5))));
        for (int a = 0; a < listOfCars.Count; a++)
        {
            for (int i = 0; i < secondHalf.Count - 1; i++)
            {
                // Inner Inner | Outer Outer
                if (secondHalf[i].name.Substring(3, 5) == secondHalf[i + 1].name.Substring(3, 5))
                {
                    // Makes sure NW and NE comes before SE and SW respectively
                    if (secondHalf[i].name.CompareTo(secondHalf[i + 1].name) > 0)
                    {
                        (secondHalf[i], secondHalf[i + 1]) = (secondHalf[i + 1], secondHalf[i]);
                    }

                    // Sort by exitDirection in descending order if possible (2 >>> 1 >>> 0)
                    if (secondHalf[i].GetComponent<CarController>().ReturnExitDirection() < secondHalf[i + 1].GetComponent<CarController>().ReturnExitDirection())
                    {
                        (secondHalf[i], secondHalf[i + 1]) = (secondHalf[i + 1], secondHalf[i]);
                    }
                }

                // Inner Outer
                else
                {
                    // Sort by exitDirection in descending order if possible (2 >>> 1 >>> 0) and makes sure inner goes before outer (ie SW Inner will not swap with SW Outer)
                    if (secondHalf[i].GetComponent<CarController>().ReturnExitDirection() < secondHalf[i + 1].GetComponent<CarController>().ReturnExitDirection() && secondHalf[i].name.Substring(0, 2).CompareTo(secondHalf[i + 1].name.Substring(0, 2)) != 0)
                    {
                        (secondHalf[i], secondHalf[i + 1]) = (secondHalf[i + 1], secondHalf[i]);
                    }
                }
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
