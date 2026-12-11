using UnityEngine;
using TMPro;

public class MainCrankScript : MonoBehaviour
{



    private GameObject Camera;
    private Raycast rayScript;
    public TextMeshProUGUI crankText;
    public GameObject cranktextObject;

    string CrankText;


    void Start()
    {
        Camera = GameObject.Find("Main Camera");
        rayScript = Camera.GetComponent<Raycast>();
        



        
    }


    void Update()
    {

        if (rayScript != null) {

            if (rayScript.crankLevel == 0)
            {
                //Debug.Log("Cranklevel = 0");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
                

            }
            else if (rayScript.crankLevel == 1)
            {
                //Debug.Log("CrankLevel = 1");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 2) {

               // Debug.Log("CrankLevel = 2");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 3)
            {

                // Debug.Log("CrankLevel = 3");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 4)
            {

                // Debug.Log("CrankLevel = 4");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 5)
            {

                // Debug.Log("CrankLevel = 5");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 6)
            {

                // Debug.Log("CrankLevel = 6");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 7)
            {

                // Debug.Log("CrankLevel = 7");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 8)
            {

                // Debug.Log("CrankLevel = 8");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 9)
            {

                // Debug.Log("CrankLevel = 9");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 10)
            {

                // Debug.Log("CrankLevel = 10");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }
            else if (rayScript.crankLevel == 11)
            {

                // Debug.Log("CrankLevel = 11");
                cranktextObject.SetActive(true);
                CrankText = rayScript.crankLevel.ToString();
                crankText.text = "Crank Level : " + CrankText;
            }

        }
        
    }
}
