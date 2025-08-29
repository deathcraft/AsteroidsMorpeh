using UnityEngine;
public static class Utils
{
    public static float RandomAsteroidSize()
    {
        return Random.Range(GameConfiguration.INSTANCE.asteroidMinSize,
            GameConfiguration.INSTANCE.asteroidMaxSize);
    }

    public static Vector3 RandomScreenPosition()
    {
        Vector3 randomPoint = new Vector3(Random.value, Random.value);
        randomPoint.z = Camera.main.WorldToViewportPoint(Vector3.zero).z;
        var viewportToWorldPoint = Camera.main.ViewportToWorldPoint(randomPoint);
        viewportToWorldPoint.z = 0;
        return viewportToWorldPoint;
    }
    
    public static GameObject InstantiateGameObject(string path)
    {
        var prefab = Resources.Load<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogError($"Prefab not found at path: {path}");
            return null;
        }
        return Object.Instantiate(prefab);
    }

    public static void RandomizeLine(LineRenderer lineRenderer, float size)
    {
        float angleStep = Mathf.PI / lineRenderer.positionCount * 2; 
        for (int i = 0; i < lineRenderer.positionCount; i++)
        {
            Vector3 pos = Vector3.zero;
            pos.x = Mathf.Cos(angleStep * i) * size * Random.Range(0.4f, 1f);
            pos.y = Mathf.Sin(angleStep * i) * size * Random.Range(0.4f, 1f);
            lineRenderer.SetPosition(i, pos);
        }   
    }
}

