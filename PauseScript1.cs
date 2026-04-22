using UnityEngine;

public class PauseScript1 : MonoBehaviour
{
    [HideInInspector]
    public GameObject car;
    [HideInInspector]
    public GameObject AIcar1;
    [HideInInspector]
    public GameObject AIcar2;
    [HideInInspector]
    public GameObject AIcar3;

    public GameObject pauseMenu;

    int x = 0;

    // Start is called before the first frame update
    void Start()
    {
        // Initialize car objects by finding them through tags
        car = GameObject.FindGameObjectWithTag("Player");
        AIcar1 = GameObject.FindGameObjectWithTag("AIcar1");
        AIcar2 = GameObject.FindGameObjectWithTag("AIcar2");
        AIcar3 = GameObject.FindGameObjectWithTag("AIcar3");
    }

    // Update is called once per frame
    void Update()
    {
        // Check for Escape key press to toggle pause state
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (x == 0)
            {
                // Pausing the game
                SetCarAudioPitch(0); // Mute all car audio
                Time.timeScale = 0;
                x = 1;
                pauseMenu.SetActive(true);
            }
            else if (x == 1)
            {
                // Resuming the game
                ResumeGame();
            }
        }
    }

    // Function to mute car audio
    private void SetCarAudioPitch(float pitch)
    {
        car.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMin = pitch;
        AIcar1.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMin = pitch;
        AIcar2.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMin = pitch;
        AIcar3.GetComponent<UnityStandardAssets.Vehicles.Car.CarAudio>().lowPitchMin = pitch;
    }

    // Resume the game
    public void ResumeGame()
    {
        // Restoring normal audio pitch for all cars
        SetCarAudioPitch(1); // Restore to normal pitch

        // Resume time scale and hide the pause menu
        Time.timeScale = 1;
        x = 0;
        pauseMenu.SetActive(false);
    }
}
