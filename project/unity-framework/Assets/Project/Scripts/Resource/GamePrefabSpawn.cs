using AddressableLayout.Resource;
using UnityEngine;

namespace Monet5379
{
    public static class GamePrefabSpawn
    {
        public static T SpawnPrefab<T>(string prefabName, Transform parent) where T : Component
        {
            GameObject instance = ResourcesManager.SpawnPrefab(prefabName, parent);
            return instance != null ? instance.GetComponent<T>() : null;
        }

        public static T SpawnPrefab<T>(string prefabName, Vector3 position) where T : Component
        {
            GameObject instance = ResourcesManager.SpawnPrefab(prefabName);
            if (instance == null)
            {
                return null;
            }

            instance.transform.position = position;
            return instance.GetComponent<T>();
        }

        public static void Despawn(GameObject instance)
        {
            ResourcesManager.Despawn(instance);
        }
    }
}
