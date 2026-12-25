using UnityEngine;

public class StatsManager : MonoBehaviour
{
    private StatsData currStats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currStats = new StatsData();
    }

    public void UpdateBoarKills() => currStats.BoarKills++;
    public void UpdateBeeKills() => currStats.BeeKills++;

    public void UpdateCoinsCollected() => currStats.CoinsCollected++;

    public void UpdateDistanceTravelled(float distanceTravelled) => currStats.DistanceTravelled = (int)distanceTravelled;

    public StatsData GetStats() => currStats;
}

public class StatsData
{
    public int BeeKills;
    public int BoarKills;
    public int CoinsCollected;
    public int DistanceTravelled;

    public StatsData()
    {
        BeeKills = 0;
        BoarKills = 0;
        CoinsCollected = 0;
        DistanceTravelled = 0;
    }
}
