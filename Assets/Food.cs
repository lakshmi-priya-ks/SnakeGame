using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Food : MonoBehaviour
{
    public Collider2D FoodGridArea;
    private Snake snake;

    private void Awake()
    {
        // Automatically finds the Snake script in your scene
        snake = Object.FindFirstObjectByType<Snake>();
    }

    private void Start()
    {
        // Spawns the first piece of food when the game starts
        RandomizePosition();
    }

    public void RandomizePosition()
    {
        if (FoodGridArea == null) 
        {
            Debug.LogError("FoodGridArea is MISSING in the Inspector! Drag your FoodGridArea object into the slot.");
            return;
        }

        Bounds bounds = FoodGridArea.bounds;

        // Pick a random point within the bounds, offset by 1 to avoid spawning INSIDE the walls
        int x = Mathf.RoundToInt(Random.Range(bounds.min.x + 1, bounds.max.x - 1));
        int y = Mathf.RoundToInt(Random.Range(bounds.min.y + 1, bounds.max.y - 1));

        // Prevent spawning directly on the snake's current position
        int attempts = 0;
        while (snake != null && snake.Occupies(x, y) && attempts < 100)
        {
            x = Mathf.RoundToInt(Random.Range(bounds.min.x + 1, bounds.max.x - 1));
            y = Mathf.RoundToInt(Random.Range(bounds.min.y + 1, bounds.max.y - 1));
            attempts++;
        }

        transform.position = new Vector3(x, y, 0f);
        Debug.Log("Food moved to: " + transform.position); 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Triggers teleportation if hit by Snake (tagged Player)
        if (other.CompareTag("Player") || other.gameObject.name.Contains("Snake"))
        {
            RandomizePosition();
        }
    }
}