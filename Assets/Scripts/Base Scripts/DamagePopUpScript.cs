using UnityEngine;

public class DamagePopUpScript : MonoBehaviour
{
    public void CallDespawn() => PointsPopUpManager.Instance.DespawnObject(this.gameObject);
}
