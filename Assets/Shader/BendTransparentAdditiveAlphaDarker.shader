Shader "Bend/Particle (Additive, Alpha Darkening)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" { }
 _TintColor ("Tint Color (RGB, A reduces background)", Color) = (1,1,1,1)
 _ColorMultiplier ("Color Multiplier", Float) = 2
}
SubShader { 
 Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
  ZWrite Off
  Blend One OneMinusSrcAlpha
  GpuProgramID 12185
Program "vp" {
SubProgram "gles " {

					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec4 _glesColor;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform lowp vec4 _SkyGradientTopColor;
					uniform lowp vec4 _SkyGradientBottomColor;
					uniform lowp vec4 _FogSilhouetteColor;
					uniform lowp float _SkyGradientOffset;
					uniform highp vec2 _Distort;
					uniform highp vec4 _MainTex_ST;
					varying lowp vec4 xlv_COLOR;
					varying highp vec2 xlv_TEXCOORD0;
					varying lowp vec4 xlv_TEXCOORD1;
					void main ()
					{
					  lowp float screenPosY_1;
					  highp vec4 tmpvar_2;
					  lowp vec4 tmpvar_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  tmpvar_2.zw = tmpvar_4.zw;
					  tmpvar_2.x = (tmpvar_4.x + ((tmpvar_4.z * tmpvar_4.z) * _Distort.x));
					  tmpvar_2.y = (tmpvar_4.y + ((tmpvar_4.z * tmpvar_4.z) * _Distort.y));
					  highp float tmpvar_5;
					  tmpvar_5 = (tmpvar_2.y / tmpvar_4.w);
					  screenPosY_1 = tmpvar_5;
					  tmpvar_3.xyz = mix (_SkyGradientBottomColor.xyz, _SkyGradientTopColor.xyz, vec3(clamp ((
					    (screenPosY_1 - _SkyGradientOffset)
					   / 
					    (1.0 - _SkyGradientOffset)
					  ), 0.0, 1.0)));
					  lowp float tmpvar_6;
					  highp float tmpvar_7;
					  tmpvar_7 = clamp (((1100.0 - tmpvar_4.w) / 300.0), 0.0, 1.0);
					  tmpvar_6 = tmpvar_7;
					  tmpvar_3.xyz = mix (tmpvar_3.xyz, _FogSilhouetteColor.xyz, vec3(tmpvar_6));
					  highp float tmpvar_8;
					  tmpvar_8 = clamp (((800.0 - tmpvar_4.w) / 500.0), 0.0, 1.0);
					  tmpvar_3.w = tmpvar_8;
					  gl_Position = tmpvar_2;
					  xlv_COLOR = _glesColor;
					  xlv_TEXCOORD0 = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  xlv_TEXCOORD1 = tmpvar_3;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform sampler2D _MainTex;
					uniform lowp vec4 _TintColor;
					uniform highp float _ColorMultiplier;
					varying lowp vec4 xlv_COLOR;
					varying highp vec2 xlv_TEXCOORD0;
					void main ()
					{
					  mediump vec4 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = (texture2D (_MainTex, xlv_TEXCOORD0) * xlv_COLOR);
					  c_1 = tmpvar_2;
					  c_1.xyz = ((_ColorMultiplier * _TintColor.xyz) * c_1.xyz);
					  c_1.w = (c_1.w * _TintColor.w);
					  gl_FragData[0] = c_1;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "FOG_OFF" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec4 _glesColor;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform lowp vec4 _FogSilhouetteColor;
					uniform highp vec2 _Distort;
					uniform highp vec4 _MainTex_ST;
					varying lowp vec4 xlv_COLOR;
					varying highp vec2 xlv_TEXCOORD0;
					varying lowp vec4 xlv_TEXCOORD1;
					void main ()
					{
					  highp vec4 tmpvar_1;
					  lowp vec4 tmpvar_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = (glstate_matrix_mvp * _glesVertex);
					  tmpvar_1.zw = tmpvar_3.zw;
					  tmpvar_1.x = (tmpvar_3.x + ((tmpvar_3.z * tmpvar_3.z) * _Distort.x));
					  tmpvar_1.y = (tmpvar_3.y + ((tmpvar_3.z * tmpvar_3.z) * _Distort.y));
					  tmpvar_2.xyz = _FogSilhouetteColor.xyz;
					  highp float tmpvar_4;
					  tmpvar_4 = clamp (((800.0 - tmpvar_3.w) / 500.0), 0.0, 1.0);
					  tmpvar_2.w = tmpvar_4;
					  gl_Position = tmpvar_1;
					  xlv_COLOR = _glesColor;
					  xlv_TEXCOORD0 = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  xlv_TEXCOORD1 = tmpvar_2;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform sampler2D _MainTex;
					uniform lowp vec4 _TintColor;
					uniform highp float _ColorMultiplier;
					varying lowp vec4 xlv_COLOR;
					varying highp vec2 xlv_TEXCOORD0;
					void main ()
					{
					  mediump vec4 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = (texture2D (_MainTex, xlv_TEXCOORD0) * xlv_COLOR);
					  c_1 = tmpvar_2;
					  c_1.xyz = ((_ColorMultiplier * _TintColor.xyz) * c_1.xyz);
					  c_1.w = (c_1.w * _TintColor.w);
					  gl_FragData[0] = c_1;
					}
					
					
					#endif
}
}
Program "fp" {
SubProgram "gles " {

}
SubProgram "gles " {
Keywords { "FOG_OFF" }
					
}
}
 }
}
}