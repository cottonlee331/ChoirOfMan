using UnityEngine;

namespace ChoirOfMan
{
    [CreateAssetMenu(fileName = "ApiConfig", menuName = "ChoirOfMan/Api Config")]
    public class ApiConfig : ScriptableObject
    {
        public string BaseUrl = "https://example.com";
        public int TimeoutSec = 5;
    }
}
