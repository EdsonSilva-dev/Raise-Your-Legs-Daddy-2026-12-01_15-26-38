
using UnityEngine;

public class BeltInventory : MonoBehaviour
{
    public bool HasBelt { get; private set; }

    public void CollectBelt()
    {
        if (HasBelt)
            return;

        HasBelt = true;

        Debug.Log("Belt collected! Running unlocked!");
    }
}
