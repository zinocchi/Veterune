using Pathfinding;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private AIDestinationSetter destinationSetter;

    void Awake()
    {
        destinationSetter = GetComponent<AIDestinationSetter>();
        if(destinationSetter == null)
        {
            Debug.LogError("AIDestinationSetter component is missing on " + gameObject.name);
        }
    }

    void Start()
    {
        if(destinationSetter == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
        {
            destinationSetter.target = player.transform;
        }
        else
        {
            Debug.LogError("Player not found! Make sure it exists and has the 'Player' tag.");
        }
    }
}
