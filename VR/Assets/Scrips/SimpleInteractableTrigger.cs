using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SimpleInteractableTrigger : MonoBehaviour
{
    public enum InteractionType
    {
        RecipeBook,
        Ingredient,
        Cauldron,
        ExitDoor
    }

    public InteractionType objectType;

    public void OnObjectInteracted()
    {
     
        if (GameManager.Instance == null)
        {
            UnityEngine.Debug.LogError("No GameManager found in the scene!");
            return;
        }

        switch (objectType)
        {
            case InteractionType.RecipeBook:
                GameManager.Instance.ShowRecipe();
                break;

            case InteractionType.Ingredient:
                GameManager.Instance.AddIngredient();
        
                Destroy(gameObject);
                break;

            case InteractionType.Cauldron:
                GameManager.Instance.DrinkPotion();
                break;

            case InteractionType.ExitDoor:
                GameManager.Instance.TryToLeave();
                break;
        }
    }
}