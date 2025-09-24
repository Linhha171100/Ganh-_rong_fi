using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(RawImage))]
public class RoundedRawImage : MonoBehaviour
{
    [Header("Rounded Settings")]
    [Range(0, 1f)] 
    [Tooltip("0 = góc vuông, 1 = hình tròn hoàn hảo")]
    public float radius = 0.5f;
    
    [Header("Circle Minimap")]
    [Tooltip("Tự động làm thành hình tròn hoàn hảo")]
    public bool makeCircle = true;
    
    [Header("Border")]
    [Range(0, 0.1f)]
    public float borderWidth = 0.02f;
    public Color borderColor = Color.white;

    private Material roundedMat;
    private RawImage rawImage;

    void OnEnable()
    {
        rawImage = GetComponent<RawImage>();
        CreateMaterial();
        UpdateMaterial();
    }

    void Update()
    {
        UpdateMaterial();
    }

    void CreateMaterial()
    {
        if (roundedMat == null)
        {
            // Tạo shader tùy chỉnh cho RawImage
            string shaderCode = @"
Shader ""UI/RoundedRawImage""
{
    Properties
    {
        _MainTex (""Texture"", 2D) = ""white"" {}
        _Radius (""Radius"", Range(0, 1)) = 0.5
        _BorderWidth (""Border Width"", Range(0, 0.1)) = 0.02
        _BorderColor (""Border Color"", Color) = (1,1,1,1)
    }
    
    SubShader
    {
        Tags { ""Queue""=""Transparent"" ""RenderType""=""Transparent"" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        ZTest Always
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""UnityCG.cginc""
            
            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            sampler2D _MainTex;
            float _Radius;
            float _BorderWidth;
            fixed4 _BorderColor;
            
            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                float2 center = float2(0.5, 0.5);
                float2 pos = i.uv - center;
                
                // Tính khoảng cách từ center
                float dist = length(pos);
                
                // Tính alpha dựa trên radius
                float alpha = 1.0;
                if (_Radius > 0)
                {
                    float edge = _Radius * 0.5;
                    alpha = 1.0 - smoothstep(edge - 0.01, edge, dist);
                }
                
                // Tính border
                float borderAlpha = 1.0;
                if (_BorderWidth > 0 && _Radius > 0)
                {
                    float outerEdge = _Radius * 0.5;
                    float innerEdge = outerEdge - _BorderWidth;
                    
                    // Nếu trong vùng border
                    if (dist > innerEdge && dist < outerEdge)
                    {
                        fixed4 tex = tex2D(_MainTex, i.uv);
                        fixed4 border = _BorderColor;
                        return fixed4(border.rgb, alpha * border.a * i.color.a);
                    }
                }
                
                // Texture chính
                fixed4 color = tex2D(_MainTex, i.uv);
                return fixed4(color.rgb, color.a * alpha * i.color.a);
            }
            ENDCG
        }
    }
}";
            
            // Tạo shader từ code
            Shader shader = Shader.Find("UI/RoundedRawImage");
            if (shader == null)
            {
                // Nếu shader không tồn tại, tạo material với shader mặc định và log warning
                Debug.LogWarning("RoundedRawImage: Shader 'UI/RoundedRawImage' không tìm thấy. Sử dụng UI/Default.");
                shader = Shader.Find("UI/Default");
            }
            
            if (shader != null)
            {
                roundedMat = new Material(shader);
            }
        }
        
        if (roundedMat != null && rawImage != null)
        {
            rawImage.material = roundedMat;
        }
    }

    void UpdateMaterial()
    {
        if (roundedMat != null)
        {
            float finalRadius = makeCircle ? 1f : radius;
            roundedMat.SetFloat("_Radius", finalRadius);
            roundedMat.SetFloat("_BorderWidth", borderWidth);
            roundedMat.SetColor("_BorderColor", borderColor);
        }
    }

    void OnValidate()
    {
        if (Application.isPlaying)
        {
            UpdateMaterial();
        }
    }

    void OnDestroy()
    {
        if (roundedMat != null)
        {
            if (Application.isPlaying)
                Destroy(roundedMat);
            else
                DestroyImmediate(roundedMat);
        }
    }
}