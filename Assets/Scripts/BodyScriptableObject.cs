using UnityEngine;

[CreateAssetMenu(fileName = nameof(BodyScriptableObject), menuName = "ScriptableObjects/BodyScriptableObject")]
public class BodyScriptableObject : ScriptableObject
{
    [SerializeField] private float _speed;
    [SerializeField] private float _radius;
    [SerializeField] private BodyType _bodyType;
    
    public BodyType BodyType => _bodyType;
    public float Speed => _speed;
    public float Radius => _radius;
}
