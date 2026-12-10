Shader "Bend/Particle (Additive, Alpha Darkening)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" { }
 _TintColor ("Tint Color (RGB, A reduces background)", Color) = (1,1,1,1)
 _ColorMultiplier ("Color Multiplier", Float) = 2
}
	//DummyShaderTextExporter
	
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200
		CGPROGRAM
#pragma surface surf Lambert
#pragma target 3.0
		sampler2D _MainTex;
		struct Input
		{
			float2 uv_MainTex;
		};
		void surf(Input IN, inout SurfaceOutput o)
		{
			float4 c = tex2D(_MainTex, IN.uv_MainTex);
			o.Albedo = c.rgb;
		}
		ENDCG
	}
}