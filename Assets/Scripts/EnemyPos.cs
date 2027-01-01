using UnityEngine;

public class EnemyPos : MonoBehaviour
{
    public GameObject CurrentEnemy;
    AgentSeesCondition agent;


    private void Update()
    {
       agent =  GetComponent<AgentSeesCondition>();
       // CurrentEnemy = agent.
    }

}
