using UnityEngine;
using UnityEngine.UI;
public class ColorPickerControl : MonoBehaviour
{
    public float currentHue, currentSat, currentVal;
    [SerializeField]
    private RawImage hueImage, satValImage, outputImage;

    [SerializeField]
    private Slider hueSlider;
    private Texture2D hueTextute, svTexture, outputTexture;
    [HideInInspector]
    public Color currentColor;

    void Start()
    {
        CreateHueImage();
        CreateSVImage();
        CreateOutputImage();
        UpdateOutputImage();
    }
    void CreateHueImage()
    {
        hueTextute = new(1, 16)
        {
            wrapMode = TextureWrapMode.Clamp,
            name = "HueTexture"
        };

        for (int i = 0; i < hueTextute.height; i++)
        {
            hueTextute.SetPixel(0, i, Color.HSVToRGB((float)i / hueTextute.height, 1, 0.95f));
        }

        hueTextute.Apply();

        currentHue = 0;
        hueImage.texture = hueTextute;
    }

    void CreateSVImage()
    {
        svTexture = new(16, 16);
        svTexture.wrapMode = TextureWrapMode.Clamp;
        svTexture.name = "SatValTexture";
        for (int y = 0; y < svTexture.height; y++)
        {
            for (int x = 0; x < svTexture.width; x++)
            {
                svTexture.SetPixel(x, y, Color.HSVToRGB(currentHue, (float)x / svTexture.width, (float)y / svTexture.height));
            }   
        }
        svTexture.Apply();
        currentSat = 0;
        currentVal = 1;

        satValImage.texture = svTexture;
    }
    
    void CreateOutputImage()
    {
        outputTexture = new Texture2D(1, 16)
        {
            wrapMode = TextureWrapMode.Clamp,
            name = "OutputTexture"
        };
        currentColor = Color.HSVToRGB(currentHue, currentSat, currentVal);
        for (int i = 0; i < outputTexture.height; i++)
        {
            outputTexture.SetPixel(0, i, currentColor);
        }
        outputTexture.Apply();
        outputImage.texture = outputTexture;
    }

    void UpdateOutputImage()
    {
        currentColor = Color.HSVToRGB(currentHue, currentSat, currentVal);
        for (int i = 0; i < outputTexture.height; i++)
        {
            outputTexture.SetPixel(0, i, currentColor);
        }
        outputTexture.Apply();
    }

    public void SetSV(float sat, float val)
    {
        currentSat = sat;
        currentVal = val;
        UpdateOutputImage();
    }

    public void UpdateSVImage()
    {
        currentHue = hueSlider.value;

        for (int y = 0; y < svTexture.height; y++)
        {
            for (int x = 0; x < svTexture.width; x++)
            {
                svTexture.SetPixel(x, y, Color.HSVToRGB(currentHue, (float)x / svTexture.width, (float)y / svTexture.height));
            }
        }
        svTexture.Apply();
        UpdateOutputImage();
    }
}
