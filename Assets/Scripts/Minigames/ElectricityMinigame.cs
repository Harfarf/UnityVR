using UnityEngine;
using TMPro;

public class ElectricityMinigame : MonoBehaviour, IMinigame
{
    [SerializeField] GameObject[] allWires;
    [SerializeField] GameObject[] hoopParts;
    [SerializeField] TextMeshPro scoreText;

    int errors = 0;
    bool isMinigameActive = false;

    void Update()
    {
       /*  while(isMinigameActive)
        {
            float distance = CheckDistanceWithWires();
            if(distance <= 0.01){

            }
            else if(distance <= 0.01){
                
            }
            else(){

            }
        } */
    }

    private float CheckDistanceWithWires()
    {
        //check distance between all hoopparts and all wires with function 'ClosestPoint'
        return 0f;
    }



    #region IMinigame
    public void SetupMinigame()
    {
        errors = 0;
        scoreText.text = "";
    }

    public void ResetMinigame()
    {
        errors = 0;
        scoreText.text = "0 Errors";
        isMinigameActive = true;
    }
    #endregion
}
