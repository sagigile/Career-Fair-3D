using UnityEngine;

// Makes the objects of the world from Unity's basic shapes, so the game needs no art files.
// It has no state: only helper functions.
public static class Props
{
    private static readonly Color TreeTrunk = new Color(0.4f, 0.26f, 0.13f);
    private static readonly Color TreeLeaves = new Color(0.12f, 0.45f, 0.18f);
    private static readonly Color BoothWall = new Color(0.85f, 0.8f, 0.7f);
    private static readonly Color BoothRoof = new Color(0.75f, 0.2f, 0.2f);

    public static GameObject CreateTree(Transform parent, Vector3 position, float cellSize, Material lit)
    {
        GameObject root = CreateRoot("Tree", parent, position, new Vector3(cellSize * 0.9f, 4f, cellSize * 0.9f), 2f);
        AddShape(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 1f, 0f), new Vector3(0.5f, 1f, 0.5f), TreeTrunk, lit);
        AddShape(root.transform, PrimitiveType.Sphere, new Vector3(0f, 3f, 0f), new Vector3(2.2f, 2.2f, 2.2f), TreeLeaves, lit);
        return root;
    }

    public static GameObject CreateBooth(Transform parent, Vector3 position, float cellSize, Material lit)
    {
        GameObject root = CreateRoot("Booth", parent, position, new Vector3(cellSize * 0.9f, 3f, cellSize * 0.9f), 1.5f);
        AddShape(root.transform, PrimitiveType.Cube, new Vector3(0f, 1f, 0f), new Vector3(cellSize * 0.85f, 2f, cellSize * 0.85f), BoothWall, lit);
        AddShape(root.transform, PrimitiveType.Cube, new Vector3(0f, 2.2f, 0f), new Vector3(cellSize * 1f, 0.4f, cellSize * 1f), BoothRoof, lit);
        return root;
    }

    // A yellow cube that floats and spins: one project to collect.
    public static GameObject CreateProject(Transform parent, Vector3 position, Material lit)
    {
        var root = new GameObject("Project");
        root.transform.SetParent(parent, false);
        root.transform.position = position + Vector3.up * 1.2f;
        AddShape(root.transform, PrimitiveType.Cube, Vector3.zero, Vector3.one * 0.9f, new Color(1f, 0.82f, 0.15f), lit);
        root.AddComponent<Spinner>();
        return root;
    }

    // A tall blue pillar that can be seen from far away: the job board.
    public static GameObject CreateBoard(Transform parent, Vector3 position, Material lit)
    {
        var root = new GameObject("Job Board");
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        AddShape(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 4f, 0f), new Vector3(1.2f, 4f, 1.2f), new Color(0.2f, 0.5f, 1f), lit);
        AddShape(root.transform, PrimitiveType.Cube, new Vector3(0f, 8.5f, 0f), new Vector3(3.2f, 1.6f, 0.3f), new Color(0.95f, 0.95f, 1f), lit);
        return root;
    }

    public static GameObject CreatePlayer(Vector3 position, Material lit)
    {
        var root = new GameObject("Player");
        root.transform.position = position;

        var controller = root.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.4f;
        controller.center = new Vector3(0f, 0.9f, 0f);
        controller.slopeLimit = 45f;
        controller.stepOffset = 0.4f;

        AddShape(root.transform, PrimitiveType.Capsule, new Vector3(0f, 0.9f, 0f), new Vector3(0.8f, 0.9f, 0.8f), new Color(0.25f, 0.6f, 1f), lit);
        // A small box in front shows which way the player faces.
        AddShape(root.transform, PrimitiveType.Cube, new Vector3(0f, 1.2f, 0.4f), new Vector3(0.3f, 0.25f, 0.3f), Color.white, lit);
        return root;
    }

    public static GameObject CreateChaser(Transform parent, Vector3 position, Material lit)
    {
        var root = new GameObject("Distraction");
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        AddShape(root.transform, PrimitiveType.Sphere, new Vector3(0f, 0.8f, 0f), Vector3.one * 1.4f, new Color(0.9f, 0.2f, 0.2f), lit);
        return root;
    }

    // An empty parent with a box collider that fills the whole square, so the player cannot squeeze between obstacles.
    private static GameObject CreateRoot(string name, Transform parent, Vector3 position, Vector3 colliderSize, float colliderHeightCenter)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        var box = root.AddComponent<BoxCollider>();
        box.size = colliderSize;
        box.center = new Vector3(0f, colliderHeightCenter, 0f);
        return root;
    }

    private static void AddShape(Transform parent, PrimitiveType type, Vector3 localPosition, Vector3 scale, Color color, Material lit)
    {
        GameObject shape = GameObject.CreatePrimitive(type);
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = localPosition;
        shape.transform.localScale = scale;

        // The shape is only a picture. Solid parts have their own collider on the parent.
        Object.Destroy(shape.GetComponent<Collider>());

        var material = new Material(lit);
        material.color = color;
        shape.GetComponent<Renderer>().material = material;
    }
}
