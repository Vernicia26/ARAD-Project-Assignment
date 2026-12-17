using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Energy : MonoBehaviour
{
    public int oneEnergy = 200;
    public int twoEnergy = 200;
    public TMP_Text currentEnergy;
    private Player player;

    void Start()
    {
        player = GetComponent<Player>();
    }

    public void EnergySwitch()
    {
        if (player.currentPlayer == 1)
        {
            currentEnergy.text = "Energy: " + oneEnergy;
        }
        else if (player.currentPlayer == 2)
        {
            currentEnergy.text = "Energy: " + twoEnergy;
        }
    }

    public void EnergyAdd()
    {
        if (player.currentPlayer == 1)
        {
            oneEnergy += 1;
            currentEnergy.text = "Energy: " + oneEnergy;
        }
        else if (player.currentPlayer == 2)
        {
            twoEnergy += 1;
            currentEnergy.text = "Energy: " + twoEnergy;
        }

    }

    public void EnergyLess()
    {
        if (player.currentPlayer == 1)
        {
            oneEnergy -= 1;
            currentEnergy.text = "Energy: " + oneEnergy;
        }
        else if (player.currentPlayer == 2)
        {
            twoEnergy -= 1;
            currentEnergy.text = "Energy: " + twoEnergy;
        }

    }

    public void EnergyAddTen()
    {
        if (player.currentPlayer == 1)
        {
            oneEnergy += 10;
            currentEnergy.text = "Energy: " + oneEnergy;
        }
        else if (player.currentPlayer == 2)
        {
            twoEnergy += 10;
            currentEnergy.text = "Energy: " + twoEnergy;
        }

    }

    public void EnergyLessTen()
    {
        if (player.currentPlayer == 1)
        {
            oneEnergy -= 10;
            currentEnergy.text = "Energy: " + oneEnergy;
        }
        else if (player.currentPlayer == 2)
        {
            twoEnergy -= 10;
            currentEnergy.text = "Energy: " + twoEnergy;
        }

    }
}
