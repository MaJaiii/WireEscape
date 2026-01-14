using UnityEngine;

public class HangerCheck : MonoBehaviour
{
	public InteractiveType fieldObjType;
	public float mass;

    private void Start()
	{

    }

    private void Update()
    {

    }

   
}

public enum InteractiveType
{
    None,
    Hangable,
	Reflection,
	Enemy,
    Damage
}