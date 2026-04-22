using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Countdown : MonoBehaviour
{
    public GameObject carcontrol;  // Reference to the car control object
    public GameObject CountdownUI;  // Reference to the countdown UI object

    // Start is called before the first frame update
    void Start()
    {
        // Optionally, you could start the countdown here
        StartCoroutine(CountStart());
    }

    IEnumerator CountStart()
    {
        // Wait for a short moment before starting the countdown
        yield return new WaitForSeconds(0.5f);

        // Display "3" on the countdown UI and wait for 1 second
        CountdownUI.GetComponent<UnityEngine.UI.Text>().text = "3";
        yield return new WaitForSeconds(1.0f);

        // Display "2" on the countdown UI and wait for 1 second
        CountdownUI.GetComponent<UnityEngine.UI.Text>().text = "2";
        yield return new WaitForSeconds(1.0f);

        // Display "1" on the countdown UI and wait for 1 second
        CountdownUI.GetComponent<UnityEngine.UI.Text>().text = "1";
        yield return new WaitForSeconds(1.0f);

        // Display "GO" on the countdown UI
        CountdownUI.GetComponent<UnityEngine.UI.Text>().text = "GO";
        // Deactivate the countdown UI
        CountdownUI.SetActive(false);
        // Activate the car control
        carcontrol.SetActive(false);
    }
}

