
using UnityEngine;

public class FractalGenerator : MonoBehaviour
{
    [SerializeField] GameObject trianglePrefab;
    [SerializeField] int cycles = 3;
    [SerializeField] float size = 4f;

    void Start()
    {
        CreateFractal(Vector3.zero, size, cycles);
    }

    void CreateFractal(Vector3 position, float currentSize, int depth)
    {
        if (depth == 0)
        {
            GameObject triangle = Instantiate(trianglePrefab, transform);

            triangle.transform.localPosition = position;
            triangle.transform.localScale = Vector3.one * currentSize;

            SpriteRenderer sprite = triangle.GetComponentInChildren<SpriteRenderer>();
            sprite.color = Color.white;

            return;
        }

        float newSize = currentSize / 2f;
        float height = currentSize * 0.866f;

        Vector3 top = position + new Vector3(0, height / 3f, 0);

        Vector3 left = position + new Vector3(-currentSize / 4f, -height / 6f, 0);

        Vector3 right = position + new Vector3(currentSize / 4f, -height / 6f, 0);

        CreateFractal(top, newSize, depth - 1);
        CreateFractal(left, newSize, depth - 1);
        CreateFractal(right, newSize, depth - 1);
    }
}
