using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int currentPlayer = 1;
    public TMP_Text playerNumber;
    private Energy energy;

    void Start()
    {
        energy = GetComponent<Energy>();
    }


    public void PlayerSwitch()
    {
        if (currentPlayer == 1)
        {
            currentPlayer = 2;
            playerNumber.text = "Player " + currentPlayer;
            energy.EnergySwitch();
        }
        else if (currentPlayer == 2)
        {
            currentPlayer = 1;
            playerNumber.text = "Player " + currentPlayer;
            energy.EnergySwitch();
        }

    }
}
