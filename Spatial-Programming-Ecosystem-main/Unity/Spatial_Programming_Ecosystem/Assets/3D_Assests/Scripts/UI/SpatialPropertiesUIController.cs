using UnityEngine;

public class SpatialPropertiesUIController : MonoBehaviour
{
    [Header("Class Properties")]
    public GameObject classPropertiesTitle;
    public GameObject[] classPropertiesElements;

    [Header("Method Properties")]
    public GameObject methodPropertiesTitle;
    public GameObject[] methodPropertiesElements;

    [Header("Variable Properties")]
    public GameObject variablePropertiesTitle;
    public GameObject[] variablePropertiesElements;

    [Header("Database Properties")]
    public GameObject databasePropertiesTitle;
    public GameObject[] databasePropertiesElements;

    [Header("Validation")]
    public SpatialInputValidator inputValidator;

    private void Start()
    {
        HideAllProgrammingProperties();
    }

    public void ShowPropertiesFor(string objectType)
    {
        if (inputValidator != null)
    {
        inputValidator.ClearAllValidationMessages();
    }
    
        HideAllProgrammingProperties();

        switch (objectType.ToLower())
        {
            case "class":
                SetSectionActive(
                    classPropertiesTitle,
                    classPropertiesElements,
                    true
                );
                break;

            case "method":
                SetSectionActive(
                    methodPropertiesTitle,
                    methodPropertiesElements,
                    true
                );
                break;

            case "variable":
                SetSectionActive(
                    variablePropertiesTitle,
                    variablePropertiesElements,
                    true
                );
                break;

            case "database":
                SetSectionActive(
                    databasePropertiesTitle,
                    databasePropertiesElements,
                    true
                );
                break;

            default:
                Debug.LogWarning(
                    "Unknown spatial object type: " + objectType
                );
                break;
        }
    }

    public void HideAllProgrammingProperties()
    {
        SetSectionActive(
            classPropertiesTitle,
            classPropertiesElements,
            false
        );

        SetSectionActive(
            methodPropertiesTitle,
            methodPropertiesElements,
            false
        );

        SetSectionActive(
            variablePropertiesTitle,
            variablePropertiesElements,
            false
        );

        SetSectionActive(
            databasePropertiesTitle,
            databasePropertiesElements,
            false
        );
    }

    private void SetSectionActive(
        GameObject title,
        GameObject[] elements,
        bool active)
    {
        if (title != null)
            title.SetActive(active);

        if (elements == null)
            return;

        foreach (GameObject element in elements)
        {
            if (element != null)
                element.SetActive(active);
        }
    }
}