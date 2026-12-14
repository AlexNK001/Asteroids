using System.Collections.Generic;

public sealed class Data
{
    public Data(ScoreData scoreData, ShipData shipData, WeaponData weaponData, GameFlowData gameFlowData, VelocityData velocityData)
    {
        ScoreData = scoreData;
        ShipData = shipData;
        WeaponData = weaponData;
        GameFlowData = gameFlowData;
        VelocityData = velocityData;
    }
    
    public List<EntityTransformSubData> EntityTransformSubData { get; set; }

    public ScoreData ScoreData { get; private set; }
    public ShipData ShipData { get; private set; }
    public VelocityData VelocityData { get; private set; }
    public WeaponData WeaponData { get; private set; }
    public GameFlowData GameFlowData { get; private set; }
}