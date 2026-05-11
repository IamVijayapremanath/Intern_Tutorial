using UnityEngine;

public class Singleton : MonoBehaviour
{

    public static Singleton instance { get; private set; }

    // [SerializeField] public int nonStaticVariable { get; private set; }

    [SerializeField] private int nonStaticVariable;

    public int NonStaticVariable
    {
        get { return nonStaticVariable; }
        private set { nonStaticVariable = value; }
    }

    void SetSNoStaticVariable(int value)
    {
        nonStaticVariable = value;
    }
    void Awake()
    {
        if (instance == null )
        {
            instance = this;
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
        SetSNoStaticVariable(10);
    }
}
