using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum STATE
{
    IDLE,
    AGGROED,
    ATTACKING,
    DEFEATED
}

public class EnemySwitchBehavior : MonoBehaviour
{
    [SerializeField] private STATE enemyState;

    void Update()
    {
        /*if (enemyState == STATE.IDLE)                             <--- Con if-else-if
        {
            Debug.Log("Il nemico é fermo");
        }
        else if (enemyState == STATE.AGGROED)
        {
            Debug.Log("Il nemico insegue il giocatore");
        }
        else if (enemyState == STATE.ATTACKING)
        {
            Debug.Log("Il nemico sta attaccando");
        }
        else
        {
            Debug.Log("Il nemico é sconfitto");
        }*/

        switch(enemyState)                                          //<--- Con Switch
        {
            case STATE.IDLE:
                Debug.Log("Il nemico é fermo");
                break;

            case STATE.AGGROED:
                Debug.Log("Il nemico insegue il giocatore");
                break;

            case STATE.ATTACKING:
                Debug.Log("Il nemico sta attaccando");
                break;

            case STATE.DEFEATED:
                Debug.Log("Il nemico é sconfitto");
                break;
        }
    }
}
