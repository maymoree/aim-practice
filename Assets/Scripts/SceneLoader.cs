using UnityEngine;
using StarterAssets; // <--- You need this to access the input script
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public StarterAssetsInputs starterAssetsInputs;

    void Start()
    {
        // Find the component if it wasn't dragged in
        if (starterAssetsInputs == null)
        {
            starterAssetsInputs = FindFirstObjectByType<StarterAssetsInputs>(); 
        }

        // Immediately unlock the cursor when the scene loads (assuming UI is visible)
        if (starterAssetsInputs != null)
        {
            // false = unlock the cursor (show it)
            starterAssetsInputs.SetCursorState(false); 
        }
    }

    public void LoadGridShot()
    {
        LoadNewScene("Gridshot");
    }

    public void LoadFlick()
    {
        LoadNewScene("Flickshot");
    }

    public void LoadNewScene(string sceneName)
    {
    // 1. Re-lock the cursor so the player can look around in the next scene
        if (starterAssetsInputs != null)
        {
            starterAssetsInputs.SetCursorState(true); 
        }
        
        // 2. Load the next scene (This is what destroys the current UI)
        SceneManager.LoadScene(sceneName);
    }
}