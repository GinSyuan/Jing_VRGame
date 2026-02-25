using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public int ingredientsCollected = 0;
    public bool hasReadRecipe = false;
    public bool isSizedUp = false;

    [Header("Settings")]
    public int totalIngredientsNeeded = 3;
    public float sizeUpMultiplier = 3f;

    [Header("References")]
    public GameObject recipeCanvas;
    public Transform playerCharacter;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (recipeCanvas != null) recipeCanvas.SetActive(false);
    }

    public void ShowRecipe()
    {
        hasReadRecipe = true;
        if (recipeCanvas != null)
        {
            recipeCanvas.SetActive(!recipeCanvas.activeSelf);
        }
    }

    public void AddIngredient()
    {
        ingredientsCollected++;
        UnityEngine.Debug.Log("Ingredient Collected: " + ingredientsCollected);
    }

    public void DrinkPotion()
    {
        if (!hasReadRecipe)
        {
            UnityEngine.Debug.Log("Recipe not read yet!");
            return;
        }

        if (ingredientsCollected >= totalIngredientsNeeded && !isSizedUp)
        {
            isSizedUp = true;

            if (playerCharacter != null)
            {
             
                // Disable CharacterController temporarily to avoid physics glitch
                CharacterController cc = playerCharacter.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;

                // Scale Up
                playerCharacter.localScale = playerCharacter.localScale * sizeUpMultiplier;

                
                // Lift the player up significantly so they don't clip through the floor
                playerCharacter.position += Vector3.up * 3.0f;

                
                if (cc != null) cc.enabled = true;
            }

            UnityEngine.Debug.Log("Big Potion Drunk! Character sized up.");
        }
        else
        {
            UnityEngine.Debug.Log("Not enough ingredients.");
        }
    }
    // ------------------------------------------------

    public void TryToLeave()
    {
        if (isSizedUp)
        {
            UnityEngine.Debug.Log("Game Won! Bye bye.");
            UnityEngine.Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
        else
        {
            UnityEngine.Debug.Log("You are too small!");
        }
    }
}