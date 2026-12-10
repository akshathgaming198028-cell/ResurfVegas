Shader "Standard" {
Properties {
 _Color ("Color", Color) = (1,1,1,1)
 _MainTex ("Albedo", 2D) = "white" { }
 _Cutoff ("Alpha Cutoff", Range(0,1)) = 0.5
 _Glossiness ("Smoothness", Range(0,1)) = 0.5
[Gamma]  _Metallic ("Metallic", Range(0,1)) = 0
 _MetallicGlossMap ("Metallic", 2D) = "white" { }
 _BumpScale ("Scale", Float) = 1
 _BumpMap ("Normal Map", 2D) = "bump" { }
 _Parallax ("Height Scale", Range(0.005,0.08)) = 0.02
 _ParallaxMap ("Height Map", 2D) = "black" { }
 _OcclusionStrength ("Strength", Range(0,1)) = 1
 _OcclusionMap ("Occlusion", 2D) = "white" { }
 _EmissionColor ("Color", Color) = (0,0,0,1)
 _EmissionMap ("Emission", 2D) = "white" { }
 _DetailMask ("Detail Mask", 2D) = "white" { }
 _DetailAlbedoMap ("Detail Albedo x2", 2D) = "grey" { }
 _DetailNormalMapScale ("Scale", Float) = 1
 _DetailNormalMap ("Normal Map", 2D) = "bump" { }
[Enum(UV0,0,UV1,1)]  _UVSec ("UV Set for secondary textures", Float) = 0
[HideInInspector]  _Mode ("__mode", Float) = 0
[HideInInspector]  _SrcBlend ("__src", Float) = 1
[HideInInspector]  _DstBlend ("__dst", Float) = 0
[HideInInspector]  _ZWrite ("__zw", Float) = 1
}
SubShader { 
 LOD 300
 Tags { "RenderType"="Opaque" "PerformanceChecks"="False" }
 Pass {
  Name "FORWARD"
  Tags { "LIGHTMODE"="ForwardBase" "SHADOWSUPPORT"="true" "RenderType"="Opaque" "PerformanceChecks"="False" }
  ZWrite [_ZWrite]
  Blend [_SrcBlend] [_DstBlend]
  GpuProgramID 39223
Program "vp" {
}
Program "fp" {
}
 }
 Pass {
  Name "FORWARD_DELTA"
  Tags { "LIGHTMODE"="ForwardAdd" "SHADOWSUPPORT"="true" "RenderType"="Opaque" "PerformanceChecks"="False" }
  ZWrite Off
  Blend [_SrcBlend] One
  GpuProgramID 129312
Program "vp" {
}
Program "fp" {
}
 }
 Pass {
  Name "SHADOWCASTER"
  Tags { "LIGHTMODE"="SHADOWCASTER" "SHADOWSUPPORT"="true" "RenderType"="Opaque" "PerformanceChecks"="False" }
  GpuProgramID 147192
Program "vp" {
}
Program "fp" {
}
 }
}
SubShader { 
 LOD 150
 Tags { "RenderType"="Opaque" "PerformanceChecks"="False" }
 Pass {
  Name "FORWARD"
  Tags { "LIGHTMODE"="ForwardBase" "SHADOWSUPPORT"="true" "RenderType"="Opaque" "PerformanceChecks"="False" }
  ZWrite [_ZWrite]
  Blend [_SrcBlend] [_DstBlend]
  GpuProgramID 358221
Program "vp" {
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_13;
					  tmpvar_13 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_13;
					  highp vec3 norm_14;
					  norm_14 = tmpvar_1;
					  highp vec4 v_15;
					  v_15.x = _World2Object[0].x;
					  v_15.y = _World2Object[1].x;
					  v_15.z = _World2Object[2].x;
					  v_15.w = _World2Object[3].x;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].y;
					  v_16.y = _World2Object[1].y;
					  v_16.z = _World2Object[2].y;
					  v_16.w = _World2Object[3].y;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].z;
					  v_17.y = _World2Object[1].z;
					  v_17.z = _World2Object[2].z;
					  v_17.w = _World2Object[3].z;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = normalize(((
					    (v_15.xyz * norm_14.x)
					   + 
					    (v_16.xyz * norm_14.y)
					  ) + (v_17.xyz * norm_14.z)));
					  normalWorld_4 = tmpvar_18;
					  tmpvar_9.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  mediump vec4 ambientOrLightmapUV_19;
					  ambientOrLightmapUV_19.w = 0.0;
					  mediump vec4 tmpvar_20;
					  tmpvar_20.w = 1.0;
					  tmpvar_20.xyz = normalWorld_4;
					  mediump vec3 res_21;
					  mediump vec3 x_22;
					  x_22.x = dot (unity_SHAr, tmpvar_20);
					  x_22.y = dot (unity_SHAg, tmpvar_20);
					  x_22.z = dot (unity_SHAb, tmpvar_20);
					  mediump vec3 x1_23;
					  mediump vec4 tmpvar_24;
					  tmpvar_24 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_23.x = dot (unity_SHBr, tmpvar_24);
					  x1_23.y = dot (unity_SHBg, tmpvar_24);
					  x1_23.z = dot (unity_SHBb, tmpvar_24);
					  res_21 = (x_22 + (x1_23 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_21 = max (((1.055 * 
					    pow (max (res_21, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_19.xyz = max (vec3(0.0, 0.0, 0.0), res_21);
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_25;
					  x_25 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_9.w = ((x_25 * x_25) * (x_25 * x_25));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_19;
					  xlv_TEXCOORD4 = tmpvar_8;
					  xlv_TEXCOORD5 = tmpvar_9;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump float rl_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump vec3 tmpvar_4;
					  mediump vec3 tmpvar_5;
					  tmpvar_5 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic));
					  tmpvar_4 = (tmpvar_3 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_6;
					  tmpvar_6 = _LightColor0.xyz;
					  mediump float tmpvar_7;
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_7 = tmpvar_8.y;
					  rl_1 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_9;
					  tmpvar_9 = unity_SpecCube0_HDR;
					  mediump float tmpvar_10;
					  tmpvar_10 = (1.0 - _Glossiness);
					  mediump vec4 hdr_11;
					  hdr_11 = tmpvar_9;
					  mediump vec4 tmpvar_12;
					  tmpvar_12.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_12.w = ((tmpvar_10 * (1.7 - 
					    (0.7 * tmpvar_10)
					  )) * 6.0);
					  lowp vec4 tmpvar_13;
					  tmpvar_13 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_12.w);
					  mediump vec4 tmpvar_14;
					  tmpvar_14 = tmpvar_13;
					  mediump vec2 tmpvar_15;
					  tmpvar_15.x = ((rl_1 * rl_1) * (rl_1 * rl_1));
					  tmpvar_15.y = tmpvar_10;
					  lowp vec4 tmpvar_16;
					  tmpvar_16 = texture2D (unity_NHxRoughness, tmpvar_15);
					  mediump vec4 tmpvar_17;
					  tmpvar_17.w = 1.0;
					  tmpvar_17.xyz = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_7)
					   * tmpvar_4) + (
					    (((tmpvar_14.w * hdr_11.x) * tmpvar_14.xyz) * tmpvar_7)
					   * 
					    mix (tmpvar_5, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_4 + 
					    ((tmpvar_16.w * 16.0) * tmpvar_5)
					  ) * (tmpvar_6 * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  mediump vec4 xlat_varoutput_18;
					  xlat_varoutput_18.xyz = tmpvar_17.xyz;
					  xlat_varoutput_18.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_18;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_10.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  mediump vec4 ambientOrLightmapUV_20;
					  ambientOrLightmapUV_20.w = 0.0;
					  mediump vec4 tmpvar_21;
					  tmpvar_21.w = 1.0;
					  tmpvar_21.xyz = normalWorld_4;
					  mediump vec3 res_22;
					  mediump vec3 x_23;
					  x_23.x = dot (unity_SHAr, tmpvar_21);
					  x_23.y = dot (unity_SHAg, tmpvar_21);
					  x_23.z = dot (unity_SHAb, tmpvar_21);
					  mediump vec3 x1_24;
					  mediump vec4 tmpvar_25;
					  tmpvar_25 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_24.x = dot (unity_SHBr, tmpvar_25);
					  x1_24.y = dot (unity_SHBg, tmpvar_25);
					  x1_24.z = dot (unity_SHBb, tmpvar_25);
					  res_22 = (x_23 + (x1_24 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_22 = max (((1.055 * 
					    pow (max (res_22, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_20.xyz = max (vec3(0.0, 0.0, 0.0), res_22);
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_26;
					  x_26 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_10.w = ((x_26 * x_26) * (x_26 * x_26));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_20;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_9;
					  xlv_TEXCOORD5 = tmpvar_10;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform mediump vec4 _LightShadowData;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump float rl_1;
					  mediump float atten_2;
					  lowp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_4;
					  tmpvar_4 = (_Color.xyz * tmpvar_3.xyz);
					  mediump vec3 tmpvar_5;
					  mediump vec3 tmpvar_6;
					  tmpvar_6 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_4, vec3(_Metallic));
					  tmpvar_5 = (tmpvar_4 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = _LightColor0.xyz;
					  lowp float tmpvar_8;
					  highp float tmpvar_9;
					  tmpvar_9 = max (float((texture2DProj (_ShadowMapTexture, xlv_TEXCOORD3).x > 
					    (xlv_TEXCOORD3.z / xlv_TEXCOORD3.w)
					  )), _LightShadowData.x);
					  tmpvar_8 = tmpvar_9;
					  atten_2 = tmpvar_8;
					  mediump float tmpvar_10;
					  lowp vec4 tmpvar_11;
					  tmpvar_11 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_10 = tmpvar_11.y;
					  rl_1 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_12;
					  tmpvar_12 = unity_SpecCube0_HDR;
					  mediump float tmpvar_13;
					  tmpvar_13 = (1.0 - _Glossiness);
					  mediump vec4 hdr_14;
					  hdr_14 = tmpvar_12;
					  mediump vec4 tmpvar_15;
					  tmpvar_15.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_15.w = ((tmpvar_13 * (1.7 - 
					    (0.7 * tmpvar_13)
					  )) * 6.0);
					  lowp vec4 tmpvar_16;
					  tmpvar_16 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_15.w);
					  mediump vec4 tmpvar_17;
					  tmpvar_17 = tmpvar_16;
					  mediump vec2 tmpvar_18;
					  tmpvar_18.x = ((rl_1 * rl_1) * (rl_1 * rl_1));
					  tmpvar_18.y = tmpvar_13;
					  lowp vec4 tmpvar_19;
					  tmpvar_19 = texture2D (unity_NHxRoughness, tmpvar_18);
					  mediump vec4 tmpvar_20;
					  tmpvar_20.w = 1.0;
					  tmpvar_20.xyz = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_10)
					   * tmpvar_5) + (
					    (((tmpvar_17.w * hdr_14.x) * tmpvar_17.xyz) * tmpvar_10)
					   * 
					    mix (tmpvar_6, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_5 + 
					    ((tmpvar_19.w * 16.0) * tmpvar_6)
					  ) * (
					    (tmpvar_7 * atten_2)
					   * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  mediump vec4 xlat_varoutput_21;
					  xlat_varoutput_21.xyz = tmpvar_20.xyz;
					  xlat_varoutput_21.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_21;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "VERTEXLIGHT_ON" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 unity_4LightPosX0;
					uniform highp vec4 unity_4LightPosY0;
					uniform highp vec4 unity_4LightPosZ0;
					uniform mediump vec4 unity_4LightAtten0;
					uniform mediump vec4 unity_LightColor[8];
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_13;
					  tmpvar_13 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_13;
					  highp vec3 norm_14;
					  norm_14 = tmpvar_1;
					  highp vec4 v_15;
					  v_15.x = _World2Object[0].x;
					  v_15.y = _World2Object[1].x;
					  v_15.z = _World2Object[2].x;
					  v_15.w = _World2Object[3].x;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].y;
					  v_16.y = _World2Object[1].y;
					  v_16.z = _World2Object[2].y;
					  v_16.w = _World2Object[3].y;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].z;
					  v_17.y = _World2Object[1].z;
					  v_17.z = _World2Object[2].z;
					  v_17.w = _World2Object[3].z;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = normalize(((
					    (v_15.xyz * norm_14.x)
					   + 
					    (v_16.xyz * norm_14.y)
					  ) + (v_17.xyz * norm_14.z)));
					  normalWorld_4 = tmpvar_18;
					  tmpvar_9.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  mediump vec4 ambientOrLightmapUV_19;
					  ambientOrLightmapUV_19.w = 0.0;
					  highp vec3 lightColor0_20;
					  lightColor0_20 = unity_LightColor[0].xyz;
					  highp vec3 lightColor1_21;
					  lightColor1_21 = unity_LightColor[1].xyz;
					  highp vec3 lightColor2_22;
					  lightColor2_22 = unity_LightColor[2].xyz;
					  highp vec3 lightColor3_23;
					  lightColor3_23 = unity_LightColor[3].xyz;
					  highp vec4 lightAttenSq_24;
					  lightAttenSq_24 = unity_4LightAtten0;
					  highp vec3 normal_25;
					  normal_25 = normalWorld_4;
					  highp vec3 col_26;
					  highp vec4 ndotl_27;
					  highp vec4 lengthSq_28;
					  highp vec4 tmpvar_29;
					  tmpvar_29 = (unity_4LightPosX0 - tmpvar_10.x);
					  highp vec4 tmpvar_30;
					  tmpvar_30 = (unity_4LightPosY0 - tmpvar_10.y);
					  highp vec4 tmpvar_31;
					  tmpvar_31 = (unity_4LightPosZ0 - tmpvar_10.z);
					  lengthSq_28 = (tmpvar_29 * tmpvar_29);
					  lengthSq_28 = (lengthSq_28 + (tmpvar_30 * tmpvar_30));
					  lengthSq_28 = (lengthSq_28 + (tmpvar_31 * tmpvar_31));
					  ndotl_27 = (tmpvar_29 * normal_25.x);
					  ndotl_27 = (ndotl_27 + (tmpvar_30 * normal_25.y));
					  ndotl_27 = (ndotl_27 + (tmpvar_31 * normal_25.z));
					  highp vec4 tmpvar_32;
					  tmpvar_32 = max (vec4(0.0, 0.0, 0.0, 0.0), (ndotl_27 * inversesqrt(lengthSq_28)));
					  ndotl_27 = tmpvar_32;
					  highp vec4 tmpvar_33;
					  tmpvar_33 = (tmpvar_32 * (1.0/((1.0 + 
					    (lengthSq_28 * lightAttenSq_24)
					  ))));
					  col_26 = (lightColor0_20 * tmpvar_33.x);
					  col_26 = (col_26 + (lightColor1_21 * tmpvar_33.y));
					  col_26 = (col_26 + (lightColor2_22 * tmpvar_33.z));
					  col_26 = (col_26 + (lightColor3_23 * tmpvar_33.w));
					  ambientOrLightmapUV_19.xyz = col_26;
					  mediump vec4 tmpvar_34;
					  tmpvar_34.w = 1.0;
					  tmpvar_34.xyz = normalWorld_4;
					  mediump vec3 res_35;
					  mediump vec3 x_36;
					  x_36.x = dot (unity_SHAr, tmpvar_34);
					  x_36.y = dot (unity_SHAg, tmpvar_34);
					  x_36.z = dot (unity_SHAb, tmpvar_34);
					  mediump vec3 x1_37;
					  mediump vec4 tmpvar_38;
					  tmpvar_38 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_37.x = dot (unity_SHBr, tmpvar_38);
					  x1_37.y = dot (unity_SHBg, tmpvar_38);
					  x1_37.z = dot (unity_SHBb, tmpvar_38);
					  res_35 = (x_36 + (x1_37 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_35 = max (((1.055 * 
					    pow (max (res_35, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_19.xyz = (ambientOrLightmapUV_19.xyz + max (vec3(0.0, 0.0, 0.0), res_35));
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_39;
					  x_39 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_9.w = ((x_39 * x_39) * (x_39 * x_39));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_19;
					  xlv_TEXCOORD4 = tmpvar_8;
					  xlv_TEXCOORD5 = tmpvar_9;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump float rl_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump vec3 tmpvar_4;
					  mediump vec3 tmpvar_5;
					  tmpvar_5 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic));
					  tmpvar_4 = (tmpvar_3 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_6;
					  tmpvar_6 = _LightColor0.xyz;
					  mediump float tmpvar_7;
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_7 = tmpvar_8.y;
					  rl_1 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_9;
					  tmpvar_9 = unity_SpecCube0_HDR;
					  mediump float tmpvar_10;
					  tmpvar_10 = (1.0 - _Glossiness);
					  mediump vec4 hdr_11;
					  hdr_11 = tmpvar_9;
					  mediump vec4 tmpvar_12;
					  tmpvar_12.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_12.w = ((tmpvar_10 * (1.7 - 
					    (0.7 * tmpvar_10)
					  )) * 6.0);
					  lowp vec4 tmpvar_13;
					  tmpvar_13 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_12.w);
					  mediump vec4 tmpvar_14;
					  tmpvar_14 = tmpvar_13;
					  mediump vec2 tmpvar_15;
					  tmpvar_15.x = ((rl_1 * rl_1) * (rl_1 * rl_1));
					  tmpvar_15.y = tmpvar_10;
					  lowp vec4 tmpvar_16;
					  tmpvar_16 = texture2D (unity_NHxRoughness, tmpvar_15);
					  mediump vec4 tmpvar_17;
					  tmpvar_17.w = 1.0;
					  tmpvar_17.xyz = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_7)
					   * tmpvar_4) + (
					    (((tmpvar_14.w * hdr_11.x) * tmpvar_14.xyz) * tmpvar_7)
					   * 
					    mix (tmpvar_5, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_4 + 
					    ((tmpvar_16.w * 16.0) * tmpvar_5)
					  ) * (tmpvar_6 * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  mediump vec4 xlat_varoutput_18;
					  xlat_varoutput_18.xyz = tmpvar_17.xyz;
					  xlat_varoutput_18.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_18;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "VERTEXLIGHT_ON" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 unity_4LightPosX0;
					uniform highp vec4 unity_4LightPosY0;
					uniform highp vec4 unity_4LightPosZ0;
					uniform mediump vec4 unity_4LightAtten0;
					uniform mediump vec4 unity_LightColor[8];
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_10.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  mediump vec4 ambientOrLightmapUV_20;
					  ambientOrLightmapUV_20.w = 0.0;
					  highp vec3 lightColor0_21;
					  lightColor0_21 = unity_LightColor[0].xyz;
					  highp vec3 lightColor1_22;
					  lightColor1_22 = unity_LightColor[1].xyz;
					  highp vec3 lightColor2_23;
					  lightColor2_23 = unity_LightColor[2].xyz;
					  highp vec3 lightColor3_24;
					  lightColor3_24 = unity_LightColor[3].xyz;
					  highp vec4 lightAttenSq_25;
					  lightAttenSq_25 = unity_4LightAtten0;
					  highp vec3 normal_26;
					  normal_26 = normalWorld_4;
					  highp vec3 col_27;
					  highp vec4 ndotl_28;
					  highp vec4 lengthSq_29;
					  highp vec4 tmpvar_30;
					  tmpvar_30 = (unity_4LightPosX0 - tmpvar_11.x);
					  highp vec4 tmpvar_31;
					  tmpvar_31 = (unity_4LightPosY0 - tmpvar_11.y);
					  highp vec4 tmpvar_32;
					  tmpvar_32 = (unity_4LightPosZ0 - tmpvar_11.z);
					  lengthSq_29 = (tmpvar_30 * tmpvar_30);
					  lengthSq_29 = (lengthSq_29 + (tmpvar_31 * tmpvar_31));
					  lengthSq_29 = (lengthSq_29 + (tmpvar_32 * tmpvar_32));
					  ndotl_28 = (tmpvar_30 * normal_26.x);
					  ndotl_28 = (ndotl_28 + (tmpvar_31 * normal_26.y));
					  ndotl_28 = (ndotl_28 + (tmpvar_32 * normal_26.z));
					  highp vec4 tmpvar_33;
					  tmpvar_33 = max (vec4(0.0, 0.0, 0.0, 0.0), (ndotl_28 * inversesqrt(lengthSq_29)));
					  ndotl_28 = tmpvar_33;
					  highp vec4 tmpvar_34;
					  tmpvar_34 = (tmpvar_33 * (1.0/((1.0 + 
					    (lengthSq_29 * lightAttenSq_25)
					  ))));
					  col_27 = (lightColor0_21 * tmpvar_34.x);
					  col_27 = (col_27 + (lightColor1_22 * tmpvar_34.y));
					  col_27 = (col_27 + (lightColor2_23 * tmpvar_34.z));
					  col_27 = (col_27 + (lightColor3_24 * tmpvar_34.w));
					  ambientOrLightmapUV_20.xyz = col_27;
					  mediump vec4 tmpvar_35;
					  tmpvar_35.w = 1.0;
					  tmpvar_35.xyz = normalWorld_4;
					  mediump vec3 res_36;
					  mediump vec3 x_37;
					  x_37.x = dot (unity_SHAr, tmpvar_35);
					  x_37.y = dot (unity_SHAg, tmpvar_35);
					  x_37.z = dot (unity_SHAb, tmpvar_35);
					  mediump vec3 x1_38;
					  mediump vec4 tmpvar_39;
					  tmpvar_39 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_38.x = dot (unity_SHBr, tmpvar_39);
					  x1_38.y = dot (unity_SHBg, tmpvar_39);
					  x1_38.z = dot (unity_SHBb, tmpvar_39);
					  res_36 = (x_37 + (x1_38 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_36 = max (((1.055 * 
					    pow (max (res_36, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_20.xyz = (ambientOrLightmapUV_20.xyz + max (vec3(0.0, 0.0, 0.0), res_36));
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_40;
					  x_40 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_10.w = ((x_40 * x_40) * (x_40 * x_40));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_20;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_9;
					  xlv_TEXCOORD5 = tmpvar_10;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform mediump vec4 _LightShadowData;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump float rl_1;
					  mediump float atten_2;
					  lowp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_4;
					  tmpvar_4 = (_Color.xyz * tmpvar_3.xyz);
					  mediump vec3 tmpvar_5;
					  mediump vec3 tmpvar_6;
					  tmpvar_6 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_4, vec3(_Metallic));
					  tmpvar_5 = (tmpvar_4 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = _LightColor0.xyz;
					  lowp float tmpvar_8;
					  highp float tmpvar_9;
					  tmpvar_9 = max (float((texture2DProj (_ShadowMapTexture, xlv_TEXCOORD3).x > 
					    (xlv_TEXCOORD3.z / xlv_TEXCOORD3.w)
					  )), _LightShadowData.x);
					  tmpvar_8 = tmpvar_9;
					  atten_2 = tmpvar_8;
					  mediump float tmpvar_10;
					  lowp vec4 tmpvar_11;
					  tmpvar_11 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_10 = tmpvar_11.y;
					  rl_1 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_12;
					  tmpvar_12 = unity_SpecCube0_HDR;
					  mediump float tmpvar_13;
					  tmpvar_13 = (1.0 - _Glossiness);
					  mediump vec4 hdr_14;
					  hdr_14 = tmpvar_12;
					  mediump vec4 tmpvar_15;
					  tmpvar_15.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_15.w = ((tmpvar_13 * (1.7 - 
					    (0.7 * tmpvar_13)
					  )) * 6.0);
					  lowp vec4 tmpvar_16;
					  tmpvar_16 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_15.w);
					  mediump vec4 tmpvar_17;
					  tmpvar_17 = tmpvar_16;
					  mediump vec2 tmpvar_18;
					  tmpvar_18.x = ((rl_1 * rl_1) * (rl_1 * rl_1));
					  tmpvar_18.y = tmpvar_13;
					  lowp vec4 tmpvar_19;
					  tmpvar_19 = texture2D (unity_NHxRoughness, tmpvar_18);
					  mediump vec4 tmpvar_20;
					  tmpvar_20.w = 1.0;
					  tmpvar_20.xyz = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_10)
					   * tmpvar_5) + (
					    (((tmpvar_17.w * hdr_14.x) * tmpvar_17.xyz) * tmpvar_10)
					   * 
					    mix (tmpvar_6, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_5 + 
					    ((tmpvar_19.w * 16.0) * tmpvar_6)
					  ) * (
					    (tmpvar_7 * atten_2)
					   * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  mediump vec4 xlat_varoutput_21;
					  xlat_varoutput_21.xyz = tmpvar_20.xyz;
					  xlat_varoutput_21.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_21;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_10.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  mediump vec4 ambientOrLightmapUV_20;
					  ambientOrLightmapUV_20.w = 0.0;
					  mediump vec4 tmpvar_21;
					  tmpvar_21.w = 1.0;
					  tmpvar_21.xyz = normalWorld_4;
					  mediump vec3 res_22;
					  mediump vec3 x_23;
					  x_23.x = dot (unity_SHAr, tmpvar_21);
					  x_23.y = dot (unity_SHAg, tmpvar_21);
					  x_23.z = dot (unity_SHAb, tmpvar_21);
					  mediump vec3 x1_24;
					  mediump vec4 tmpvar_25;
					  tmpvar_25 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_24.x = dot (unity_SHBr, tmpvar_25);
					  x1_24.y = dot (unity_SHBg, tmpvar_25);
					  x1_24.z = dot (unity_SHBb, tmpvar_25);
					  res_22 = (x_23 + (x1_24 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_22 = max (((1.055 * 
					    pow (max (res_22, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_20.xyz = max (vec3(0.0, 0.0, 0.0), res_22);
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_26;
					  x_26 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_10.w = ((x_26 * x_26) * (x_26 * x_26));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_20;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_9;
					  xlv_TEXCOORD5 = tmpvar_10;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform mediump vec4 _LightShadowData;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump float rl_1;
					  mediump float atten_2;
					  lowp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_4;
					  tmpvar_4 = (_Color.xyz * tmpvar_3.xyz);
					  mediump vec3 tmpvar_5;
					  mediump vec3 tmpvar_6;
					  tmpvar_6 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_4, vec3(_Metallic));
					  tmpvar_5 = (tmpvar_4 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = _LightColor0.xyz;
					  lowp float shadow_8;
					  shadow_8 = (_LightShadowData.x + (shadow2DEXT (_ShadowMapTexture, xlv_TEXCOORD3.xyz) * (1.0 - _LightShadowData.x)));
					  atten_2 = shadow_8;
					  mediump float tmpvar_9;
					  lowp vec4 tmpvar_10;
					  tmpvar_10 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_9 = tmpvar_10.y;
					  rl_1 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_11;
					  tmpvar_11 = unity_SpecCube0_HDR;
					  mediump float tmpvar_12;
					  tmpvar_12 = (1.0 - _Glossiness);
					  mediump vec4 hdr_13;
					  hdr_13 = tmpvar_11;
					  mediump vec4 tmpvar_14;
					  tmpvar_14.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_14.w = ((tmpvar_12 * (1.7 - 
					    (0.7 * tmpvar_12)
					  )) * 6.0);
					  lowp vec4 tmpvar_15;
					  tmpvar_15 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_14.w);
					  mediump vec4 tmpvar_16;
					  tmpvar_16 = tmpvar_15;
					  mediump vec2 tmpvar_17;
					  tmpvar_17.x = ((rl_1 * rl_1) * (rl_1 * rl_1));
					  tmpvar_17.y = tmpvar_12;
					  lowp vec4 tmpvar_18;
					  tmpvar_18 = texture2D (unity_NHxRoughness, tmpvar_17);
					  mediump vec4 tmpvar_19;
					  tmpvar_19.w = 1.0;
					  tmpvar_19.xyz = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_9)
					   * tmpvar_5) + (
					    (((tmpvar_16.w * hdr_13.x) * tmpvar_16.xyz) * tmpvar_9)
					   * 
					    mix (tmpvar_6, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_5 + 
					    ((tmpvar_18.w * 16.0) * tmpvar_6)
					  ) * (
					    (tmpvar_7 * atten_2)
					   * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  mediump vec4 xlat_varoutput_20;
					  xlat_varoutput_20.xyz = tmpvar_19.xyz;
					  xlat_varoutput_20.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_20;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "VERTEXLIGHT_ON" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 unity_4LightPosX0;
					uniform highp vec4 unity_4LightPosY0;
					uniform highp vec4 unity_4LightPosZ0;
					uniform mediump vec4 unity_4LightAtten0;
					uniform mediump vec4 unity_LightColor[8];
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_10.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  mediump vec4 ambientOrLightmapUV_20;
					  ambientOrLightmapUV_20.w = 0.0;
					  highp vec3 lightColor0_21;
					  lightColor0_21 = unity_LightColor[0].xyz;
					  highp vec3 lightColor1_22;
					  lightColor1_22 = unity_LightColor[1].xyz;
					  highp vec3 lightColor2_23;
					  lightColor2_23 = unity_LightColor[2].xyz;
					  highp vec3 lightColor3_24;
					  lightColor3_24 = unity_LightColor[3].xyz;
					  highp vec4 lightAttenSq_25;
					  lightAttenSq_25 = unity_4LightAtten0;
					  highp vec3 normal_26;
					  normal_26 = normalWorld_4;
					  highp vec3 col_27;
					  highp vec4 ndotl_28;
					  highp vec4 lengthSq_29;
					  highp vec4 tmpvar_30;
					  tmpvar_30 = (unity_4LightPosX0 - tmpvar_11.x);
					  highp vec4 tmpvar_31;
					  tmpvar_31 = (unity_4LightPosY0 - tmpvar_11.y);
					  highp vec4 tmpvar_32;
					  tmpvar_32 = (unity_4LightPosZ0 - tmpvar_11.z);
					  lengthSq_29 = (tmpvar_30 * tmpvar_30);
					  lengthSq_29 = (lengthSq_29 + (tmpvar_31 * tmpvar_31));
					  lengthSq_29 = (lengthSq_29 + (tmpvar_32 * tmpvar_32));
					  ndotl_28 = (tmpvar_30 * normal_26.x);
					  ndotl_28 = (ndotl_28 + (tmpvar_31 * normal_26.y));
					  ndotl_28 = (ndotl_28 + (tmpvar_32 * normal_26.z));
					  highp vec4 tmpvar_33;
					  tmpvar_33 = max (vec4(0.0, 0.0, 0.0, 0.0), (ndotl_28 * inversesqrt(lengthSq_29)));
					  ndotl_28 = tmpvar_33;
					  highp vec4 tmpvar_34;
					  tmpvar_34 = (tmpvar_33 * (1.0/((1.0 + 
					    (lengthSq_29 * lightAttenSq_25)
					  ))));
					  col_27 = (lightColor0_21 * tmpvar_34.x);
					  col_27 = (col_27 + (lightColor1_22 * tmpvar_34.y));
					  col_27 = (col_27 + (lightColor2_23 * tmpvar_34.z));
					  col_27 = (col_27 + (lightColor3_24 * tmpvar_34.w));
					  ambientOrLightmapUV_20.xyz = col_27;
					  mediump vec4 tmpvar_35;
					  tmpvar_35.w = 1.0;
					  tmpvar_35.xyz = normalWorld_4;
					  mediump vec3 res_36;
					  mediump vec3 x_37;
					  x_37.x = dot (unity_SHAr, tmpvar_35);
					  x_37.y = dot (unity_SHAg, tmpvar_35);
					  x_37.z = dot (unity_SHAb, tmpvar_35);
					  mediump vec3 x1_38;
					  mediump vec4 tmpvar_39;
					  tmpvar_39 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_38.x = dot (unity_SHBr, tmpvar_39);
					  x1_38.y = dot (unity_SHBg, tmpvar_39);
					  x1_38.z = dot (unity_SHBb, tmpvar_39);
					  res_36 = (x_37 + (x1_38 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_36 = max (((1.055 * 
					    pow (max (res_36, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_20.xyz = (ambientOrLightmapUV_20.xyz + max (vec3(0.0, 0.0, 0.0), res_36));
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_40;
					  x_40 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_10.w = ((x_40 * x_40) * (x_40 * x_40));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_20;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_9;
					  xlv_TEXCOORD5 = tmpvar_10;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform mediump vec4 _LightShadowData;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump float rl_1;
					  mediump float atten_2;
					  lowp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_4;
					  tmpvar_4 = (_Color.xyz * tmpvar_3.xyz);
					  mediump vec3 tmpvar_5;
					  mediump vec3 tmpvar_6;
					  tmpvar_6 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_4, vec3(_Metallic));
					  tmpvar_5 = (tmpvar_4 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = _LightColor0.xyz;
					  lowp float shadow_8;
					  shadow_8 = (_LightShadowData.x + (shadow2DEXT (_ShadowMapTexture, xlv_TEXCOORD3.xyz) * (1.0 - _LightShadowData.x)));
					  atten_2 = shadow_8;
					  mediump float tmpvar_9;
					  lowp vec4 tmpvar_10;
					  tmpvar_10 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_9 = tmpvar_10.y;
					  rl_1 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_11;
					  tmpvar_11 = unity_SpecCube0_HDR;
					  mediump float tmpvar_12;
					  tmpvar_12 = (1.0 - _Glossiness);
					  mediump vec4 hdr_13;
					  hdr_13 = tmpvar_11;
					  mediump vec4 tmpvar_14;
					  tmpvar_14.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_14.w = ((tmpvar_12 * (1.7 - 
					    (0.7 * tmpvar_12)
					  )) * 6.0);
					  lowp vec4 tmpvar_15;
					  tmpvar_15 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_14.w);
					  mediump vec4 tmpvar_16;
					  tmpvar_16 = tmpvar_15;
					  mediump vec2 tmpvar_17;
					  tmpvar_17.x = ((rl_1 * rl_1) * (rl_1 * rl_1));
					  tmpvar_17.y = tmpvar_12;
					  lowp vec4 tmpvar_18;
					  tmpvar_18 = texture2D (unity_NHxRoughness, tmpvar_17);
					  mediump vec4 tmpvar_19;
					  tmpvar_19.w = 1.0;
					  tmpvar_19.xyz = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_9)
					   * tmpvar_5) + (
					    (((tmpvar_16.w * hdr_13.x) * tmpvar_16.xyz) * tmpvar_9)
					   * 
					    mix (tmpvar_6, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_5 + 
					    ((tmpvar_18.w * 16.0) * tmpvar_6)
					  ) * (
					    (tmpvar_7 * atten_2)
					   * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  mediump vec4 xlat_varoutput_20;
					  xlat_varoutput_20.xyz = tmpvar_19.xyz;
					  xlat_varoutput_20.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_20;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_13;
					  tmpvar_13 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_13;
					  highp vec3 norm_14;
					  norm_14 = tmpvar_1;
					  highp vec4 v_15;
					  v_15.x = _World2Object[0].x;
					  v_15.y = _World2Object[1].x;
					  v_15.z = _World2Object[2].x;
					  v_15.w = _World2Object[3].x;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].y;
					  v_16.y = _World2Object[1].y;
					  v_16.z = _World2Object[2].y;
					  v_16.w = _World2Object[3].y;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].z;
					  v_17.y = _World2Object[1].z;
					  v_17.z = _World2Object[2].z;
					  v_17.w = _World2Object[3].z;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = normalize(((
					    (v_15.xyz * norm_14.x)
					   + 
					    (v_16.xyz * norm_14.y)
					  ) + (v_17.xyz * norm_14.z)));
					  normalWorld_4 = tmpvar_18;
					  tmpvar_9.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  mediump vec4 ambientOrLightmapUV_19;
					  ambientOrLightmapUV_19.w = 0.0;
					  mediump vec4 tmpvar_20;
					  tmpvar_20.w = 1.0;
					  tmpvar_20.xyz = normalWorld_4;
					  mediump vec3 res_21;
					  mediump vec3 x_22;
					  x_22.x = dot (unity_SHAr, tmpvar_20);
					  x_22.y = dot (unity_SHAg, tmpvar_20);
					  x_22.z = dot (unity_SHAb, tmpvar_20);
					  mediump vec3 x1_23;
					  mediump vec4 tmpvar_24;
					  tmpvar_24 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_23.x = dot (unity_SHBr, tmpvar_24);
					  x1_23.y = dot (unity_SHBg, tmpvar_24);
					  x1_23.z = dot (unity_SHBb, tmpvar_24);
					  res_21 = (x_22 + (x1_23 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_21 = max (((1.055 * 
					    pow (max (res_21, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_19.xyz = max (vec3(0.0, 0.0, 0.0), res_21);
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_25;
					  x_25 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_9.w = ((x_25 * x_25) * (x_25 * x_25));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  highp float tmpvar_26;
					  tmpvar_26 = ((tmpvar_6.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_8.x = tmpvar_26;
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_19;
					  xlv_TEXCOORD4 = tmpvar_8;
					  xlv_TEXCOORD5 = tmpvar_9;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform lowp vec4 unity_FogColor;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  mediump float rl_2;
					  lowp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_4;
					  tmpvar_4 = (_Color.xyz * tmpvar_3.xyz);
					  mediump vec3 tmpvar_5;
					  mediump vec3 tmpvar_6;
					  tmpvar_6 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_4, vec3(_Metallic));
					  tmpvar_5 = (tmpvar_4 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = _LightColor0.xyz;
					  mediump float tmpvar_8;
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_8 = tmpvar_9.y;
					  rl_2 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_10;
					  tmpvar_10 = unity_SpecCube0_HDR;
					  mediump float tmpvar_11;
					  tmpvar_11 = (1.0 - _Glossiness);
					  mediump vec4 hdr_12;
					  hdr_12 = tmpvar_10;
					  mediump vec4 tmpvar_13;
					  tmpvar_13.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_13.w = ((tmpvar_11 * (1.7 - 
					    (0.7 * tmpvar_11)
					  )) * 6.0);
					  lowp vec4 tmpvar_14;
					  tmpvar_14 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_13.w);
					  mediump vec4 tmpvar_15;
					  tmpvar_15 = tmpvar_14;
					  mediump vec2 tmpvar_16;
					  tmpvar_16.x = ((rl_2 * rl_2) * (rl_2 * rl_2));
					  tmpvar_16.y = tmpvar_11;
					  lowp vec4 tmpvar_17;
					  tmpvar_17 = texture2D (unity_NHxRoughness, tmpvar_16);
					  c_1 = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_8)
					   * tmpvar_5) + (
					    (((tmpvar_15.w * hdr_12.x) * tmpvar_15.xyz) * tmpvar_8)
					   * 
					    mix (tmpvar_6, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_5 + 
					    ((tmpvar_17.w * 16.0) * tmpvar_6)
					  ) * (tmpvar_7 * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  c_1 = mix (unity_FogColor.xyz, c_1, vec3(clamp (xlv_TEXCOORD4.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_18;
					  tmpvar_18.w = 1.0;
					  tmpvar_18.xyz = c_1;
					  mediump vec4 xlat_varoutput_19;
					  xlat_varoutput_19.xyz = tmpvar_18.xyz;
					  xlat_varoutput_19.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_19;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_10.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  mediump vec4 ambientOrLightmapUV_20;
					  ambientOrLightmapUV_20.w = 0.0;
					  mediump vec4 tmpvar_21;
					  tmpvar_21.w = 1.0;
					  tmpvar_21.xyz = normalWorld_4;
					  mediump vec3 res_22;
					  mediump vec3 x_23;
					  x_23.x = dot (unity_SHAr, tmpvar_21);
					  x_23.y = dot (unity_SHAg, tmpvar_21);
					  x_23.z = dot (unity_SHAb, tmpvar_21);
					  mediump vec3 x1_24;
					  mediump vec4 tmpvar_25;
					  tmpvar_25 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_24.x = dot (unity_SHBr, tmpvar_25);
					  x1_24.y = dot (unity_SHBg, tmpvar_25);
					  x1_24.z = dot (unity_SHBb, tmpvar_25);
					  res_22 = (x_23 + (x1_24 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_22 = max (((1.055 * 
					    pow (max (res_22, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_20.xyz = max (vec3(0.0, 0.0, 0.0), res_22);
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_26;
					  x_26 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_10.w = ((x_26 * x_26) * (x_26 * x_26));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  highp float tmpvar_27;
					  tmpvar_27 = ((tmpvar_6.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_9.x = tmpvar_27;
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_20;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_9;
					  xlv_TEXCOORD5 = tmpvar_10;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform mediump vec4 _LightShadowData;
					uniform lowp vec4 unity_FogColor;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  mediump float rl_2;
					  mediump float atten_3;
					  lowp vec4 tmpvar_4;
					  tmpvar_4 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_5;
					  tmpvar_5 = (_Color.xyz * tmpvar_4.xyz);
					  mediump vec3 tmpvar_6;
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_5, vec3(_Metallic));
					  tmpvar_6 = (tmpvar_5 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_8;
					  tmpvar_8 = _LightColor0.xyz;
					  lowp float tmpvar_9;
					  highp float tmpvar_10;
					  tmpvar_10 = max (float((texture2DProj (_ShadowMapTexture, xlv_TEXCOORD3).x > 
					    (xlv_TEXCOORD3.z / xlv_TEXCOORD3.w)
					  )), _LightShadowData.x);
					  tmpvar_9 = tmpvar_10;
					  atten_3 = tmpvar_9;
					  mediump float tmpvar_11;
					  lowp vec4 tmpvar_12;
					  tmpvar_12 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_11 = tmpvar_12.y;
					  rl_2 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_13;
					  tmpvar_13 = unity_SpecCube0_HDR;
					  mediump float tmpvar_14;
					  tmpvar_14 = (1.0 - _Glossiness);
					  mediump vec4 hdr_15;
					  hdr_15 = tmpvar_13;
					  mediump vec4 tmpvar_16;
					  tmpvar_16.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_16.w = ((tmpvar_14 * (1.7 - 
					    (0.7 * tmpvar_14)
					  )) * 6.0);
					  lowp vec4 tmpvar_17;
					  tmpvar_17 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_16.w);
					  mediump vec4 tmpvar_18;
					  tmpvar_18 = tmpvar_17;
					  mediump vec2 tmpvar_19;
					  tmpvar_19.x = ((rl_2 * rl_2) * (rl_2 * rl_2));
					  tmpvar_19.y = tmpvar_14;
					  lowp vec4 tmpvar_20;
					  tmpvar_20 = texture2D (unity_NHxRoughness, tmpvar_19);
					  c_1 = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_11)
					   * tmpvar_6) + (
					    (((tmpvar_18.w * hdr_15.x) * tmpvar_18.xyz) * tmpvar_11)
					   * 
					    mix (tmpvar_7, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_6 + 
					    ((tmpvar_20.w * 16.0) * tmpvar_7)
					  ) * (
					    (tmpvar_8 * atten_3)
					   * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  c_1 = mix (unity_FogColor.xyz, c_1, vec3(clamp (xlv_TEXCOORD4.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_21;
					  tmpvar_21.w = 1.0;
					  tmpvar_21.xyz = c_1;
					  mediump vec4 xlat_varoutput_22;
					  xlat_varoutput_22.xyz = tmpvar_21.xyz;
					  xlat_varoutput_22.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_22;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "FOG_LINEAR" "VERTEXLIGHT_ON" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 unity_4LightPosX0;
					uniform highp vec4 unity_4LightPosY0;
					uniform highp vec4 unity_4LightPosZ0;
					uniform mediump vec4 unity_4LightAtten0;
					uniform mediump vec4 unity_LightColor[8];
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_13;
					  tmpvar_13 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_13;
					  highp vec3 norm_14;
					  norm_14 = tmpvar_1;
					  highp vec4 v_15;
					  v_15.x = _World2Object[0].x;
					  v_15.y = _World2Object[1].x;
					  v_15.z = _World2Object[2].x;
					  v_15.w = _World2Object[3].x;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].y;
					  v_16.y = _World2Object[1].y;
					  v_16.z = _World2Object[2].y;
					  v_16.w = _World2Object[3].y;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].z;
					  v_17.y = _World2Object[1].z;
					  v_17.z = _World2Object[2].z;
					  v_17.w = _World2Object[3].z;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = normalize(((
					    (v_15.xyz * norm_14.x)
					   + 
					    (v_16.xyz * norm_14.y)
					  ) + (v_17.xyz * norm_14.z)));
					  normalWorld_4 = tmpvar_18;
					  tmpvar_9.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  mediump vec4 ambientOrLightmapUV_19;
					  ambientOrLightmapUV_19.w = 0.0;
					  highp vec3 lightColor0_20;
					  lightColor0_20 = unity_LightColor[0].xyz;
					  highp vec3 lightColor1_21;
					  lightColor1_21 = unity_LightColor[1].xyz;
					  highp vec3 lightColor2_22;
					  lightColor2_22 = unity_LightColor[2].xyz;
					  highp vec3 lightColor3_23;
					  lightColor3_23 = unity_LightColor[3].xyz;
					  highp vec4 lightAttenSq_24;
					  lightAttenSq_24 = unity_4LightAtten0;
					  highp vec3 normal_25;
					  normal_25 = normalWorld_4;
					  highp vec3 col_26;
					  highp vec4 ndotl_27;
					  highp vec4 lengthSq_28;
					  highp vec4 tmpvar_29;
					  tmpvar_29 = (unity_4LightPosX0 - tmpvar_10.x);
					  highp vec4 tmpvar_30;
					  tmpvar_30 = (unity_4LightPosY0 - tmpvar_10.y);
					  highp vec4 tmpvar_31;
					  tmpvar_31 = (unity_4LightPosZ0 - tmpvar_10.z);
					  lengthSq_28 = (tmpvar_29 * tmpvar_29);
					  lengthSq_28 = (lengthSq_28 + (tmpvar_30 * tmpvar_30));
					  lengthSq_28 = (lengthSq_28 + (tmpvar_31 * tmpvar_31));
					  ndotl_27 = (tmpvar_29 * normal_25.x);
					  ndotl_27 = (ndotl_27 + (tmpvar_30 * normal_25.y));
					  ndotl_27 = (ndotl_27 + (tmpvar_31 * normal_25.z));
					  highp vec4 tmpvar_32;
					  tmpvar_32 = max (vec4(0.0, 0.0, 0.0, 0.0), (ndotl_27 * inversesqrt(lengthSq_28)));
					  ndotl_27 = tmpvar_32;
					  highp vec4 tmpvar_33;
					  tmpvar_33 = (tmpvar_32 * (1.0/((1.0 + 
					    (lengthSq_28 * lightAttenSq_24)
					  ))));
					  col_26 = (lightColor0_20 * tmpvar_33.x);
					  col_26 = (col_26 + (lightColor1_21 * tmpvar_33.y));
					  col_26 = (col_26 + (lightColor2_22 * tmpvar_33.z));
					  col_26 = (col_26 + (lightColor3_23 * tmpvar_33.w));
					  ambientOrLightmapUV_19.xyz = col_26;
					  mediump vec4 tmpvar_34;
					  tmpvar_34.w = 1.0;
					  tmpvar_34.xyz = normalWorld_4;
					  mediump vec3 res_35;
					  mediump vec3 x_36;
					  x_36.x = dot (unity_SHAr, tmpvar_34);
					  x_36.y = dot (unity_SHAg, tmpvar_34);
					  x_36.z = dot (unity_SHAb, tmpvar_34);
					  mediump vec3 x1_37;
					  mediump vec4 tmpvar_38;
					  tmpvar_38 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_37.x = dot (unity_SHBr, tmpvar_38);
					  x1_37.y = dot (unity_SHBg, tmpvar_38);
					  x1_37.z = dot (unity_SHBb, tmpvar_38);
					  res_35 = (x_36 + (x1_37 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_35 = max (((1.055 * 
					    pow (max (res_35, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_19.xyz = (ambientOrLightmapUV_19.xyz + max (vec3(0.0, 0.0, 0.0), res_35));
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_39;
					  x_39 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_9.w = ((x_39 * x_39) * (x_39 * x_39));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  highp float tmpvar_40;
					  tmpvar_40 = ((tmpvar_6.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_8.x = tmpvar_40;
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_19;
					  xlv_TEXCOORD4 = tmpvar_8;
					  xlv_TEXCOORD5 = tmpvar_9;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform lowp vec4 unity_FogColor;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  mediump float rl_2;
					  lowp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_4;
					  tmpvar_4 = (_Color.xyz * tmpvar_3.xyz);
					  mediump vec3 tmpvar_5;
					  mediump vec3 tmpvar_6;
					  tmpvar_6 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_4, vec3(_Metallic));
					  tmpvar_5 = (tmpvar_4 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = _LightColor0.xyz;
					  mediump float tmpvar_8;
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_8 = tmpvar_9.y;
					  rl_2 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_10;
					  tmpvar_10 = unity_SpecCube0_HDR;
					  mediump float tmpvar_11;
					  tmpvar_11 = (1.0 - _Glossiness);
					  mediump vec4 hdr_12;
					  hdr_12 = tmpvar_10;
					  mediump vec4 tmpvar_13;
					  tmpvar_13.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_13.w = ((tmpvar_11 * (1.7 - 
					    (0.7 * tmpvar_11)
					  )) * 6.0);
					  lowp vec4 tmpvar_14;
					  tmpvar_14 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_13.w);
					  mediump vec4 tmpvar_15;
					  tmpvar_15 = tmpvar_14;
					  mediump vec2 tmpvar_16;
					  tmpvar_16.x = ((rl_2 * rl_2) * (rl_2 * rl_2));
					  tmpvar_16.y = tmpvar_11;
					  lowp vec4 tmpvar_17;
					  tmpvar_17 = texture2D (unity_NHxRoughness, tmpvar_16);
					  c_1 = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_8)
					   * tmpvar_5) + (
					    (((tmpvar_15.w * hdr_12.x) * tmpvar_15.xyz) * tmpvar_8)
					   * 
					    mix (tmpvar_6, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_5 + 
					    ((tmpvar_17.w * 16.0) * tmpvar_6)
					  ) * (tmpvar_7 * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  c_1 = mix (unity_FogColor.xyz, c_1, vec3(clamp (xlv_TEXCOORD4.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_18;
					  tmpvar_18.w = 1.0;
					  tmpvar_18.xyz = c_1;
					  mediump vec4 xlat_varoutput_19;
					  xlat_varoutput_19.xyz = tmpvar_18.xyz;
					  xlat_varoutput_19.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_19;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "FOG_LINEAR" "VERTEXLIGHT_ON" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 unity_4LightPosX0;
					uniform highp vec4 unity_4LightPosY0;
					uniform highp vec4 unity_4LightPosZ0;
					uniform mediump vec4 unity_4LightAtten0;
					uniform mediump vec4 unity_LightColor[8];
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_10.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  mediump vec4 ambientOrLightmapUV_20;
					  ambientOrLightmapUV_20.w = 0.0;
					  highp vec3 lightColor0_21;
					  lightColor0_21 = unity_LightColor[0].xyz;
					  highp vec3 lightColor1_22;
					  lightColor1_22 = unity_LightColor[1].xyz;
					  highp vec3 lightColor2_23;
					  lightColor2_23 = unity_LightColor[2].xyz;
					  highp vec3 lightColor3_24;
					  lightColor3_24 = unity_LightColor[3].xyz;
					  highp vec4 lightAttenSq_25;
					  lightAttenSq_25 = unity_4LightAtten0;
					  highp vec3 normal_26;
					  normal_26 = normalWorld_4;
					  highp vec3 col_27;
					  highp vec4 ndotl_28;
					  highp vec4 lengthSq_29;
					  highp vec4 tmpvar_30;
					  tmpvar_30 = (unity_4LightPosX0 - tmpvar_11.x);
					  highp vec4 tmpvar_31;
					  tmpvar_31 = (unity_4LightPosY0 - tmpvar_11.y);
					  highp vec4 tmpvar_32;
					  tmpvar_32 = (unity_4LightPosZ0 - tmpvar_11.z);
					  lengthSq_29 = (tmpvar_30 * tmpvar_30);
					  lengthSq_29 = (lengthSq_29 + (tmpvar_31 * tmpvar_31));
					  lengthSq_29 = (lengthSq_29 + (tmpvar_32 * tmpvar_32));
					  ndotl_28 = (tmpvar_30 * normal_26.x);
					  ndotl_28 = (ndotl_28 + (tmpvar_31 * normal_26.y));
					  ndotl_28 = (ndotl_28 + (tmpvar_32 * normal_26.z));
					  highp vec4 tmpvar_33;
					  tmpvar_33 = max (vec4(0.0, 0.0, 0.0, 0.0), (ndotl_28 * inversesqrt(lengthSq_29)));
					  ndotl_28 = tmpvar_33;
					  highp vec4 tmpvar_34;
					  tmpvar_34 = (tmpvar_33 * (1.0/((1.0 + 
					    (lengthSq_29 * lightAttenSq_25)
					  ))));
					  col_27 = (lightColor0_21 * tmpvar_34.x);
					  col_27 = (col_27 + (lightColor1_22 * tmpvar_34.y));
					  col_27 = (col_27 + (lightColor2_23 * tmpvar_34.z));
					  col_27 = (col_27 + (lightColor3_24 * tmpvar_34.w));
					  ambientOrLightmapUV_20.xyz = col_27;
					  mediump vec4 tmpvar_35;
					  tmpvar_35.w = 1.0;
					  tmpvar_35.xyz = normalWorld_4;
					  mediump vec3 res_36;
					  mediump vec3 x_37;
					  x_37.x = dot (unity_SHAr, tmpvar_35);
					  x_37.y = dot (unity_SHAg, tmpvar_35);
					  x_37.z = dot (unity_SHAb, tmpvar_35);
					  mediump vec3 x1_38;
					  mediump vec4 tmpvar_39;
					  tmpvar_39 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_38.x = dot (unity_SHBr, tmpvar_39);
					  x1_38.y = dot (unity_SHBg, tmpvar_39);
					  x1_38.z = dot (unity_SHBb, tmpvar_39);
					  res_36 = (x_37 + (x1_38 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_36 = max (((1.055 * 
					    pow (max (res_36, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_20.xyz = (ambientOrLightmapUV_20.xyz + max (vec3(0.0, 0.0, 0.0), res_36));
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_40;
					  x_40 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_10.w = ((x_40 * x_40) * (x_40 * x_40));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  highp float tmpvar_41;
					  tmpvar_41 = ((tmpvar_6.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_9.x = tmpvar_41;
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_20;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_9;
					  xlv_TEXCOORD5 = tmpvar_10;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform mediump vec4 _LightShadowData;
					uniform lowp vec4 unity_FogColor;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  mediump float rl_2;
					  mediump float atten_3;
					  lowp vec4 tmpvar_4;
					  tmpvar_4 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_5;
					  tmpvar_5 = (_Color.xyz * tmpvar_4.xyz);
					  mediump vec3 tmpvar_6;
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_5, vec3(_Metallic));
					  tmpvar_6 = (tmpvar_5 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_8;
					  tmpvar_8 = _LightColor0.xyz;
					  lowp float tmpvar_9;
					  highp float tmpvar_10;
					  tmpvar_10 = max (float((texture2DProj (_ShadowMapTexture, xlv_TEXCOORD3).x > 
					    (xlv_TEXCOORD3.z / xlv_TEXCOORD3.w)
					  )), _LightShadowData.x);
					  tmpvar_9 = tmpvar_10;
					  atten_3 = tmpvar_9;
					  mediump float tmpvar_11;
					  lowp vec4 tmpvar_12;
					  tmpvar_12 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_11 = tmpvar_12.y;
					  rl_2 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_13;
					  tmpvar_13 = unity_SpecCube0_HDR;
					  mediump float tmpvar_14;
					  tmpvar_14 = (1.0 - _Glossiness);
					  mediump vec4 hdr_15;
					  hdr_15 = tmpvar_13;
					  mediump vec4 tmpvar_16;
					  tmpvar_16.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_16.w = ((tmpvar_14 * (1.7 - 
					    (0.7 * tmpvar_14)
					  )) * 6.0);
					  lowp vec4 tmpvar_17;
					  tmpvar_17 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_16.w);
					  mediump vec4 tmpvar_18;
					  tmpvar_18 = tmpvar_17;
					  mediump vec2 tmpvar_19;
					  tmpvar_19.x = ((rl_2 * rl_2) * (rl_2 * rl_2));
					  tmpvar_19.y = tmpvar_14;
					  lowp vec4 tmpvar_20;
					  tmpvar_20 = texture2D (unity_NHxRoughness, tmpvar_19);
					  c_1 = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_11)
					   * tmpvar_6) + (
					    (((tmpvar_18.w * hdr_15.x) * tmpvar_18.xyz) * tmpvar_11)
					   * 
					    mix (tmpvar_7, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_6 + 
					    ((tmpvar_20.w * 16.0) * tmpvar_7)
					  ) * (
					    (tmpvar_8 * atten_3)
					   * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  c_1 = mix (unity_FogColor.xyz, c_1, vec3(clamp (xlv_TEXCOORD4.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_21;
					  tmpvar_21.w = 1.0;
					  tmpvar_21.xyz = c_1;
					  mediump vec4 xlat_varoutput_22;
					  xlat_varoutput_22.xyz = tmpvar_21.xyz;
					  xlat_varoutput_22.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_22;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_10.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  mediump vec4 ambientOrLightmapUV_20;
					  ambientOrLightmapUV_20.w = 0.0;
					  mediump vec4 tmpvar_21;
					  tmpvar_21.w = 1.0;
					  tmpvar_21.xyz = normalWorld_4;
					  mediump vec3 res_22;
					  mediump vec3 x_23;
					  x_23.x = dot (unity_SHAr, tmpvar_21);
					  x_23.y = dot (unity_SHAg, tmpvar_21);
					  x_23.z = dot (unity_SHAb, tmpvar_21);
					  mediump vec3 x1_24;
					  mediump vec4 tmpvar_25;
					  tmpvar_25 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_24.x = dot (unity_SHBr, tmpvar_25);
					  x1_24.y = dot (unity_SHBg, tmpvar_25);
					  x1_24.z = dot (unity_SHBb, tmpvar_25);
					  res_22 = (x_23 + (x1_24 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_22 = max (((1.055 * 
					    pow (max (res_22, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_20.xyz = max (vec3(0.0, 0.0, 0.0), res_22);
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_26;
					  x_26 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_10.w = ((x_26 * x_26) * (x_26 * x_26));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  highp float tmpvar_27;
					  tmpvar_27 = ((tmpvar_6.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_9.x = tmpvar_27;
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_20;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_9;
					  xlv_TEXCOORD5 = tmpvar_10;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform mediump vec4 _LightShadowData;
					uniform lowp vec4 unity_FogColor;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  mediump float rl_2;
					  mediump float atten_3;
					  lowp vec4 tmpvar_4;
					  tmpvar_4 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_5;
					  tmpvar_5 = (_Color.xyz * tmpvar_4.xyz);
					  mediump vec3 tmpvar_6;
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_5, vec3(_Metallic));
					  tmpvar_6 = (tmpvar_5 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_8;
					  tmpvar_8 = _LightColor0.xyz;
					  lowp float shadow_9;
					  shadow_9 = (_LightShadowData.x + (shadow2DEXT (_ShadowMapTexture, xlv_TEXCOORD3.xyz) * (1.0 - _LightShadowData.x)));
					  atten_3 = shadow_9;
					  mediump float tmpvar_10;
					  lowp vec4 tmpvar_11;
					  tmpvar_11 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_10 = tmpvar_11.y;
					  rl_2 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_12;
					  tmpvar_12 = unity_SpecCube0_HDR;
					  mediump float tmpvar_13;
					  tmpvar_13 = (1.0 - _Glossiness);
					  mediump vec4 hdr_14;
					  hdr_14 = tmpvar_12;
					  mediump vec4 tmpvar_15;
					  tmpvar_15.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_15.w = ((tmpvar_13 * (1.7 - 
					    (0.7 * tmpvar_13)
					  )) * 6.0);
					  lowp vec4 tmpvar_16;
					  tmpvar_16 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_15.w);
					  mediump vec4 tmpvar_17;
					  tmpvar_17 = tmpvar_16;
					  mediump vec2 tmpvar_18;
					  tmpvar_18.x = ((rl_2 * rl_2) * (rl_2 * rl_2));
					  tmpvar_18.y = tmpvar_13;
					  lowp vec4 tmpvar_19;
					  tmpvar_19 = texture2D (unity_NHxRoughness, tmpvar_18);
					  c_1 = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_10)
					   * tmpvar_6) + (
					    (((tmpvar_17.w * hdr_14.x) * tmpvar_17.xyz) * tmpvar_10)
					   * 
					    mix (tmpvar_7, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_6 + 
					    ((tmpvar_19.w * 16.0) * tmpvar_7)
					  ) * (
					    (tmpvar_8 * atten_3)
					   * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  c_1 = mix (unity_FogColor.xyz, c_1, vec3(clamp (xlv_TEXCOORD4.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_20;
					  tmpvar_20.w = 1.0;
					  tmpvar_20.xyz = c_1;
					  mediump vec4 xlat_varoutput_21;
					  xlat_varoutput_21.xyz = tmpvar_20.xyz;
					  xlat_varoutput_21.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_21;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "FOG_LINEAR" "VERTEXLIGHT_ON" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 unity_4LightPosX0;
					uniform highp vec4 unity_4LightPosY0;
					uniform highp vec4 unity_4LightPosZ0;
					uniform mediump vec4 unity_4LightAtten0;
					uniform mediump vec4 unity_LightColor[8];
					uniform mediump vec4 unity_SHAr;
					uniform mediump vec4 unity_SHAg;
					uniform mediump vec4 unity_SHAb;
					uniform mediump vec4 unity_SHBr;
					uniform mediump vec4 unity_SHBg;
					uniform mediump vec4 unity_SHBb;
					uniform mediump vec4 unity_SHC;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  highp vec4 tmpvar_6;
					  mediump vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_6 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_10.xyz = normalWorld_4;
					  tmpvar_7.xyz = eyeVec_5;
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  mediump vec4 ambientOrLightmapUV_20;
					  ambientOrLightmapUV_20.w = 0.0;
					  highp vec3 lightColor0_21;
					  lightColor0_21 = unity_LightColor[0].xyz;
					  highp vec3 lightColor1_22;
					  lightColor1_22 = unity_LightColor[1].xyz;
					  highp vec3 lightColor2_23;
					  lightColor2_23 = unity_LightColor[2].xyz;
					  highp vec3 lightColor3_24;
					  lightColor3_24 = unity_LightColor[3].xyz;
					  highp vec4 lightAttenSq_25;
					  lightAttenSq_25 = unity_4LightAtten0;
					  highp vec3 normal_26;
					  normal_26 = normalWorld_4;
					  highp vec3 col_27;
					  highp vec4 ndotl_28;
					  highp vec4 lengthSq_29;
					  highp vec4 tmpvar_30;
					  tmpvar_30 = (unity_4LightPosX0 - tmpvar_11.x);
					  highp vec4 tmpvar_31;
					  tmpvar_31 = (unity_4LightPosY0 - tmpvar_11.y);
					  highp vec4 tmpvar_32;
					  tmpvar_32 = (unity_4LightPosZ0 - tmpvar_11.z);
					  lengthSq_29 = (tmpvar_30 * tmpvar_30);
					  lengthSq_29 = (lengthSq_29 + (tmpvar_31 * tmpvar_31));
					  lengthSq_29 = (lengthSq_29 + (tmpvar_32 * tmpvar_32));
					  ndotl_28 = (tmpvar_30 * normal_26.x);
					  ndotl_28 = (ndotl_28 + (tmpvar_31 * normal_26.y));
					  ndotl_28 = (ndotl_28 + (tmpvar_32 * normal_26.z));
					  highp vec4 tmpvar_33;
					  tmpvar_33 = max (vec4(0.0, 0.0, 0.0, 0.0), (ndotl_28 * inversesqrt(lengthSq_29)));
					  ndotl_28 = tmpvar_33;
					  highp vec4 tmpvar_34;
					  tmpvar_34 = (tmpvar_33 * (1.0/((1.0 + 
					    (lengthSq_29 * lightAttenSq_25)
					  ))));
					  col_27 = (lightColor0_21 * tmpvar_34.x);
					  col_27 = (col_27 + (lightColor1_22 * tmpvar_34.y));
					  col_27 = (col_27 + (lightColor2_23 * tmpvar_34.z));
					  col_27 = (col_27 + (lightColor3_24 * tmpvar_34.w));
					  ambientOrLightmapUV_20.xyz = col_27;
					  mediump vec4 tmpvar_35;
					  tmpvar_35.w = 1.0;
					  tmpvar_35.xyz = normalWorld_4;
					  mediump vec3 res_36;
					  mediump vec3 x_37;
					  x_37.x = dot (unity_SHAr, tmpvar_35);
					  x_37.y = dot (unity_SHAg, tmpvar_35);
					  x_37.z = dot (unity_SHAb, tmpvar_35);
					  mediump vec3 x1_38;
					  mediump vec4 tmpvar_39;
					  tmpvar_39 = (normalWorld_4.xyzz * normalWorld_4.yzzx);
					  x1_38.x = dot (unity_SHBr, tmpvar_39);
					  x1_38.y = dot (unity_SHBg, tmpvar_39);
					  x1_38.z = dot (unity_SHBb, tmpvar_39);
					  res_36 = (x_37 + (x1_38 + (unity_SHC.xyz * 
					    ((normalWorld_4.x * normalWorld_4.x) - (normalWorld_4.y * normalWorld_4.y))
					  )));
					  res_36 = max (((1.055 * 
					    pow (max (res_36, vec3(0.0, 0.0, 0.0)), vec3(0.4166667, 0.4166667, 0.4166667))
					  ) - 0.055), vec3(0.0, 0.0, 0.0));
					  ambientOrLightmapUV_20.xyz = (ambientOrLightmapUV_20.xyz + max (vec3(0.0, 0.0, 0.0), res_36));
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  mediump float x_40;
					  x_40 = (1.0 - clamp (dot (normalWorld_4, 
					    -(eyeVec_5)
					  ), 0.0, 1.0));
					  tmpvar_10.w = ((x_40 * x_40) * (x_40 * x_40));
					  tmpvar_7.w = clamp ((_Glossiness + (1.0 - 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  )), 0.0, 1.0);
					  highp float tmpvar_41;
					  tmpvar_41 = ((tmpvar_6.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_9.x = tmpvar_41;
					  gl_Position = tmpvar_6;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_7;
					  xlv_TEXCOORD2 = ambientOrLightmapUV_20;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_9;
					  xlv_TEXCOORD5 = tmpvar_10;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform mediump vec4 _LightShadowData;
					uniform lowp vec4 unity_FogColor;
					uniform lowp samplerCube unity_SpecCube0;
					uniform mediump vec4 unity_SpecCube0_HDR;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _OcclusionMap;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec4 xlv_TEXCOORD4;
					varying mediump vec4 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  mediump float rl_2;
					  mediump float atten_3;
					  lowp vec4 tmpvar_4;
					  tmpvar_4 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_5;
					  tmpvar_5 = (_Color.xyz * tmpvar_4.xyz);
					  mediump vec3 tmpvar_6;
					  mediump vec3 tmpvar_7;
					  tmpvar_7 = mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_5, vec3(_Metallic));
					  tmpvar_6 = (tmpvar_5 * (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w)));
					  mediump vec3 tmpvar_8;
					  tmpvar_8 = _LightColor0.xyz;
					  lowp float shadow_9;
					  shadow_9 = (_LightShadowData.x + (shadow2DEXT (_ShadowMapTexture, xlv_TEXCOORD3.xyz) * (1.0 - _LightShadowData.x)));
					  atten_3 = shadow_9;
					  mediump float tmpvar_10;
					  lowp vec4 tmpvar_11;
					  tmpvar_11 = texture2D (_OcclusionMap, xlv_TEXCOORD0.xy);
					  tmpvar_10 = tmpvar_11.y;
					  rl_2 = dot (xlv_TEXCOORD4.yzw, _WorldSpaceLightPos0.xyz);
					  highp vec4 tmpvar_12;
					  tmpvar_12 = unity_SpecCube0_HDR;
					  mediump float tmpvar_13;
					  tmpvar_13 = (1.0 - _Glossiness);
					  mediump vec4 hdr_14;
					  hdr_14 = tmpvar_12;
					  mediump vec4 tmpvar_15;
					  tmpvar_15.xyz = xlv_TEXCOORD4.yzw;
					  tmpvar_15.w = ((tmpvar_13 * (1.7 - 
					    (0.7 * tmpvar_13)
					  )) * 6.0);
					  lowp vec4 tmpvar_16;
					  tmpvar_16 = textureCube (unity_SpecCube0, xlv_TEXCOORD4.yzw, tmpvar_15.w);
					  mediump vec4 tmpvar_17;
					  tmpvar_17 = tmpvar_16;
					  mediump vec2 tmpvar_18;
					  tmpvar_18.x = ((rl_2 * rl_2) * (rl_2 * rl_2));
					  tmpvar_18.y = tmpvar_13;
					  lowp vec4 tmpvar_19;
					  tmpvar_19 = texture2D (unity_NHxRoughness, tmpvar_18);
					  c_1 = (((
					    (xlv_TEXCOORD2.xyz * tmpvar_10)
					   * tmpvar_6) + (
					    (((tmpvar_17.w * hdr_14.x) * tmpvar_17.xyz) * tmpvar_10)
					   * 
					    mix (tmpvar_7, xlv_TEXCOORD1.www, xlv_TEXCOORD5.www)
					  )) + ((tmpvar_6 + 
					    ((tmpvar_19.w * 16.0) * tmpvar_7)
					  ) * (
					    (tmpvar_8 * atten_3)
					   * 
					    clamp (dot (xlv_TEXCOORD5.xyz, _WorldSpaceLightPos0.xyz), 0.0, 1.0)
					  )));
					  c_1 = mix (unity_FogColor.xyz, c_1, vec3(clamp (xlv_TEXCOORD4.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_20;
					  tmpvar_20.w = 1.0;
					  tmpvar_20.xyz = c_1;
					  mediump vec4 xlat_varoutput_21;
					  xlat_varoutput_21.xyz = tmpvar_20.xyz;
					  xlat_varoutput_21.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_21;
					}
					
					
					#endif
}
}
Program "fp" {
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "LIGHTMAP_OFF" "DIRLIGHTMAP_OFF" "DYNAMICLIGHTMAP_OFF" "FOG_LINEAR" }
					
}
}
 }
 Pass {
  Name "FORWARD_DELTA"
  Tags { "LIGHTMODE"="ForwardAdd" "SHADOWSUPPORT"="true" "RenderType"="Opaque" "PerformanceChecks"="False" }
  ZWrite Off
  Blend [_SrcBlend] One
  GpuProgramID 443686
Program "vp" {
SubProgram "gles " {
Keywords { "POINT" "SHADOWS_OFF" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  mediump vec3 tmpvar_13;
					  tmpvar_13 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  xlv_TEXCOORD1 = (_LightMatrix0 * (_Object2World * _glesVertex)).xyz;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_13;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  highp float tmpvar_7;
					  tmpvar_7 = dot (xlv_TEXCOORD1, xlv_TEXCOORD1);
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_LightTexture0, vec2(tmpvar_7));
					  c_1 = (c_1 * (tmpvar_8.w * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_9;
					  tmpvar_9.w = 1.0;
					  tmpvar_9.xyz = c_1;
					  mediump vec4 xlat_varoutput_10;
					  xlat_varoutput_10.xyz = tmpvar_9.xyz;
					  xlat_varoutput_10.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_10;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  highp vec3 tmpvar_13;
					  tmpvar_13 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_13;
					  highp vec3 norm_14;
					  norm_14 = tmpvar_1;
					  highp vec4 v_15;
					  v_15.x = _World2Object[0].x;
					  v_15.y = _World2Object[1].x;
					  v_15.z = _World2Object[2].x;
					  v_15.w = _World2Object[3].x;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].y;
					  v_16.y = _World2Object[1].y;
					  v_16.z = _World2Object[2].y;
					  v_16.w = _World2Object[3].y;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].z;
					  v_17.y = _World2Object[1].z;
					  v_17.z = _World2Object[2].z;
					  v_17.w = _World2Object[3].z;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = normalize(((
					    (v_15.xyz * norm_14.x)
					   + 
					    (v_16.xyz * norm_14.y)
					  ) + (v_17.xyz * norm_14.z)));
					  normalWorld_4 = tmpvar_18;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  c_1 = (c_1 * clamp (dot (xlv_TEXCOORD5, xlv_TEXCOORD4), 0.0, 1.0));
					  mediump vec4 tmpvar_7;
					  tmpvar_7.w = 1.0;
					  tmpvar_7.xyz = c_1;
					  mediump vec4 xlat_varoutput_8;
					  xlat_varoutput_8.xyz = tmpvar_7.xyz;
					  xlat_varoutput_8.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_8;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_OFF" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  tmpvar_8 = (_LightMatrix0 * (_Object2World * _glesVertex));
					  highp vec3 tmpvar_13;
					  tmpvar_13 = (_WorldSpaceLightPos0.xyz - (tmpvar_10.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_13;
					  mediump vec3 tmpvar_14;
					  tmpvar_14 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_14;
					  highp vec3 tmpvar_15;
					  tmpvar_15 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_15;
					  highp vec3 norm_16;
					  norm_16 = tmpvar_1;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].x;
					  v_17.y = _World2Object[1].x;
					  v_17.z = _World2Object[2].x;
					  v_17.w = _World2Object[3].x;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].y;
					  v_18.y = _World2Object[1].y;
					  v_18.z = _World2Object[2].y;
					  v_18.w = _World2Object[3].y;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].z;
					  v_19.y = _World2Object[1].z;
					  v_19.z = _World2Object[2].z;
					  v_19.w = _World2Object[3].z;
					  highp vec3 tmpvar_20;
					  tmpvar_20 = normalize(((
					    (v_17.xyz * norm_16.x)
					   + 
					    (v_18.xyz * norm_16.y)
					  ) + (v_19.xyz * norm_16.z)));
					  normalWorld_4 = tmpvar_20;
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD3 = tmpvar_9;
					  xlv_TEXCOORD4 = tmpvar_14;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  mediump vec2 P_8;
					  P_8 = ((xlv_TEXCOORD1.xy / xlv_TEXCOORD1.w) + 0.5);
					  tmpvar_7 = texture2D (_LightTexture0, P_8);
					  highp vec3 LightCoord_9;
					  LightCoord_9 = xlv_TEXCOORD1.xyz;
					  highp float tmpvar_10;
					  tmpvar_10 = dot (LightCoord_9, LightCoord_9);
					  lowp vec4 tmpvar_11;
					  tmpvar_11 = texture2D (_LightTextureB0, vec2(tmpvar_10));
					  c_1 = (c_1 * ((
					    (float((xlv_TEXCOORD1.z > 0.0)) * tmpvar_7.w)
					   * tmpvar_11.w) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_12;
					  tmpvar_12.w = 1.0;
					  tmpvar_12.xyz = c_1;
					  mediump vec4 xlat_varoutput_13;
					  xlat_varoutput_13.xyz = tmpvar_12.xyz;
					  xlat_varoutput_13.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_13;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "POINT_COOKIE" "SHADOWS_OFF" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  mediump vec3 tmpvar_13;
					  tmpvar_13 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  xlv_TEXCOORD1 = (_LightMatrix0 * (_Object2World * _glesVertex)).xyz;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_13;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform lowp samplerCube _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  highp float tmpvar_7;
					  tmpvar_7 = dot (xlv_TEXCOORD1, xlv_TEXCOORD1);
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_LightTextureB0, vec2(tmpvar_7));
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = textureCube (_LightTexture0, xlv_TEXCOORD1);
					  c_1 = (c_1 * ((tmpvar_8.w * tmpvar_9.w) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_10;
					  tmpvar_10.w = 1.0;
					  tmpvar_10.xyz = c_1;
					  mediump vec4 xlat_varoutput_11;
					  xlat_varoutput_11.xyz = tmpvar_10.xyz;
					  xlat_varoutput_11.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_11;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_OFF" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  highp vec3 tmpvar_13;
					  tmpvar_13 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_13;
					  highp vec3 norm_14;
					  norm_14 = tmpvar_1;
					  highp vec4 v_15;
					  v_15.x = _World2Object[0].x;
					  v_15.y = _World2Object[1].x;
					  v_15.z = _World2Object[2].x;
					  v_15.w = _World2Object[3].x;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].y;
					  v_16.y = _World2Object[1].y;
					  v_16.z = _World2Object[2].y;
					  v_16.w = _World2Object[3].y;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].z;
					  v_17.y = _World2Object[1].z;
					  v_17.z = _World2Object[2].z;
					  v_17.w = _World2Object[3].z;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = normalize(((
					    (v_15.xyz * norm_14.x)
					   + 
					    (v_16.xyz * norm_14.y)
					  ) + (v_17.xyz * norm_14.z)));
					  normalWorld_4 = tmpvar_18;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  xlv_TEXCOORD1 = (_LightMatrix0 * (_Object2World * _glesVertex)).xy;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  tmpvar_7 = texture2D (_LightTexture0, xlv_TEXCOORD1);
					  c_1 = (c_1 * (tmpvar_7.w * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_8;
					  tmpvar_8.w = 1.0;
					  tmpvar_8.xyz = c_1;
					  mediump vec4 xlat_varoutput_9;
					  xlat_varoutput_9.xyz = tmpvar_8.xyz;
					  xlat_varoutput_9.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_9;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_DEPTH" "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec4 tmpvar_14;
					  tmpvar_14 = (_Object2World * _glesVertex);
					  tmpvar_8 = (_LightMatrix0 * tmpvar_14);
					  tmpvar_9 = (unity_World2Shadow[0] * tmpvar_14);
					  highp vec3 tmpvar_15;
					  tmpvar_15 = (_WorldSpaceLightPos0.xyz - (tmpvar_11.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_15;
					  mediump vec3 tmpvar_16;
					  tmpvar_16 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_16;
					  highp vec3 tmpvar_17;
					  tmpvar_17 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_17;
					  highp vec3 norm_18;
					  norm_18 = tmpvar_1;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].x;
					  v_19.y = _World2Object[1].x;
					  v_19.z = _World2Object[2].x;
					  v_19.w = _World2Object[3].x;
					  highp vec4 v_20;
					  v_20.x = _World2Object[0].y;
					  v_20.y = _World2Object[1].y;
					  v_20.z = _World2Object[2].y;
					  v_20.w = _World2Object[3].y;
					  highp vec4 v_21;
					  v_21.x = _World2Object[0].z;
					  v_21.y = _World2Object[1].z;
					  v_21.z = _World2Object[2].z;
					  v_21.w = _World2Object[3].z;
					  highp vec3 tmpvar_22;
					  tmpvar_22 = normalize(((
					    (v_19.xyz * norm_18.x)
					   + 
					    (v_20.xyz * norm_18.y)
					  ) + (v_21.xyz * norm_18.z)));
					  normalWorld_4 = tmpvar_22;
					  tmpvar_10.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD2 = tmpvar_9;
					  xlv_TEXCOORD3 = tmpvar_10;
					  xlv_TEXCOORD4 = tmpvar_16;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp sampler2D _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  mediump vec2 P_8;
					  P_8 = ((xlv_TEXCOORD1.xy / xlv_TEXCOORD1.w) + 0.5);
					  tmpvar_7 = texture2D (_LightTexture0, P_8);
					  highp vec3 LightCoord_9;
					  LightCoord_9 = xlv_TEXCOORD1.xyz;
					  highp float tmpvar_10;
					  tmpvar_10 = dot (LightCoord_9, LightCoord_9);
					  lowp vec4 tmpvar_11;
					  tmpvar_11 = texture2D (_LightTextureB0, vec2(tmpvar_10));
					  lowp float tmpvar_12;
					  highp vec4 shadowCoord_13;
					  shadowCoord_13 = xlv_TEXCOORD2;
					  highp vec4 tmpvar_14;
					  tmpvar_14 = texture2DProj (_ShadowMapTexture, shadowCoord_13);
					  mediump float tmpvar_15;
					  if ((tmpvar_14.x < (shadowCoord_13.z / shadowCoord_13.w))) {
					    tmpvar_15 = _LightShadowData.x;
					  } else {
					    tmpvar_15 = 1.0;
					  };
					  tmpvar_12 = tmpvar_15;
					  c_1 = (c_1 * ((
					    ((float((xlv_TEXCOORD1.z > 0.0)) * tmpvar_7.w) * tmpvar_11.w)
					   * tmpvar_12) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_16;
					  tmpvar_16.w = 1.0;
					  tmpvar_16.xyz = c_1;
					  mediump vec4 xlat_varoutput_17;
					  xlat_varoutput_17.xyz = tmpvar_16.xyz;
					  xlat_varoutput_17.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_17;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_DEPTH" "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec4 tmpvar_14;
					  tmpvar_14 = (_Object2World * _glesVertex);
					  tmpvar_8 = (_LightMatrix0 * tmpvar_14);
					  tmpvar_9 = (unity_World2Shadow[0] * tmpvar_14);
					  highp vec3 tmpvar_15;
					  tmpvar_15 = (_WorldSpaceLightPos0.xyz - (tmpvar_11.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_15;
					  mediump vec3 tmpvar_16;
					  tmpvar_16 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_16;
					  highp vec3 tmpvar_17;
					  tmpvar_17 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_17;
					  highp vec3 norm_18;
					  norm_18 = tmpvar_1;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].x;
					  v_19.y = _World2Object[1].x;
					  v_19.z = _World2Object[2].x;
					  v_19.w = _World2Object[3].x;
					  highp vec4 v_20;
					  v_20.x = _World2Object[0].y;
					  v_20.y = _World2Object[1].y;
					  v_20.z = _World2Object[2].y;
					  v_20.w = _World2Object[3].y;
					  highp vec4 v_21;
					  v_21.x = _World2Object[0].z;
					  v_21.y = _World2Object[1].z;
					  v_21.z = _World2Object[2].z;
					  v_21.w = _World2Object[3].z;
					  highp vec3 tmpvar_22;
					  tmpvar_22 = normalize(((
					    (v_19.xyz * norm_18.x)
					   + 
					    (v_20.xyz * norm_18.y)
					  ) + (v_21.xyz * norm_18.z)));
					  normalWorld_4 = tmpvar_22;
					  tmpvar_10.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD2 = tmpvar_9;
					  xlv_TEXCOORD3 = tmpvar_10;
					  xlv_TEXCOORD4 = tmpvar_16;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  mediump vec2 P_8;
					  P_8 = ((xlv_TEXCOORD1.xy / xlv_TEXCOORD1.w) + 0.5);
					  tmpvar_7 = texture2D (_LightTexture0, P_8);
					  mediump float tmpvar_9;
					  tmpvar_9 = dot (xlv_TEXCOORD1.xyz, xlv_TEXCOORD1.xyz);
					  lowp vec4 tmpvar_10;
					  tmpvar_10 = texture2D (_LightTextureB0, vec2(tmpvar_9));
					  lowp float tmpvar_11;
					  highp vec4 shadowCoord_12;
					  shadowCoord_12 = xlv_TEXCOORD2;
					  mediump float shadow_13;
					  lowp float tmpvar_14;
					  tmpvar_14 = shadow2DProjEXT (_ShadowMapTexture, shadowCoord_12);
					  mediump float tmpvar_15;
					  tmpvar_15 = tmpvar_14;
					  shadow_13 = (_LightShadowData.x + (tmpvar_15 * (1.0 - _LightShadowData.x)));
					  tmpvar_11 = shadow_13;
					  c_1 = (c_1 * ((
					    ((float((xlv_TEXCOORD1.z > 0.0)) * tmpvar_7.w) * tmpvar_10.w)
					   * tmpvar_11) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_16;
					  tmpvar_16.w = 1.0;
					  tmpvar_16.xyz = c_1;
					  mediump vec4 xlat_varoutput_17;
					  xlat_varoutput_17.xyz = tmpvar_16.xyz;
					  xlat_varoutput_17.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_17;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  highp vec3 tmpvar_13;
					  tmpvar_13 = (_WorldSpaceLightPos0.xyz - (tmpvar_10.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD3 = tmpvar_9;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp float tmpvar_7;
					  highp float tmpvar_8;
					  tmpvar_8 = max (float((texture2DProj (_ShadowMapTexture, xlv_TEXCOORD1).x > 
					    (xlv_TEXCOORD1.z / xlv_TEXCOORD1.w)
					  )), _LightShadowData.x);
					  tmpvar_7 = tmpvar_8;
					  c_1 = (c_1 * (tmpvar_7 * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_9;
					  tmpvar_9.w = 1.0;
					  tmpvar_9.xyz = c_1;
					  mediump vec4 xlat_varoutput_10;
					  xlat_varoutput_10.xyz = tmpvar_9.xyz;
					  xlat_varoutput_10.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_10;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_SCREEN" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec4 tmpvar_13;
					  tmpvar_13 = (_Object2World * _glesVertex);
					  tmpvar_8 = (unity_World2Shadow[0] * tmpvar_13);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = (_WorldSpaceLightPos0.xyz - (tmpvar_10.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_14;
					  highp vec3 tmpvar_15;
					  tmpvar_15 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_15;
					  highp vec3 norm_16;
					  norm_16 = tmpvar_1;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].x;
					  v_17.y = _World2Object[1].x;
					  v_17.z = _World2Object[2].x;
					  v_17.w = _World2Object[3].x;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].y;
					  v_18.y = _World2Object[1].y;
					  v_18.z = _World2Object[2].y;
					  v_18.w = _World2Object[3].y;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].z;
					  v_19.y = _World2Object[1].z;
					  v_19.z = _World2Object[2].z;
					  v_19.w = _World2Object[3].z;
					  highp vec3 tmpvar_20;
					  tmpvar_20 = normalize(((
					    (v_17.xyz * norm_16.x)
					   + 
					    (v_18.xyz * norm_16.y)
					  ) + (v_19.xyz * norm_16.z)));
					  normalWorld_4 = tmpvar_20;
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = (_LightMatrix0 * tmpvar_13).xy;
					  xlv_TEXCOORD2 = tmpvar_8;
					  xlv_TEXCOORD3 = tmpvar_9;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp sampler2D _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  tmpvar_7 = texture2D (_LightTexture0, xlv_TEXCOORD1);
					  lowp float tmpvar_8;
					  highp float tmpvar_9;
					  tmpvar_9 = max (float((texture2DProj (_ShadowMapTexture, xlv_TEXCOORD2).x > 
					    (xlv_TEXCOORD2.z / xlv_TEXCOORD2.w)
					  )), _LightShadowData.x);
					  tmpvar_8 = tmpvar_9;
					  c_1 = (c_1 * ((tmpvar_7.w * tmpvar_8) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_10;
					  tmpvar_10.w = 1.0;
					  tmpvar_10.xyz = c_1;
					  mediump vec4 xlat_varoutput_11;
					  xlat_varoutput_11.xyz = tmpvar_10.xyz;
					  xlat_varoutput_11.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_11;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "POINT" "SHADOWS_CUBE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp vec4 _LightPositionRange;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  mediump vec3 tmpvar_13;
					  tmpvar_13 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  highp vec4 tmpvar_20;
					  tmpvar_20 = (_Object2World * _glesVertex);
					  xlv_TEXCOORD1 = (_LightMatrix0 * tmpvar_20).xyz;
					  xlv_TEXCOORD2 = (tmpvar_20.xyz - _LightPositionRange.xyz);
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_13;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _LightPositionRange;
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp samplerCube _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  highp float tmpvar_7;
					  tmpvar_7 = dot (xlv_TEXCOORD1, xlv_TEXCOORD1);
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_LightTexture0, vec2(tmpvar_7));
					  highp float mydist_9;
					  mydist_9 = ((sqrt(
					    dot (xlv_TEXCOORD2, xlv_TEXCOORD2)
					  ) * _LightPositionRange.w) * 0.97);
					  highp float tmpvar_10;
					  tmpvar_10 = dot (textureCube (_ShadowMapTexture, xlv_TEXCOORD2), vec4(1.0, 0.003921569, 1.53787e-05, 6.030863e-08));
					  mediump float tmpvar_11;
					  if ((tmpvar_10 < mydist_9)) {
					    tmpvar_11 = _LightShadowData.x;
					  } else {
					    tmpvar_11 = 1.0;
					  };
					  c_1 = (c_1 * ((tmpvar_8.w * tmpvar_11) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_12;
					  tmpvar_12.w = 1.0;
					  tmpvar_12.xyz = c_1;
					  mediump vec4 xlat_varoutput_13;
					  xlat_varoutput_13.xyz = tmpvar_12.xyz;
					  xlat_varoutput_13.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_13;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "POINT_COOKIE" "SHADOWS_CUBE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp vec4 _LightPositionRange;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  mediump vec3 tmpvar_13;
					  tmpvar_13 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  highp vec4 tmpvar_20;
					  tmpvar_20 = (_Object2World * _glesVertex);
					  xlv_TEXCOORD1 = (_LightMatrix0 * tmpvar_20).xyz;
					  xlv_TEXCOORD2 = (tmpvar_20.xyz - _LightPositionRange.xyz);
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_13;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _LightPositionRange;
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp samplerCube _ShadowMapTexture;
					uniform lowp samplerCube _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  highp float tmpvar_7;
					  tmpvar_7 = dot (xlv_TEXCOORD1, xlv_TEXCOORD1);
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_LightTextureB0, vec2(tmpvar_7));
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = textureCube (_LightTexture0, xlv_TEXCOORD1);
					  highp float mydist_10;
					  mydist_10 = ((sqrt(
					    dot (xlv_TEXCOORD2, xlv_TEXCOORD2)
					  ) * _LightPositionRange.w) * 0.97);
					  highp float tmpvar_11;
					  tmpvar_11 = dot (textureCube (_ShadowMapTexture, xlv_TEXCOORD2), vec4(1.0, 0.003921569, 1.53787e-05, 6.030863e-08));
					  mediump float tmpvar_12;
					  if ((tmpvar_11 < mydist_10)) {
					    tmpvar_12 = _LightShadowData.x;
					  } else {
					    tmpvar_12 = 1.0;
					  };
					  c_1 = (c_1 * ((
					    (tmpvar_8.w * tmpvar_9.w)
					   * tmpvar_12) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_13;
					  tmpvar_13.w = 1.0;
					  tmpvar_13.xyz = c_1;
					  mediump vec4 xlat_varoutput_14;
					  xlat_varoutput_14.xyz = tmpvar_13.xyz;
					  xlat_varoutput_14.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_14;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  highp vec3 tmpvar_13;
					  tmpvar_13 = (_WorldSpaceLightPos0.xyz - (tmpvar_10.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD3 = tmpvar_9;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp float shadow_7;
					  shadow_7 = (_LightShadowData.x + (shadow2DEXT (_ShadowMapTexture, xlv_TEXCOORD1.xyz) * (1.0 - _LightShadowData.x)));
					  c_1 = (c_1 * (shadow_7 * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_8;
					  tmpvar_8.w = 1.0;
					  tmpvar_8.xyz = c_1;
					  mediump vec4 xlat_varoutput_9;
					  xlat_varoutput_9.xyz = tmpvar_8.xyz;
					  xlat_varoutput_9.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_9;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_SCREEN" "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec2 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec4 tmpvar_14;
					  tmpvar_14 = (_Object2World * _glesVertex);
					  tmpvar_8 = (_LightMatrix0 * tmpvar_14).xy;
					  tmpvar_9 = (unity_World2Shadow[0] * tmpvar_14);
					  highp vec3 tmpvar_15;
					  tmpvar_15 = (_WorldSpaceLightPos0.xyz - (tmpvar_11.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_15;
					  highp vec3 tmpvar_16;
					  tmpvar_16 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_16;
					  highp vec3 norm_17;
					  norm_17 = tmpvar_1;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].x;
					  v_18.y = _World2Object[1].x;
					  v_18.z = _World2Object[2].x;
					  v_18.w = _World2Object[3].x;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].y;
					  v_19.y = _World2Object[1].y;
					  v_19.z = _World2Object[2].y;
					  v_19.w = _World2Object[3].y;
					  highp vec4 v_20;
					  v_20.x = _World2Object[0].z;
					  v_20.y = _World2Object[1].z;
					  v_20.z = _World2Object[2].z;
					  v_20.w = _World2Object[3].z;
					  highp vec3 tmpvar_21;
					  tmpvar_21 = normalize(((
					    (v_18.xyz * norm_17.x)
					   + 
					    (v_19.xyz * norm_17.y)
					  ) + (v_20.xyz * norm_17.z)));
					  normalWorld_4 = tmpvar_21;
					  tmpvar_10.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD2 = tmpvar_9;
					  xlv_TEXCOORD3 = tmpvar_10;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  tmpvar_7 = texture2D (_LightTexture0, xlv_TEXCOORD1);
					  lowp float shadow_8;
					  shadow_8 = (_LightShadowData.x + (shadow2DEXT (_ShadowMapTexture, xlv_TEXCOORD2.xyz) * (1.0 - _LightShadowData.x)));
					  c_1 = (c_1 * ((tmpvar_7.w * shadow_8) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  mediump vec4 tmpvar_9;
					  tmpvar_9.w = 1.0;
					  tmpvar_9.xyz = c_1;
					  mediump vec4 xlat_varoutput_10;
					  xlat_varoutput_10.xyz = tmpvar_9.xyz;
					  xlat_varoutput_10.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_10;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "POINT" "SHADOWS_OFF" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  mediump vec3 tmpvar_13;
					  tmpvar_13 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_20;
					  tmpvar_20 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_8.x = tmpvar_20;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  xlv_TEXCOORD1 = (_LightMatrix0 * (_Object2World * _glesVertex)).xyz;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_13;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  highp float tmpvar_7;
					  tmpvar_7 = dot (xlv_TEXCOORD1, xlv_TEXCOORD1);
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_LightTexture0, vec2(tmpvar_7));
					  c_1 = (c_1 * (tmpvar_8.w * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_9;
					  tmpvar_9.w = 1.0;
					  tmpvar_9.xyz = c_1;
					  mediump vec4 xlat_varoutput_10;
					  xlat_varoutput_10.xyz = tmpvar_9.xyz;
					  xlat_varoutput_10.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_10;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  highp vec3 tmpvar_13;
					  tmpvar_13 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_13;
					  highp vec3 norm_14;
					  norm_14 = tmpvar_1;
					  highp vec4 v_15;
					  v_15.x = _World2Object[0].x;
					  v_15.y = _World2Object[1].x;
					  v_15.z = _World2Object[2].x;
					  v_15.w = _World2Object[3].x;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].y;
					  v_16.y = _World2Object[1].y;
					  v_16.z = _World2Object[2].y;
					  v_16.w = _World2Object[3].y;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].z;
					  v_17.y = _World2Object[1].z;
					  v_17.z = _World2Object[2].z;
					  v_17.w = _World2Object[3].z;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = normalize(((
					    (v_15.xyz * norm_14.x)
					   + 
					    (v_16.xyz * norm_14.y)
					  ) + (v_17.xyz * norm_14.z)));
					  normalWorld_4 = tmpvar_18;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_19;
					  tmpvar_19 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_8.x = tmpvar_19;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  c_1 = (c_1 * clamp (dot (xlv_TEXCOORD5, xlv_TEXCOORD4), 0.0, 1.0));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_7;
					  tmpvar_7.w = 1.0;
					  tmpvar_7.xyz = c_1;
					  mediump vec4 xlat_varoutput_8;
					  xlat_varoutput_8.xyz = tmpvar_7.xyz;
					  xlat_varoutput_8.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_8;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_OFF" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  tmpvar_8 = (_LightMatrix0 * (_Object2World * _glesVertex));
					  highp vec3 tmpvar_13;
					  tmpvar_13 = (_WorldSpaceLightPos0.xyz - (tmpvar_10.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_13;
					  mediump vec3 tmpvar_14;
					  tmpvar_14 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_14;
					  highp vec3 tmpvar_15;
					  tmpvar_15 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_15;
					  highp vec3 norm_16;
					  norm_16 = tmpvar_1;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].x;
					  v_17.y = _World2Object[1].x;
					  v_17.z = _World2Object[2].x;
					  v_17.w = _World2Object[3].x;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].y;
					  v_18.y = _World2Object[1].y;
					  v_18.z = _World2Object[2].y;
					  v_18.w = _World2Object[3].y;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].z;
					  v_19.y = _World2Object[1].z;
					  v_19.z = _World2Object[2].z;
					  v_19.w = _World2Object[3].z;
					  highp vec3 tmpvar_20;
					  tmpvar_20 = normalize(((
					    (v_17.xyz * norm_16.x)
					   + 
					    (v_18.xyz * norm_16.y)
					  ) + (v_19.xyz * norm_16.z)));
					  normalWorld_4 = tmpvar_20;
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_21;
					  tmpvar_21 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_9.x = tmpvar_21;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD3 = tmpvar_9;
					  xlv_TEXCOORD4 = tmpvar_14;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  mediump vec2 P_8;
					  P_8 = ((xlv_TEXCOORD1.xy / xlv_TEXCOORD1.w) + 0.5);
					  tmpvar_7 = texture2D (_LightTexture0, P_8);
					  highp vec3 LightCoord_9;
					  LightCoord_9 = xlv_TEXCOORD1.xyz;
					  highp float tmpvar_10;
					  tmpvar_10 = dot (LightCoord_9, LightCoord_9);
					  lowp vec4 tmpvar_11;
					  tmpvar_11 = texture2D (_LightTextureB0, vec2(tmpvar_10));
					  c_1 = (c_1 * ((
					    (float((xlv_TEXCOORD1.z > 0.0)) * tmpvar_7.w)
					   * tmpvar_11.w) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_12;
					  tmpvar_12.w = 1.0;
					  tmpvar_12.xyz = c_1;
					  mediump vec4 xlat_varoutput_13;
					  xlat_varoutput_13.xyz = tmpvar_12.xyz;
					  xlat_varoutput_13.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_13;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "POINT_COOKIE" "SHADOWS_OFF" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  mediump vec3 tmpvar_13;
					  tmpvar_13 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_20;
					  tmpvar_20 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_8.x = tmpvar_20;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  xlv_TEXCOORD1 = (_LightMatrix0 * (_Object2World * _glesVertex)).xyz;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_13;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform lowp samplerCube _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  highp float tmpvar_7;
					  tmpvar_7 = dot (xlv_TEXCOORD1, xlv_TEXCOORD1);
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_LightTextureB0, vec2(tmpvar_7));
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = textureCube (_LightTexture0, xlv_TEXCOORD1);
					  c_1 = (c_1 * ((tmpvar_8.w * tmpvar_9.w) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_10;
					  tmpvar_10.w = 1.0;
					  tmpvar_10.xyz = c_1;
					  mediump vec4 xlat_varoutput_11;
					  xlat_varoutput_11.xyz = tmpvar_10.xyz;
					  xlat_varoutput_11.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_11;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_OFF" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  highp vec3 tmpvar_13;
					  tmpvar_13 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_13;
					  highp vec3 norm_14;
					  norm_14 = tmpvar_1;
					  highp vec4 v_15;
					  v_15.x = _World2Object[0].x;
					  v_15.y = _World2Object[1].x;
					  v_15.z = _World2Object[2].x;
					  v_15.w = _World2Object[3].x;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].y;
					  v_16.y = _World2Object[1].y;
					  v_16.z = _World2Object[2].y;
					  v_16.w = _World2Object[3].y;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].z;
					  v_17.y = _World2Object[1].z;
					  v_17.z = _World2Object[2].z;
					  v_17.w = _World2Object[3].z;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = normalize(((
					    (v_15.xyz * norm_14.x)
					   + 
					    (v_16.xyz * norm_14.y)
					  ) + (v_17.xyz * norm_14.z)));
					  normalWorld_4 = tmpvar_18;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_19;
					  tmpvar_19 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_8.x = tmpvar_19;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  xlv_TEXCOORD1 = (_LightMatrix0 * (_Object2World * _glesVertex)).xy;
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  tmpvar_7 = texture2D (_LightTexture0, xlv_TEXCOORD1);
					  c_1 = (c_1 * (tmpvar_7.w * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_8;
					  tmpvar_8.w = 1.0;
					  tmpvar_8.xyz = c_1;
					  mediump vec4 xlat_varoutput_9;
					  xlat_varoutput_9.xyz = tmpvar_8.xyz;
					  xlat_varoutput_9.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_9;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_DEPTH" "FOG_LINEAR" "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec4 tmpvar_14;
					  tmpvar_14 = (_Object2World * _glesVertex);
					  tmpvar_8 = (_LightMatrix0 * tmpvar_14);
					  tmpvar_9 = (unity_World2Shadow[0] * tmpvar_14);
					  highp vec3 tmpvar_15;
					  tmpvar_15 = (_WorldSpaceLightPos0.xyz - (tmpvar_11.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_15;
					  mediump vec3 tmpvar_16;
					  tmpvar_16 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_16;
					  highp vec3 tmpvar_17;
					  tmpvar_17 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_17;
					  highp vec3 norm_18;
					  norm_18 = tmpvar_1;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].x;
					  v_19.y = _World2Object[1].x;
					  v_19.z = _World2Object[2].x;
					  v_19.w = _World2Object[3].x;
					  highp vec4 v_20;
					  v_20.x = _World2Object[0].y;
					  v_20.y = _World2Object[1].y;
					  v_20.z = _World2Object[2].y;
					  v_20.w = _World2Object[3].y;
					  highp vec4 v_21;
					  v_21.x = _World2Object[0].z;
					  v_21.y = _World2Object[1].z;
					  v_21.z = _World2Object[2].z;
					  v_21.w = _World2Object[3].z;
					  highp vec3 tmpvar_22;
					  tmpvar_22 = normalize(((
					    (v_19.xyz * norm_18.x)
					   + 
					    (v_20.xyz * norm_18.y)
					  ) + (v_21.xyz * norm_18.z)));
					  normalWorld_4 = tmpvar_22;
					  tmpvar_10.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_23;
					  tmpvar_23 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_10.x = tmpvar_23;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD2 = tmpvar_9;
					  xlv_TEXCOORD3 = tmpvar_10;
					  xlv_TEXCOORD4 = tmpvar_16;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp sampler2D _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  mediump vec2 P_8;
					  P_8 = ((xlv_TEXCOORD1.xy / xlv_TEXCOORD1.w) + 0.5);
					  tmpvar_7 = texture2D (_LightTexture0, P_8);
					  highp vec3 LightCoord_9;
					  LightCoord_9 = xlv_TEXCOORD1.xyz;
					  highp float tmpvar_10;
					  tmpvar_10 = dot (LightCoord_9, LightCoord_9);
					  lowp vec4 tmpvar_11;
					  tmpvar_11 = texture2D (_LightTextureB0, vec2(tmpvar_10));
					  lowp float tmpvar_12;
					  highp vec4 shadowCoord_13;
					  shadowCoord_13 = xlv_TEXCOORD2;
					  highp vec4 tmpvar_14;
					  tmpvar_14 = texture2DProj (_ShadowMapTexture, shadowCoord_13);
					  mediump float tmpvar_15;
					  if ((tmpvar_14.x < (shadowCoord_13.z / shadowCoord_13.w))) {
					    tmpvar_15 = _LightShadowData.x;
					  } else {
					    tmpvar_15 = 1.0;
					  };
					  tmpvar_12 = tmpvar_15;
					  c_1 = (c_1 * ((
					    ((float((xlv_TEXCOORD1.z > 0.0)) * tmpvar_7.w) * tmpvar_11.w)
					   * tmpvar_12) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_16;
					  tmpvar_16.w = 1.0;
					  tmpvar_16.xyz = c_1;
					  mediump vec4 xlat_varoutput_17;
					  xlat_varoutput_17.xyz = tmpvar_16.xyz;
					  xlat_varoutput_17.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_17;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_DEPTH" "SHADOWS_NATIVE" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec4 tmpvar_14;
					  tmpvar_14 = (_Object2World * _glesVertex);
					  tmpvar_8 = (_LightMatrix0 * tmpvar_14);
					  tmpvar_9 = (unity_World2Shadow[0] * tmpvar_14);
					  highp vec3 tmpvar_15;
					  tmpvar_15 = (_WorldSpaceLightPos0.xyz - (tmpvar_11.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_15;
					  mediump vec3 tmpvar_16;
					  tmpvar_16 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_16;
					  highp vec3 tmpvar_17;
					  tmpvar_17 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_17;
					  highp vec3 norm_18;
					  norm_18 = tmpvar_1;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].x;
					  v_19.y = _World2Object[1].x;
					  v_19.z = _World2Object[2].x;
					  v_19.w = _World2Object[3].x;
					  highp vec4 v_20;
					  v_20.x = _World2Object[0].y;
					  v_20.y = _World2Object[1].y;
					  v_20.z = _World2Object[2].y;
					  v_20.w = _World2Object[3].y;
					  highp vec4 v_21;
					  v_21.x = _World2Object[0].z;
					  v_21.y = _World2Object[1].z;
					  v_21.z = _World2Object[2].z;
					  v_21.w = _World2Object[3].z;
					  highp vec3 tmpvar_22;
					  tmpvar_22 = normalize(((
					    (v_19.xyz * norm_18.x)
					   + 
					    (v_20.xyz * norm_18.y)
					  ) + (v_21.xyz * norm_18.z)));
					  normalWorld_4 = tmpvar_22;
					  tmpvar_10.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_23;
					  tmpvar_23 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_10.x = tmpvar_23;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD2 = tmpvar_9;
					  xlv_TEXCOORD3 = tmpvar_10;
					  xlv_TEXCOORD4 = tmpvar_16;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  mediump vec2 P_8;
					  P_8 = ((xlv_TEXCOORD1.xy / xlv_TEXCOORD1.w) + 0.5);
					  tmpvar_7 = texture2D (_LightTexture0, P_8);
					  mediump float tmpvar_9;
					  tmpvar_9 = dot (xlv_TEXCOORD1.xyz, xlv_TEXCOORD1.xyz);
					  lowp vec4 tmpvar_10;
					  tmpvar_10 = texture2D (_LightTextureB0, vec2(tmpvar_9));
					  lowp float tmpvar_11;
					  highp vec4 shadowCoord_12;
					  shadowCoord_12 = xlv_TEXCOORD2;
					  mediump float shadow_13;
					  lowp float tmpvar_14;
					  tmpvar_14 = shadow2DProjEXT (_ShadowMapTexture, shadowCoord_12);
					  mediump float tmpvar_15;
					  tmpvar_15 = tmpvar_14;
					  shadow_13 = (_LightShadowData.x + (tmpvar_15 * (1.0 - _LightShadowData.x)));
					  tmpvar_11 = shadow_13;
					  c_1 = (c_1 * ((
					    ((float((xlv_TEXCOORD1.z > 0.0)) * tmpvar_7.w) * tmpvar_10.w)
					   * tmpvar_11) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_16;
					  tmpvar_16.w = 1.0;
					  tmpvar_16.xyz = c_1;
					  mediump vec4 xlat_varoutput_17;
					  xlat_varoutput_17.xyz = tmpvar_16.xyz;
					  xlat_varoutput_17.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_17;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  highp vec3 tmpvar_13;
					  tmpvar_13 = (_WorldSpaceLightPos0.xyz - (tmpvar_10.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_20;
					  tmpvar_20 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_9.x = tmpvar_20;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD3 = tmpvar_9;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp float tmpvar_7;
					  highp float tmpvar_8;
					  tmpvar_8 = max (float((texture2DProj (_ShadowMapTexture, xlv_TEXCOORD1).x > 
					    (xlv_TEXCOORD1.z / xlv_TEXCOORD1.w)
					  )), _LightShadowData.x);
					  tmpvar_7 = tmpvar_8;
					  c_1 = (c_1 * (tmpvar_7 * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_9;
					  tmpvar_9.w = 1.0;
					  tmpvar_9.xyz = c_1;
					  mediump vec4 xlat_varoutput_10;
					  xlat_varoutput_10.xyz = tmpvar_9.xyz;
					  xlat_varoutput_10.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_10;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_SCREEN" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec4 tmpvar_13;
					  tmpvar_13 = (_Object2World * _glesVertex);
					  tmpvar_8 = (unity_World2Shadow[0] * tmpvar_13);
					  highp vec3 tmpvar_14;
					  tmpvar_14 = (_WorldSpaceLightPos0.xyz - (tmpvar_10.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_14;
					  highp vec3 tmpvar_15;
					  tmpvar_15 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_15;
					  highp vec3 norm_16;
					  norm_16 = tmpvar_1;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].x;
					  v_17.y = _World2Object[1].x;
					  v_17.z = _World2Object[2].x;
					  v_17.w = _World2Object[3].x;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].y;
					  v_18.y = _World2Object[1].y;
					  v_18.z = _World2Object[2].y;
					  v_18.w = _World2Object[3].y;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].z;
					  v_19.y = _World2Object[1].z;
					  v_19.z = _World2Object[2].z;
					  v_19.w = _World2Object[3].z;
					  highp vec3 tmpvar_20;
					  tmpvar_20 = normalize(((
					    (v_17.xyz * norm_16.x)
					   + 
					    (v_18.xyz * norm_16.y)
					  ) + (v_19.xyz * norm_16.z)));
					  normalWorld_4 = tmpvar_20;
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_21;
					  tmpvar_21 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_9.x = tmpvar_21;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = (_LightMatrix0 * tmpvar_13).xy;
					  xlv_TEXCOORD2 = tmpvar_8;
					  xlv_TEXCOORD3 = tmpvar_9;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp sampler2D _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  tmpvar_7 = texture2D (_LightTexture0, xlv_TEXCOORD1);
					  lowp float tmpvar_8;
					  highp float tmpvar_9;
					  tmpvar_9 = max (float((texture2DProj (_ShadowMapTexture, xlv_TEXCOORD2).x > 
					    (xlv_TEXCOORD2.z / xlv_TEXCOORD2.w)
					  )), _LightShadowData.x);
					  tmpvar_8 = tmpvar_9;
					  c_1 = (c_1 * ((tmpvar_7.w * tmpvar_8) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_10;
					  tmpvar_10.w = 1.0;
					  tmpvar_10.xyz = c_1;
					  mediump vec4 xlat_varoutput_11;
					  xlat_varoutput_11.xyz = tmpvar_10.xyz;
					  xlat_varoutput_11.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_11;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "POINT" "SHADOWS_CUBE" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp vec4 _LightPositionRange;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  mediump vec3 tmpvar_13;
					  tmpvar_13 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_20;
					  tmpvar_20 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_8.x = tmpvar_20;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  highp vec4 tmpvar_21;
					  tmpvar_21 = (_Object2World * _glesVertex);
					  xlv_TEXCOORD1 = (_LightMatrix0 * tmpvar_21).xyz;
					  xlv_TEXCOORD2 = (tmpvar_21.xyz - _LightPositionRange.xyz);
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_13;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _LightPositionRange;
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp samplerCube _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  highp float tmpvar_7;
					  tmpvar_7 = dot (xlv_TEXCOORD1, xlv_TEXCOORD1);
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_LightTexture0, vec2(tmpvar_7));
					  highp float mydist_9;
					  mydist_9 = ((sqrt(
					    dot (xlv_TEXCOORD2, xlv_TEXCOORD2)
					  ) * _LightPositionRange.w) * 0.97);
					  highp float tmpvar_10;
					  tmpvar_10 = dot (textureCube (_ShadowMapTexture, xlv_TEXCOORD2), vec4(1.0, 0.003921569, 1.53787e-05, 6.030863e-08));
					  mediump float tmpvar_11;
					  if ((tmpvar_10 < mydist_9)) {
					    tmpvar_11 = _LightShadowData.x;
					  } else {
					    tmpvar_11 = 1.0;
					  };
					  c_1 = (c_1 * ((tmpvar_8.w * tmpvar_11) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_12;
					  tmpvar_12.w = 1.0;
					  tmpvar_12.xyz = c_1;
					  mediump vec4 xlat_varoutput_13;
					  xlat_varoutput_13.xyz = tmpvar_12.xyz;
					  xlat_varoutput_13.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_13;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "POINT_COOKIE" "SHADOWS_CUBE" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp vec4 _LightPositionRange;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  highp vec4 tmpvar_9;
					  tmpvar_9 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_10;
					  texcoord_10.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_11;
					  if ((_UVSec == 0.0)) {
					    tmpvar_11 = tmpvar_2;
					  } else {
					    tmpvar_11 = tmpvar_3;
					  };
					  texcoord_10.zw = ((tmpvar_11 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec3 tmpvar_12;
					  tmpvar_12 = (_WorldSpaceLightPos0.xyz - (tmpvar_9.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_12;
					  mediump vec3 tmpvar_13;
					  tmpvar_13 = normalize(lightDir_6);
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_9.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_8.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_20;
					  tmpvar_20 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_8.x = tmpvar_20;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_10;
					  highp vec4 tmpvar_21;
					  tmpvar_21 = (_Object2World * _glesVertex);
					  xlv_TEXCOORD1 = (_LightMatrix0 * tmpvar_21).xyz;
					  xlv_TEXCOORD2 = (tmpvar_21.xyz - _LightPositionRange.xyz);
					  xlv_TEXCOORD3 = tmpvar_8;
					  xlv_TEXCOORD4 = tmpvar_13;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _LightPositionRange;
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform highp samplerCube _ShadowMapTexture;
					uniform lowp samplerCube _LightTexture0;
					uniform sampler2D _LightTextureB0;
					varying highp vec4 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  highp float tmpvar_7;
					  tmpvar_7 = dot (xlv_TEXCOORD1, xlv_TEXCOORD1);
					  lowp vec4 tmpvar_8;
					  tmpvar_8 = texture2D (_LightTextureB0, vec2(tmpvar_7));
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = textureCube (_LightTexture0, xlv_TEXCOORD1);
					  highp float mydist_10;
					  mydist_10 = ((sqrt(
					    dot (xlv_TEXCOORD2, xlv_TEXCOORD2)
					  ) * _LightPositionRange.w) * 0.97);
					  highp float tmpvar_11;
					  tmpvar_11 = dot (textureCube (_ShadowMapTexture, xlv_TEXCOORD2), vec4(1.0, 0.003921569, 1.53787e-05, 6.030863e-08));
					  mediump float tmpvar_12;
					  if ((tmpvar_11 < mydist_10)) {
					    tmpvar_12 = _LightShadowData.x;
					  } else {
					    tmpvar_12 = 1.0;
					  };
					  c_1 = (c_1 * ((
					    (tmpvar_8.w * tmpvar_9.w)
					   * tmpvar_12) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_13;
					  tmpvar_13.w = 1.0;
					  tmpvar_13.xyz = c_1;
					  mediump vec4 xlat_varoutput_14;
					  xlat_varoutput_14.xyz = tmpvar_13.xyz;
					  xlat_varoutput_14.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_14;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec4 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_11;
					  texcoord_11.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_12;
					  if ((_UVSec == 0.0)) {
					    tmpvar_12 = tmpvar_2;
					  } else {
					    tmpvar_12 = tmpvar_3;
					  };
					  texcoord_11.zw = ((tmpvar_12 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  tmpvar_8 = (unity_World2Shadow[0] * (_Object2World * _glesVertex));
					  highp vec3 tmpvar_13;
					  tmpvar_13 = (_WorldSpaceLightPos0.xyz - (tmpvar_10.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_13;
					  highp vec3 tmpvar_14;
					  tmpvar_14 = normalize((tmpvar_10.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_14;
					  highp vec3 norm_15;
					  norm_15 = tmpvar_1;
					  highp vec4 v_16;
					  v_16.x = _World2Object[0].x;
					  v_16.y = _World2Object[1].x;
					  v_16.z = _World2Object[2].x;
					  v_16.w = _World2Object[3].x;
					  highp vec4 v_17;
					  v_17.x = _World2Object[0].y;
					  v_17.y = _World2Object[1].y;
					  v_17.z = _World2Object[2].y;
					  v_17.w = _World2Object[3].y;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].z;
					  v_18.y = _World2Object[1].z;
					  v_18.z = _World2Object[2].z;
					  v_18.w = _World2Object[3].z;
					  highp vec3 tmpvar_19;
					  tmpvar_19 = normalize(((
					    (v_16.xyz * norm_15.x)
					   + 
					    (v_17.xyz * norm_15.y)
					  ) + (v_18.xyz * norm_15.z)));
					  normalWorld_4 = tmpvar_19;
					  tmpvar_9.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_20;
					  tmpvar_20 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_9.x = tmpvar_20;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_11;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD3 = tmpvar_9;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec4 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp float shadow_7;
					  shadow_7 = (_LightShadowData.x + (shadow2DEXT (_ShadowMapTexture, xlv_TEXCOORD1.xyz) * (1.0 - _LightShadowData.x)));
					  c_1 = (c_1 * (shadow_7 * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_8;
					  tmpvar_8.w = 1.0;
					  tmpvar_8.xyz = c_1;
					  mediump vec4 xlat_varoutput_9;
					  xlat_varoutput_9.xyz = tmpvar_8.xyz;
					  xlat_varoutput_9.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_9;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "FOG_LINEAR" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					attribute vec4 _glesMultiTexCoord1;
					uniform highp vec3 _WorldSpaceCameraPos;
					uniform mediump vec4 _WorldSpaceLightPos0;
					uniform highp mat4 unity_World2Shadow[4];
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp vec4 unity_FogParams;
					uniform highp vec4 _MainTex_ST;
					uniform highp vec4 _DetailAlbedoMap_ST;
					uniform mediump float _UVSec;
					uniform mediump mat4 _LightMatrix0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 tmpvar_1;
					  tmpvar_1 = _glesNormal;
					  highp vec2 tmpvar_2;
					  tmpvar_2 = _glesMultiTexCoord0.xy;
					  highp vec2 tmpvar_3;
					  tmpvar_3 = _glesMultiTexCoord1.xy;
					  mediump vec3 normalWorld_4;
					  mediump vec3 eyeVec_5;
					  mediump vec3 lightDir_6;
					  highp vec4 tmpvar_7;
					  mediump vec2 tmpvar_8;
					  mediump vec4 tmpvar_9;
					  mediump vec4 tmpvar_10;
					  highp vec4 tmpvar_11;
					  tmpvar_11 = (_Object2World * _glesVertex);
					  tmpvar_7 = (glstate_matrix_mvp * _glesVertex);
					  highp vec4 texcoord_12;
					  texcoord_12.xy = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  highp vec2 tmpvar_13;
					  if ((_UVSec == 0.0)) {
					    tmpvar_13 = tmpvar_2;
					  } else {
					    tmpvar_13 = tmpvar_3;
					  };
					  texcoord_12.zw = ((tmpvar_13 * _DetailAlbedoMap_ST.xy) + _DetailAlbedoMap_ST.zw);
					  highp vec4 tmpvar_14;
					  tmpvar_14 = (_Object2World * _glesVertex);
					  tmpvar_8 = (_LightMatrix0 * tmpvar_14).xy;
					  tmpvar_9 = (unity_World2Shadow[0] * tmpvar_14);
					  highp vec3 tmpvar_15;
					  tmpvar_15 = (_WorldSpaceLightPos0.xyz - (tmpvar_11.xyz * _WorldSpaceLightPos0.w));
					  lightDir_6 = tmpvar_15;
					  highp vec3 tmpvar_16;
					  tmpvar_16 = normalize((tmpvar_11.xyz - _WorldSpaceCameraPos));
					  eyeVec_5 = tmpvar_16;
					  highp vec3 norm_17;
					  norm_17 = tmpvar_1;
					  highp vec4 v_18;
					  v_18.x = _World2Object[0].x;
					  v_18.y = _World2Object[1].x;
					  v_18.z = _World2Object[2].x;
					  v_18.w = _World2Object[3].x;
					  highp vec4 v_19;
					  v_19.x = _World2Object[0].y;
					  v_19.y = _World2Object[1].y;
					  v_19.z = _World2Object[2].y;
					  v_19.w = _World2Object[3].y;
					  highp vec4 v_20;
					  v_20.x = _World2Object[0].z;
					  v_20.y = _World2Object[1].z;
					  v_20.z = _World2Object[2].z;
					  v_20.w = _World2Object[3].z;
					  highp vec3 tmpvar_21;
					  tmpvar_21 = normalize(((
					    (v_18.xyz * norm_17.x)
					   + 
					    (v_19.xyz * norm_17.y)
					  ) + (v_20.xyz * norm_17.z)));
					  normalWorld_4 = tmpvar_21;
					  tmpvar_10.yzw = (eyeVec_5 - (2.0 * (
					    dot (normalWorld_4, eyeVec_5)
					   * normalWorld_4)));
					  highp float tmpvar_22;
					  tmpvar_22 = ((tmpvar_7.z * unity_FogParams.z) + unity_FogParams.w);
					  tmpvar_10.x = tmpvar_22;
					  gl_Position = tmpvar_7;
					  xlv_TEXCOORD0 = texcoord_12;
					  xlv_TEXCOORD1 = tmpvar_8;
					  xlv_TEXCOORD2 = tmpvar_9;
					  xlv_TEXCOORD3 = tmpvar_10;
					  xlv_TEXCOORD4 = lightDir_6;
					  xlv_TEXCOORD5 = normalWorld_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform mediump vec4 _LightShadowData;
					uniform mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform lowp vec4 _LightColor0;
					uniform sampler2D unity_NHxRoughness;
					uniform mediump vec4 _Color;
					uniform sampler2D _MainTex;
					uniform mediump float _Metallic;
					uniform mediump float _Glossiness;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					uniform sampler2D _LightTexture0;
					varying highp vec4 xlv_TEXCOORD0;
					varying mediump vec2 xlv_TEXCOORD1;
					varying mediump vec4 xlv_TEXCOORD2;
					varying mediump vec4 xlv_TEXCOORD3;
					varying mediump vec3 xlv_TEXCOORD4;
					varying mediump vec3 xlv_TEXCOORD5;
					void main ()
					{
					  mediump vec3 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0.xy);
					  mediump vec3 tmpvar_3;
					  tmpvar_3 = (_Color.xyz * tmpvar_2.xyz);
					  mediump float tmpvar_4;
					  tmpvar_4 = dot (xlv_TEXCOORD3.yzw, xlv_TEXCOORD4);
					  mediump vec2 tmpvar_5;
					  tmpvar_5.x = ((tmpvar_4 * tmpvar_4) * (tmpvar_4 * tmpvar_4));
					  tmpvar_5.y = (1.0 - _Glossiness);
					  lowp vec4 tmpvar_6;
					  tmpvar_6 = texture2D (unity_NHxRoughness, tmpvar_5);
					  c_1 = (((tmpvar_3 * 
					    (unity_ColorSpaceDielectricSpec.w - (_Metallic * unity_ColorSpaceDielectricSpec.w))
					  ) + (
					    (tmpvar_6.w * 16.0)
					   * 
					    mix (unity_ColorSpaceDielectricSpec.xyz, tmpvar_3, vec3(_Metallic))
					  )) * _LightColor0.xyz);
					  lowp vec4 tmpvar_7;
					  tmpvar_7 = texture2D (_LightTexture0, xlv_TEXCOORD1);
					  lowp float shadow_8;
					  shadow_8 = (_LightShadowData.x + (shadow2DEXT (_ShadowMapTexture, xlv_TEXCOORD2.xyz) * (1.0 - _LightShadowData.x)));
					  c_1 = (c_1 * ((tmpvar_7.w * shadow_8) * clamp (
					    dot (xlv_TEXCOORD5, xlv_TEXCOORD4)
					  , 0.0, 1.0)));
					  c_1 = (c_1 * vec3(clamp (xlv_TEXCOORD3.x, 0.0, 1.0)));
					  mediump vec4 tmpvar_9;
					  tmpvar_9.w = 1.0;
					  tmpvar_9.xyz = c_1;
					  mediump vec4 xlat_varoutput_10;
					  xlat_varoutput_10.xyz = tmpvar_9.xyz;
					  xlat_varoutput_10.w = 1.0;
					  gl_FragData[0] = xlat_varoutput_10;
					}
					
					
					#endif
}
}
Program "fp" {
SubProgram "gles " {
Keywords { "POINT" "SHADOWS_OFF" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" }
					
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_OFF" }
					
}
SubProgram "gles " {
Keywords { "POINT_COOKIE" "SHADOWS_OFF" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_OFF" }
					
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_DEPTH" "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_DEPTH" "SHADOWS_NATIVE" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_SCREEN" }
					
}
SubProgram "gles " {
Keywords { "POINT" "SHADOWS_CUBE" }
					
}
SubProgram "gles " {
Keywords { "POINT_COOKIE" "SHADOWS_CUBE" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_SCREEN" "SHADOWS_NATIVE" }
					
}
SubProgram "gles " {
Keywords { "POINT" "SHADOWS_OFF" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_OFF" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_OFF" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "POINT_COOKIE" "SHADOWS_OFF" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_OFF" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_DEPTH" "FOG_LINEAR" "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SPOT" "SHADOWS_DEPTH" "SHADOWS_NATIVE" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_SCREEN" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "POINT" "SHADOWS_CUBE" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "POINT_COOKIE" "SHADOWS_CUBE" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "FOG_LINEAR" }
					
}
SubProgram "gles " {
Keywords { "DIRECTIONAL_COOKIE" "SHADOWS_SCREEN" "SHADOWS_NATIVE" "FOG_LINEAR" }
					
}
}
 }
 Pass {
  Name "SHADOWCASTER"
  Tags { "LIGHTMODE"="SHADOWCASTER" "SHADOWSUPPORT"="true" "RenderType"="Opaque" "PerformanceChecks"="False" }
  GpuProgramID 488501
Program "vp" {
SubProgram "gles " {
Keywords { "SHADOWS_DEPTH" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					uniform highp vec4 _WorldSpaceLightPos0;
					uniform highp vec4 unity_LightShadowBias;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					uniform highp mat4 _World2Object;
					uniform highp mat4 unity_MatrixVP;
					void main ()
					{
					  highp vec3 vertex_1;
					  vertex_1 = _glesVertex.xyz;
					  highp vec4 clipPos_2;
					  if ((unity_LightShadowBias.z != 0.0)) {
					    highp vec4 tmpvar_3;
					    tmpvar_3.w = 1.0;
					    tmpvar_3.xyz = vertex_1;
					    highp vec3 tmpvar_4;
					    tmpvar_4 = (_Object2World * tmpvar_3).xyz;
					    highp vec4 v_5;
					    v_5.x = _World2Object[0].x;
					    v_5.y = _World2Object[1].x;
					    v_5.z = _World2Object[2].x;
					    v_5.w = _World2Object[3].x;
					    highp vec4 v_6;
					    v_6.x = _World2Object[0].y;
					    v_6.y = _World2Object[1].y;
					    v_6.z = _World2Object[2].y;
					    v_6.w = _World2Object[3].y;
					    highp vec4 v_7;
					    v_7.x = _World2Object[0].z;
					    v_7.y = _World2Object[1].z;
					    v_7.z = _World2Object[2].z;
					    v_7.w = _World2Object[3].z;
					    highp vec3 tmpvar_8;
					    tmpvar_8 = normalize(((
					      (v_5.xyz * _glesNormal.x)
					     + 
					      (v_6.xyz * _glesNormal.y)
					    ) + (v_7.xyz * _glesNormal.z)));
					    highp float tmpvar_9;
					    tmpvar_9 = dot (tmpvar_8, normalize((_WorldSpaceLightPos0.xyz - 
					      (tmpvar_4 * _WorldSpaceLightPos0.w)
					    )));
					    highp vec4 tmpvar_10;
					    tmpvar_10.w = 1.0;
					    tmpvar_10.xyz = (tmpvar_4 - (tmpvar_8 * (unity_LightShadowBias.z * 
					      sqrt((1.0 - (tmpvar_9 * tmpvar_9)))
					    )));
					    clipPos_2 = (unity_MatrixVP * tmpvar_10);
					  } else {
					    highp vec4 tmpvar_11;
					    tmpvar_11.w = 1.0;
					    tmpvar_11.xyz = vertex_1;
					    clipPos_2 = (glstate_matrix_mvp * tmpvar_11);
					  };
					  highp vec4 clipPos_12;
					  clipPos_12.xyw = clipPos_2.xyw;
					  clipPos_12.z = (clipPos_2.z + clamp ((unity_LightShadowBias.x / clipPos_2.w), 0.0, 1.0));
					  clipPos_12.z = mix (clipPos_12.z, max (clipPos_12.z, -(clipPos_2.w)), unity_LightShadowBias.y);
					  gl_Position = clipPos_12;
					}
					
					
					#endif
					#ifdef FRAGMENT
					void main ()
					{
					  gl_FragData[0] = vec4(0.0, 0.0, 0.0, 0.0);
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_CUBE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					uniform highp vec4 _LightPositionRange;
					uniform highp mat4 glstate_matrix_mvp;
					uniform highp mat4 _Object2World;
					varying highp vec3 xlv_TEXCOORD0;
					void main ()
					{
					  xlv_TEXCOORD0 = ((_Object2World * _glesVertex).xyz - _LightPositionRange.xyz);
					  gl_Position = (glstate_matrix_mvp * _glesVertex);
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _LightPositionRange;
					uniform highp vec4 unity_LightShadowBias;
					varying highp vec3 xlv_TEXCOORD0;
					void main ()
					{
					  mediump vec4 tmpvar_1;
					  highp vec4 enc_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = fract((vec4(1.0, 255.0, 65025.0, 1.658138e+07) * min (
					    ((sqrt(dot (xlv_TEXCOORD0, xlv_TEXCOORD0)) + unity_LightShadowBias.x) * _LightPositionRange.w)
					  , 0.999)));
					  enc_2 = (tmpvar_3 - (tmpvar_3.yzww * 0.003921569));
					  tmpvar_1 = enc_2;
					  gl_FragData[0] = tmpvar_1;
					}
					
					
					#endif
}
}
Program "fp" {
SubProgram "gles " {
Keywords { "SHADOWS_DEPTH" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_CUBE" }
					
}
}
 }
}
Fallback "VertexLit"
}