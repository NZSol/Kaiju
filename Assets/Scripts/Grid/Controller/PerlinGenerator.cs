using System.Collections.Generic;
using UnityEngine;


public class PerlinGenerator
{
    float offsetX, offsetY;
    float scale;

    public PerlinGenerator(float offsetX = 0, float offsetY = 0, float scale = 1)
    {
        this.offsetX = offsetX;
        this.offsetY = offsetY;
        this.scale = scale;
    }

    public Texture2D NoiseOnChange(int x,int y, float offsetX, float offsetY, float scale, Texture2D tex)
    {
        this.offsetX = offsetX;
        this.offsetY = offsetY;
        this.scale = scale;

        return GenerateBulkNoise(tex);

    }

    public float GenerateTargetedNoiseValue(Vector2Int x, Vector2Int y, float offsetX, float offsetY, float scale)
    {
        Vector2 coords = new Vector2((float)x.x / (x.y * scale + offsetX), (float)y.x / (y.y * scale + offsetY));
        float sample = Mathf.PerlinNoise(coords.x, coords.y);
        if (sample <= 0.33f)
            return 0;
        else if (sample >= 0.66f)
            return 2;
        else
            return 1;
    }

    public Texture2D GenerateBulkNoise(Texture2D texture)
    {
        List<float> samples = new List<float>();
        for (int x = 0; x < texture.width; x++)
        {
            for (int y = 0; y < texture.height; y++)
            {
                Vector2 coords = new Vector2((float)x / (texture.width * scale + offsetX), (float)y / (texture.height * scale + offsetY));
                float sample = Mathf.PerlinNoise(coords.x, coords.y);
                if (sample <= 0.33f)
                {
                    samples.Add(0);
                    sample = 0;
                }
                else if (sample >= 0.66f)
                {
                    samples.Add(1);
                    sample = 1;
                }
                else
                {
                    samples.Add(0.5f);
                    sample = 0.5f;
                }

                Color color = new(sample, sample, sample);
                texture.SetPixel(x, y, color);
            }
        }
        return texture;
    }
}