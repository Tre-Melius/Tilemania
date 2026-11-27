using UnityEngine;

public class GameSession : MonoBehaviour
{
    void Awake()
    {
        //create our singleton
        int numberOfGameSessions = FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length;
        if(numberOfGameSessions > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }


    //when player dies reduce life count, & if none are left restart entire game


    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
