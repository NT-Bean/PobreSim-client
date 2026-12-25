using System.Linq;
using UnityEngine;

public class InFlightTimeWarpManager : MonoBehaviour
{

    [SerializeField] private float[] physicsWarpSteps = { 1, 2, 3, 4, 100 };
    [SerializeField] private float[] standardWarpSteps = { 1, 5, 10, 100, 1000 };
    int currentWarpIndex = 0;
    bool isPhysicsWarp = true;

    public static float currentWarpAmount = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Period))
        {
            if (currentWarpIndex == 0)
            {
                if (!(Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)))
                {
                    PhysicsManager.oth.SwitchToDeterministic();
                    isPhysicsWarp = false;
                }
            }

            currentWarpIndex += 1;

            if (currentWarpIndex >= (isPhysicsWarp ? physicsWarpSteps.Length : standardWarpSteps.Length))
                currentWarpIndex = isPhysicsWarp ? physicsWarpSteps.Length - 1 : standardWarpSteps.Length - 1;
        }

        if (Input.GetKeyDown(KeyCode.Comma))
        {
            currentWarpIndex -= 1;

            if (currentWarpIndex <= 0)
            {
                currentWarpIndex = 0;
                // Time.timeScale = 1;

                if(!isPhysicsWarp)
                {
                    currentWarpAmount = standardWarpSteps[currentWarpIndex];
                    PhysicsManager.oth.SwitchToRecursive();
                    return;
                }
                else
                {
                    currentWarpAmount = physicsWarpSteps[currentWarpIndex];
                }

                isPhysicsWarp = true;

                Debug.Log("Warp off; time @ normal speed");
            }
        }

        if (isPhysicsWarp)
        {
            currentWarpAmount = physicsWarpSteps[currentWarpIndex];
            Time.timeScale = currentWarpAmount;
        }
        else
        {
            currentWarpAmount = standardWarpSteps[currentWarpIndex];
        }

        if(Input.GetKeyDown(KeyCode.Period) || Input.GetKeyDown(KeyCode.Comma))
        {
            Debug.Log("Current warp amount: " + currentWarpAmount);
        }

    }
}
