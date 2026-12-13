
using UnityEngine;

public class FractalGenerator : MonoBehaviour
{
    [SerializeField] GameObject cubePrefab;
    [SerializeField] int cycles = 3;
    [SerializeField] float size = 1f;

    int oldCycles;
    Transform fractalParent;

    void Start()
    {
        GameObject parent = new GameObject("Fractal");
        fractalParent = parent.transform;
        fractalParent.SetParent(transform);

        oldCycles = cycles;

        GenerateFractal();
    }

    void Update()
    {
        if (cycles != oldCycles)
        {
            oldCycles = cycles;
            GenerateFractal();
        }
    }

    void GenerateFractal()
    {
        foreach (Transform child in fractalParent)
        {
            Destroy(child.gameObject);
        }

        CreateFractal(Vector3.zero, size, cycles);
    }

    void CreateFractal(Vector3 position, float currentSize, int depth)
    {
        if (depth <= 0)
            return;

        GameObject cube = Instantiate(cubePrefab, fractalParent);
        cube.transform.localPosition = position;
        cube.transform.localScale = Vector3.one * currentSize;

        float newSize = currentSize / 2f;
        float offset = currentSize / 2f;

        CreateFractal(position + Vector3.right * offset, newSize, depth - 1);
        CreateFractal(position + Vector3.left * offset, newSize, depth - 1);
        CreateFractal(position + Vector3.up * offset, newSize, depth - 1);
        CreateFractal(position + Vector3.down * offset, newSize, depth - 1);
        CreateFractal(position + Vector3.forward * offset, newSize, depth - 1);
        CreateFractal(position + Vector3.back * offset, newSize, depth - 1);
    }
}
