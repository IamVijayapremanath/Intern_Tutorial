using UnityEngine;

public class Structs : MonoBehaviour
{
    [System.Serializable]
    struct Profile
    {
        public string name;
        public int age;
        public string city;
    }

    [SerializeField] Profile[] profiles;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
