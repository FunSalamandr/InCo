using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class UIToolkitModelSwitcher : MonoBehaviour
{
    public UIDocument uiDocument;
    public List<GameObject> models = new List<GameObject>();
    public bool loopModels = true;

    private int currentIndex = 0;
    private Button previousButton;
    private Button nextButton;

    void OnEnable()
    {
        Debug.Log("UIToolkitModelSwitcher: OnEnable called");

        if (uiDocument == null)
        {
            Debug.LogError("UIToolkitModelSwitcher: UIDocument is NOT assigned in Inspector!");
            return;
        }

        var root = uiDocument.rootVisualElement;
        previousButton = root.Q<Button>("previous-button");
        nextButton = root.Q<Button>("next-button");

        Debug.Log($"UIToolkitModelSwitcher: Found previous-button: {previousButton != null}");
        Debug.Log($"UIToolkitModelSwitcher: Found next-button: {nextButton != null}");

        if (previousButton != null)
        {
            previousButton.clicked += () => {
                Debug.Log("Previous button CLICKED!");
                PreviousModel();
            };
        }
        if (nextButton != null)
        {
            nextButton.clicked += () => {
                Debug.Log("Next button CLICKED!");
                NextModel();
            };
        }
    }

    void Start()
    {
        Debug.Log("UIToolkitModelSwitcher: Start called");

        // Auto-fill models if empty
        if (models.Count == 0)
        {
            Debug.Log("Models list empty, grabbing children...");
            for (int i = 0; i < transform.childCount; i++)
            {
                models.Add(transform.GetChild(i).gameObject);
            }
        }

        Debug.Log($"UIToolkitModelSwitcher: Total models found: {models.Count}");
        for (int i = 0; i < models.Count; i++)
        {
            Debug.Log($"  Model {i}: {models[i].name}");
        }

        if (models.Count == 0)
        {
            Debug.LogError("UIToolkitModelSwitcher: NO MODELS! Drag them into the Models list or make them children of this object.");
            return;
        }

        // Force only first model active
        for (int i = 0; i < models.Count; i++)
        {
            models[i].SetActive(i == 0);
            Debug.Log($"Set {models[i].name} active: {i == 0}");
        }
    }

    void OnDisable()
    {
        if (previousButton != null) previousButton.clicked -= PreviousModel;
        if (nextButton != null) nextButton.clicked -= NextModel;
    }

    public void NextModel()
    {
        Debug.Log("NextModel() called. Current index: " + currentIndex);
        if (models.Count == 0) return;

        int newIndex = currentIndex + 1;
        if (newIndex >= models.Count)
        {
            if (loopModels) newIndex = 0;
            else return;
        }
        SwitchToModel(newIndex);
    }

    public void PreviousModel()
    {
        Debug.Log("PreviousModel() called. Current index: " + currentIndex);
        if (models.Count == 0) return;

        int newIndex = currentIndex - 1;
        if (newIndex < 0)
        {
            if (loopModels) newIndex = models.Count - 1;
            else return;
        }
        SwitchToModel(newIndex);
    }

    void SwitchToModel(int index)
    {
        Debug.Log($"SwitchToModel({index}). Deactivating {models[currentIndex].name}");
        models[currentIndex].SetActive(false);

        Debug.Log($"Activating {models[index].name}");
        models[index].SetActive(true);

        currentIndex = index;
        Debug.Log($"New current index: {currentIndex}");
    }
}