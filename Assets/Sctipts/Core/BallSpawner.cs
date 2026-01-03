using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballCirclePrefab; 
    public enum ColliderType { Circle, Polygon }

    [System.Serializable]
    public struct BallData
    {
        public string name;
        public ColliderType colliderType;
        public Sprite open;   
        public Sprite closed;
        public Color particleColor;
        [Header("Только для Полигонов")]
        public GameObject polygonPrefab; 
    }
    public BallData[] allBallTypes;
    public GameObject SpawnBall(int typeIndex, Vector2 position)
    {
        if (typeIndex >= allBallTypes.Length) return null;
        
        BallData data = allBallTypes[typeIndex];
        GameObject newBall;
        bool isCircle = (data.colliderType == ColliderType.Circle);
        if (isCircle)
        {
            newBall = Instantiate(ballCirclePrefab, position, Quaternion.identity);
            SpriteRenderer sr = newBall.GetComponent<SpriteRenderer>();
            sr.sprite = data.open;
            
            CircleCollider2D circle = newBall.GetComponent<CircleCollider2D>();
            if (circle != null) circle.radius = sr.sprite.bounds.extents.x;
        }
        else
        {
            if (data.polygonPrefab == null) return null;
            newBall = Instantiate(data.polygonPrefab, position, Quaternion.identity);
        }
        ItemBase item = newBall.GetComponent<ItemBase>();
        if (item != null)
        {
            item.typeIndex = typeIndex;
            item.eyeOpenSprite = data.open;
            item.eyeClosedSprite = data.closed;
            item.myColor = data.particleColor;
        }
        SpriteRenderer ballSr = newBall.GetComponent<SpriteRenderer>();
        if (ballSr != null && ballSr.sprite == null) 
        {
            ballSr.sprite = data.open;
        }
        float s = 0.3f + (typeIndex * 0.08f);
        newBall.transform.localScale = new Vector3(s, s, 1f);
        return newBall;
    }
}