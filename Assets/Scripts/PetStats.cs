using UnityEngine;

public class PetStats : MonoBehaviour
{
    [Range(0, 100)]
    public float health = 100f;

    [Range(0, 100)]
    public float mood = 100f;

    [Range(0, 100)]
    public float hunger = 100f;

    private const string HealthKey = "PetHealth";
    private const string MoodKey = "PetMood";
    private const string HungerKey = "PetHunger";

    private float saveTimer = 0f;
    private float saveInterval = 5f;

    private void Awake()
    {
        LoadStats();
    }

    private void Update()
    {
        hunger -= 0.1f * Time.deltaTime;
        mood -= 0.03f * Time.deltaTime;

        health = Mathf.Clamp(health, 0f, 100f);
        mood = Mathf.Clamp(mood, 0f, 100f);
        hunger = Mathf.Clamp(hunger, 0f, 100f);

        saveTimer += Time.deltaTime;

        if (saveTimer >= saveInterval)
        {
            SaveStats();
            saveTimer = 0f;
        }
    }

    public void ChangeHealth(float value)
    {
        health = Mathf.Clamp(health + value, 0f, 100f);
    }

    public void ChangeMood(float value)
    {
        mood = Mathf.Clamp(mood + value, 0f, 100f);
    }

    public void ChangeHunger(float value)
    {
        hunger = Mathf.Clamp(hunger + value, 0f, 100f);
    }

    public void SaveStats()
    {
        PlayerPrefs.SetFloat(HealthKey, health);
        PlayerPrefs.SetFloat(MoodKey, mood);
        PlayerPrefs.SetFloat(HungerKey, hunger);

        PlayerPrefs.Save();
    }

    private void LoadStats()
    {
        health = PlayerPrefs.GetFloat(HealthKey, 100f);
        mood = PlayerPrefs.GetFloat(MoodKey, 100f);
        hunger = PlayerPrefs.GetFloat(HungerKey, 100f);
    }

    private void OnApplicationQuit()
    {
        SaveStats();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveStats();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            SaveStats();
    }
}
