using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum DAMAGE_TYPE
{
    SLASHING,
    PIERCING,
    BLUDGEONING,
    MAGICAL,
    FORCE
}
public class DamageTypeExemple : MonoBehaviour
{
    [SerializeField] private DAMAGE_TYPE attackType;
    [SerializeField] private DAMAGE_TYPE resistance;
    [SerializeField] private DAMAGE_TYPE weakness;

    [SerializeField] private int baseDamage;

    void Start()
    {
        /*if (attackType == resistance)                                          <--- Con if-else-if
        {
            baseDamage /= 2;
            Debug.Log($"Il nemico è resistente, danno = {baseDamage}");
        }
        else if (attackType == weakness)
        {
            baseDamage *= 2;
            Debug.Log($"Il nemico è debole, danno = {baseDamage}");
        }*/

        switch (attackType)                                                      //<--- Con switch
        {
            case DAMAGE_TYPE.SLASHING:
                switch (resistance)
                {
                    case DAMAGE_TYPE.SLASHING:
                        baseDamage /= 2;
                        Debug.Log($"Il nemico è resistente, danno = {baseDamage}");
                        break;
                }
                switch (weakness)
                {
                    case DAMAGE_TYPE.SLASHING:
                        baseDamage *= 2;
                        Debug.Log($"Il nemico è debole, danno = {baseDamage}");
                        break;
                }
                break;

            case DAMAGE_TYPE.PIERCING:
                switch (resistance)
                {
                    case DAMAGE_TYPE.PIERCING:
                        baseDamage /= 2;
                        Debug.Log($"Il nemico è resistente, danno = {baseDamage}");
                        break;
                }
                switch (weakness)
                {
                    case DAMAGE_TYPE.PIERCING:
                        baseDamage *= 2;
                        Debug.Log($"Il nemico è debole, danno = {baseDamage}");
                        break;
                }
                break;

            case DAMAGE_TYPE.BLUDGEONING:
                switch (resistance)
                {
                    case DAMAGE_TYPE.BLUDGEONING:
                        baseDamage /= 2;
                        Debug.Log($"Il nemico è resistente, danno = {baseDamage}");
                        break;
                }
                switch (weakness)
                {
                    case DAMAGE_TYPE.BLUDGEONING:
                        baseDamage *= 2;
                        Debug.Log($"Il nemico è debole, danno = {baseDamage}");
                        break;
                }
                break;

            case DAMAGE_TYPE.MAGICAL:
                switch (resistance)
                {
                    case DAMAGE_TYPE.MAGICAL:
                        baseDamage /= 2;
                        Debug.Log($"Il nemico è resistente, danno = {baseDamage}");
                        break;
                }
                switch (weakness)
                {
                    case DAMAGE_TYPE.MAGICAL:
                        baseDamage *= 2;
                        Debug.Log($"Il nemico è debole, danno = {baseDamage}");
                        break;
                }
                break;

            case DAMAGE_TYPE.FORCE:
                switch (resistance)
                {
                    case DAMAGE_TYPE.FORCE:
                        baseDamage /= 2;
                        Debug.Log($"Il nemico è resistente, danno = {baseDamage}");
                        break;
                }
                switch (weakness)
                {
                    case DAMAGE_TYPE.FORCE:
                        baseDamage *= 2;
                        Debug.Log($"Il nemico è debole, danno = {baseDamage}");
                        break;
                }
                break;
        }
    }
}

