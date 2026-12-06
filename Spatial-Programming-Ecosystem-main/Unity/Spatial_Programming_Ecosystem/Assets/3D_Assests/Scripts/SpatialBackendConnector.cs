using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class SpatialBackendConnector : MonoBehaviour
{
    [Header("References")]
    public SpatialModelExporter modelExporter;

    private const string API_URL =
        "http://127.0.0.1:8000/validate";

    // Call this function from the Export button.
    public void ExportAndValidate()
    {
        if (modelExporter == null)
        {
            Debug.LogError("Spatial Model Exporter is not assigned!");
            return;
        }

        string json = modelExporter.ExportToJson();

        if (string.IsNullOrEmpty(json))
        {
            Debug.LogError("Exported JSON is empty!");
            return;
        }

        Debug.Log("Sending Spatial Model to Backend...");

        StartCoroutine(SendJSON(json));
    }

    private IEnumerator SendJSON(string json)
    {
        byte[] body =
            System.Text.Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request =
               new UnityWebRequest(API_URL, "POST"))
        {
            request.uploadHandler =
                new UploadHandlerRaw(body);

            request.downloadHandler =
                new DownloadHandlerBuffer();

            request.SetRequestHeader(
                "Content-Type",
                "application/json"
            );

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("VALIDATION RESPONSE:");
                Debug.Log(request.downloadHandler.text);
            }
            else
            {
                Debug.LogError(
                    "Backend Request Failed: " + request.error
                );

                Debug.LogError(
                    "Server Response: " +
                    request.downloadHandler.text
                );
            }
        }
    }
}