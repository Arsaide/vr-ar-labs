using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class RestTelemetryController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text telemetryDataText;
    public TMP_Text networkStatusText;
    public SpatialUIController spatialUIController;

    [Header("API Endpoints")]
    public string getApiUrl = "https://api.open-meteo.com/v1/forecast?latitude=50.45&longitude=30.52&current_weather=true";
    public string postApiUrl = "https://jsonplaceholder.typicode.com/posts";

    [Header("Simulator Live Controls")]
    public bool triggerGetRequest;
    public bool triggerPostReport;

    [Serializable]
    private class WeatherResponse
    {
        public CurrentWeather current_weather;
    }

    [Serializable]
    private class CurrentWeather
    {
        public float temperature;
        public float windspeed;
        public int winddirection;
        public string time;
    }

    [Serializable]
    private class WizardTelemetryReport
    {
        public string operatorId;
        public string labName;
        public string status;
        public float executionTimeSec;
        public string timestamp;
    }

    private void Start()
    {
        SetStatus("Статус мережі: Готовий до запитів", Color.white);
    }

    private void Update()
    {
        if (triggerGetRequest)
        {
            triggerGetRequest = false;
            StartCoroutine(SendGetTelemetry());
        }

        if (triggerPostReport)
        {
            triggerPostReport = false;
            StartCoroutine(SendPostReport());
        }
    }

    public void OnGetTelemetryClicked()
    {
        StartCoroutine(SendGetTelemetry());
    }

    public void OnPostReportClicked()
    {
        StartCoroutine(SendPostReport());
    }

    private IEnumerator SendGetTelemetry()
    {
        SetStatus("Статус мережі: Завантаження (GET)...", Color.yellow);

        using (UnityWebRequest request = UnityWebRequest.Get(getApiUrl))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string json = request.downloadHandler.text;
                WeatherResponse data = JsonUtility.FromJson<WeatherResponse>(json);

                if (telemetryDataText != null && data != null && data.current_weather != null)
                {
                    telemetryDataText.text =
                        "ТЕЛЕМЕТРІЯ СЕРЕДОВИЩА (API)\n\n" +
                        $"Температура: {data.current_weather.temperature} °C\n" +
                        $"Швидкість вітру: {data.current_weather.windspeed} км/год\n" +
                        $"Напрям вітру: {data.current_weather.winddirection}°\n" +
                        $"Час заміру: {data.current_weather.time}";
                }

                SetStatus($"Статус мережі: Успіх GET ({request.responseCode} OK)", Color.green);
                Debug.Log($"[GET Success] Response: {json}");
            }
            else
            {
                SetStatus($"Статус мережі: Помилка GET ({request.error})", Color.red);
                Debug.LogError($"[GET Error] {request.error}");
            }
        }
    }

    private IEnumerator SendPostReport()
    {
        SetStatus("Статус мережі: Відправка звіту (POST)...", Color.yellow);

        string opId = "OP-31";
        if (spatialUIController != null && !string.IsNullOrWhiteSpace(spatialUIController.setOperatorId))
        {
            opId = spatialUIController.setOperatorId;
        }

        WizardTelemetryReport report = new WizardTelemetryReport
        {
            operatorId = opId,
            labName = "Lab5_RestApi_VR",
            status = "COMPLETED",
            executionTimeSec = Mathf.Round(Time.time * 10f) / 10f,
            timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
        };

        string jsonPayload = JsonUtility.ToJson(report);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);

        using (UnityWebRequest request = new UnityWebRequest(postApiUrl, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                SetStatus($"Статус мережі: Звіт надіслано ({request.responseCode} Created)", Color.green);
                Debug.Log($"[POST Success] Sent: {jsonPayload} | Response: {request.downloadHandler.text}");
            }
            else
            {
                SetStatus($"Статус мережі: Помилка POST ({request.error})", Color.red);
                Debug.LogError($"[POST Error] {request.error}");
            }
        }
    }

    private void SetStatus(string message, Color color)
    {
        if (networkStatusText != null)
        {
            networkStatusText.text = message;
            networkStatusText.color = color;
        }
    }
}