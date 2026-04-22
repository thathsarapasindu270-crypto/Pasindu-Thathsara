using System;  // Add this line to your script
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Checkpoints : MonoBehaviour
{
    [HideInInspector]
    public GameObject car;
    [HideInInspector]
    public GameObject AIcar1;
    [HideInInspector]
    public GameObject AIcar2;
    [HideInInspector]
    public GameObject AIcar3;

    public GameObject lapcountMenu;

    [HideInInspector]
    public int AIcarslap = 0, AICar2Lap = 0, AICar3Lap = 0;
    public int lapcount;

    public GameObject winMsg;
    public GameObject lossMsg;

    [HideInInspector]
    public int lap = 0;
    [HideInInspector]
    public int checkpoint = -1;
    int checkpointCount;
    int nextCheckpoint = 0;
    Dictionary<int, bool> visited = new Dictionary<int, bool>();
    public Text lapText;
    [HideInInspector]
    public bool missed = false;
    public GameObject PrevCheckpoint;

    void Start()
    {
        car = GameObject.FindGameObjectWithTag("Player");
        AIcar1 = GameObject.FindGameObjectWithTag("AIcar1");
        AIcar2 = GameObject.FindGameObjectWithTag("AIcar2");
        AIcar3 = GameObject.FindGameObjectWithTag("AIcar3");

        GameObject[] checkpoints = GameObject.FindGameObjectsWithTag("checkpoint");
        checkpointCount = checkpoints.Length;

        // Set initial PrevCheckpoint
        foreach (GameObject chpoint in checkpoints)
        {
            if (chpoint.name == "0")
            {
                PrevCheckpoint = chpoint;
                break;
            }
        }

        // Initialize visited dictionary for checkpoints
        foreach (GameObject cp in checkpoints)
        {
            visited.Add(Int32.Parse(cp.name), false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("checkpoint"))
        {
            int checkpointCurrent = int.Parse(other.gameObject.name);

            if (checkpointCurrent == nextCheckpoint)
            {
                PrevCheckpoint = other.gameObject;
                visited[checkpointCurrent] = true;
                checkpoint = checkpointCurrent;

                // Player lap increment
                if (checkpoint == 0 && gameObject.CompareTag("Player"))
                {
                    lap++;
                    lapText.text = "Lap: " + lap + "/" + lapcount;
                }
                // AI lap increment
                else if (checkpoint == 0 && gameObject.CompareTag("AIcar1"))
                {
                    AIcarslap++;
                }
                else if (checkpoint == 0 && gameObject.CompareTag("AIcar2"))
                {
                    AICar2Lap++;
                }
                else if (checkpoint == 0 && gameObject.CompareTag("AIcar3"))
                {
                    AICar3Lap++;
                }

                nextCheckpoint++;
                if (nextCheckpoint >= checkpointCount)
                {
                    // Reset visited checkpoints and restart the cycle
                    foreach (int key in new List<int>(visited.Keys))
                    {
                        visited[key] = false;
                    }
                    nextCheckpoint = 0;
                }
            }
            else if (checkpointCurrent != nextCheckpoint && !visited[checkpointCurrent])
            {
                missed = true;
            }
        }

        // Check for finish line crossing
        if (other.gameObject.CompareTag("Finish"))
        {
            if (lap > lapcount && gameObject.CompareTag("Player"))
            {
                winMsg.SetActive(true);
                lapText.text = "You Win!";
                StopCars();
                Time.timeScale = 0;
            }
            else if (AIcarslap > lapcount && gameObject.CompareTag("AIcar1"))
            {
                lapText.text = "You Lost!";
                lossMsg.SetActive(true);
                StopCars();
                Time.timeScale = 0;
            }
            else if (AICar2Lap > lapcount && gameObject.CompareTag("AIcar2"))
            {
                lapText.text = "You Lost!";
                lossMsg.SetActive(true);
                StopCars();
                Time.timeScale = 0;
            }
            else if (AICar3Lap > lapcount && gameObject.CompareTag("AIcar3"))
            {
                lapText.text = "You Lost!";
                lossMsg.SetActive(true);
                StopCars();
                Time.timeScale = 0;
            }
        }
    }

    // Stop all cars
    public void StopCars()
    {
        car.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMin = 0;
        car.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMax = 0;

        AIcar1.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMin = 0;
        AIcar1.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMax = 0;

        AIcar2.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMin = 0;
        AIcar2.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMax = 0;

        AIcar3.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMin = 0;
        AIcar3.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMax = 0;

        car.GetComponent<UnityStandardAssets.Vehicles.Car.CarController>().m_Topspeed = 0;
        car.GetComponent<UnityStandardAssets.Vehicles.Car.CarController>().m_ReverseTorque = 0;

        AIcar1.GetComponent<UnityStandardAssets.Vehicles.Car.CarController>().m_Topspeed = 0;
        AIcar1.GetComponent<UnityStandardAssets.Vehicles.Car.CarController>().m_ReverseTorque = 0;

        AIcar2.GetComponent<UnityStandardAssets.Vehicles.Car.CarController>().m_Topspeed = 0;
        AIcar2.GetComponent<UnityStandardAssets.Vehicles.Car.CarController>().m_ReverseTorque = 0;

        AIcar3.GetComponent<UnityStandardAssets.Vehicles.Car.CarController>().m_Topspeed = 0;
        AIcar3.GetComponent<UnityStandardAssets.Vehicles.Car.CarController>().m_ReverseTorque = 0;
    }

    // Methods for selecting lap count
    public void Lap1() { SetLapCount(1); }
    public void Lap2() { SetLapCount(2); }
    public void Lap3() { SetLapCount(3); }
    public void Lap4() { SetLapCount(4); }

    // Set lap count and resume game
    public void SetLapCount(int lap)
    {
        lapcount = lap;
        Time.timeScale = 1;
        lapcountMenu.SetActive(false);
    }
}
