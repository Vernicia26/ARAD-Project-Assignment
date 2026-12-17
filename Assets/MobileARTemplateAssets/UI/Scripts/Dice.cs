using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class NewMonoBehaviourScript : MonoBehaviour
{
    public TMP_Text diceRoll;
    private int firstDice;
    private int secondDice;
    private int totalDice;

    
    public void RollDice()
    {
        firstDice = Random.Range(1,7);
        secondDice = Random.Range(1,7);
        totalDice = firstDice + secondDice;
        diceRoll.text = "Dice Roll: " + totalDice;
    }
}
