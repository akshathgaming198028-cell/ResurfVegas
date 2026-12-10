Shader "Hidden/Internal-PrePassCollectShadows" {
Properties {
 _ShadowMapTexture ("", any) = "" { }
}
SubShader { 
 Pass {
  ZTest Always
  ZWrite Off
  Cull Off
  GpuProgramID 23332
Program "vp" {
SubProgram "gles " {
Keywords { "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp vec4 _LightSplitsNear;
					uniform highp vec4 _LightSplitsFar;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 res_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec3 tmpvar_4;
					  tmpvar_4 = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5.w = 1.0;
					  tmpvar_5.xyz = tmpvar_4;
					  highp vec4 tmpvar_6;
					  tmpvar_6 = (_CameraToWorld * tmpvar_5);
					  bvec4 tmpvar_7;
					  tmpvar_7 = greaterThanEqual (tmpvar_4.zzzz, _LightSplitsNear);
					  bvec4 tmpvar_8;
					  tmpvar_8 = lessThan (tmpvar_4.zzzz, _LightSplitsFar);
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = (vec4(tmpvar_7) * vec4(tmpvar_8));
					  highp vec4 tmpvar_10;
					  tmpvar_10.w = 1.0;
					  tmpvar_10.xyz = (((
					    ((unity_World2Shadow[0] * tmpvar_6).xyz * tmpvar_9.x)
					   + 
					    ((unity_World2Shadow[1] * tmpvar_6).xyz * tmpvar_9.y)
					  ) + (
					    (unity_World2Shadow[2] * tmpvar_6)
					  .xyz * tmpvar_9.z)) + ((unity_World2Shadow[3] * tmpvar_6).xyz * tmpvar_9.w));
					  highp vec4 tmpvar_11;
					  tmpvar_11 = texture2D (_ShadowMapTexture, tmpvar_10.xy);
					  mediump float tmpvar_12;
					  if ((tmpvar_11.x < tmpvar_10.z)) {
					    tmpvar_12 = 0.0;
					  } else {
					    tmpvar_12 = 1.0;
					  };
					  highp float tmpvar_13;
					  tmpvar_13 = clamp (((tmpvar_4.z * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  shadow_2 = (mix (_LightShadowData.x, 1.0, tmpvar_12) + tmpvar_13);
					  mediump vec4 tmpvar_14;
					  tmpvar_14 = vec4(shadow_2);
					  res_1 = tmpvar_14;
					  gl_FragData[0] = res_1;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp vec4 _LightSplitsNear;
					uniform highp vec4 _LightSplitsFar;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 res_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec3 tmpvar_4;
					  tmpvar_4 = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5.w = 1.0;
					  tmpvar_5.xyz = tmpvar_4;
					  highp vec4 tmpvar_6;
					  tmpvar_6 = (_CameraToWorld * tmpvar_5);
					  bvec4 tmpvar_7;
					  tmpvar_7 = greaterThanEqual (tmpvar_4.zzzz, _LightSplitsNear);
					  bvec4 tmpvar_8;
					  tmpvar_8 = lessThan (tmpvar_4.zzzz, _LightSplitsFar);
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = (vec4(tmpvar_7) * vec4(tmpvar_8));
					  highp vec4 tmpvar_10;
					  tmpvar_10.w = 1.0;
					  tmpvar_10.xyz = (((
					    ((unity_World2Shadow[0] * tmpvar_6).xyz * tmpvar_9.x)
					   + 
					    ((unity_World2Shadow[1] * tmpvar_6).xyz * tmpvar_9.y)
					  ) + (
					    (unity_World2Shadow[2] * tmpvar_6)
					  .xyz * tmpvar_9.z)) + ((unity_World2Shadow[3] * tmpvar_6).xyz * tmpvar_9.w));
					  lowp float tmpvar_11;
					  tmpvar_11 = shadow2DEXT (_ShadowMapTexture, tmpvar_10.xyz);
					  mediump float tmpvar_12;
					  tmpvar_12 = tmpvar_11;
					  highp float tmpvar_13;
					  tmpvar_13 = clamp (((tmpvar_4.z * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  shadow_2 = (mix (_LightShadowData.x, 1.0, tmpvar_12) + tmpvar_13);
					  mediump vec4 tmpvar_14;
					  tmpvar_14 = vec4(shadow_2);
					  res_1 = tmpvar_14;
					  gl_FragData[0] = res_1;
					}
					
					
					#endif
}
SubProgram "gles3 " {
Keywords { "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#ifdef VERTEX
					#version 300 es
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					in highp vec4 in_POSITION0;
					in highp vec2 in_TEXCOORD0;
					in highp vec3 in_NORMAL0;
					out highp vec2 vs_TEXCOORD0;
					out highp vec3 vs_TEXCOORD1;
					out highp vec3 vs_TEXCOORD2;
					out highp vec3 vs_TEXCOORD3;
					vec4 t0;
					vec4 t1;
					void main()
					{
					    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
					    vs_TEXCOORD1.xyz = in_NORMAL0.xyz;
					    t0 = in_POSITION0.yyyy * glstate_matrix_mvp[1];
					    t0 = glstate_matrix_mvp[0] * in_POSITION0.xxxx + t0;
					    t0 = glstate_matrix_mvp[2] * in_POSITION0.zzzz + t0;
					    t0 = glstate_matrix_mvp[3] * in_POSITION0.wwww + t0;
					    t1.x = t0.y * _ProjectionParams.x;
					    t1.xyz = t1.xxx * unity_CameraInvProjection[1].xyz;
					    t1.xyz = unity_CameraInvProjection[0].xyz * t0.xxx + t1.xyz;
					    gl_Position = t0;
					    t0.xyz = t1.xyz + (-unity_CameraInvProjection[2].xyz);
					    t1.xyz = t1.xyz + unity_CameraInvProjection[2].xyz;
					    t1.xyz = t1.xyz + unity_CameraInvProjection[3].xyz;
					    t0.xyz = t0.xyz + unity_CameraInvProjection[3].xyz;
					    t0.w = (-t0.z);
					    vs_TEXCOORD2.xyz = t0.xyw;
					    t1.w = (-t1.z);
					    vs_TEXCOORD3.xyz = t1.xyw;
					    return;
					}
					#endif
					#ifdef FRAGMENT
					#version 300 es
					precision highp float;
					precision highp int;
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					uniform highp sampler2D _CameraDepthTexture;
					uniform lowp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
					uniform lowp sampler2D _ShadowMapTexture;
					in highp vec2 vs_TEXCOORD0;
					in highp vec3 vs_TEXCOORD1;
					in highp vec3 vs_TEXCOORD2;
					in highp vec3 vs_TEXCOORD3;
					layout(location = 0) out lowp vec4 SV_Target0;
					vec4 t0;
					vec4 t1;
					lowp vec4 t10_1;
					bvec4 tb1;
					vec4 t2;
					bvec4 tb2;
					vec3 t3;
					mediump float t16_4;
					vec3 t5;
					lowp float t10_5;
					float t10;
					void main()
					{
					    t0.x = texture(_CameraDepthTexture, vs_TEXCOORD0.xy).x;
					    t5.x = _ZBufferParams.x * t0.x + _ZBufferParams.y;
					    t5.x = float(1.0) / t5.x;
					    t10 = (-t5.x) + t0.x;
					    t5.x = unity_OrthoParams.w * t10 + t5.x;
					    t1.xyz = (-vs_TEXCOORD2.xyz) + vs_TEXCOORD3.xyz;
					    t0.xzw = t0.xxx * t1.xyz + vs_TEXCOORD2.xyz;
					    t0.xzw = (-vs_TEXCOORD1.xyz) * t5.xxx + t0.xzw;
					    t1.xyz = t5.xxx * vs_TEXCOORD1.xyz;
					    t0.xyz = unity_OrthoParams.www * t0.xzw + t1.xyz;
					    tb1 = greaterThanEqual(t0.zzzz, _LightSplitsNear);
					    t1 = mix(vec4(0.0, 0.0, 0.0, 0.0), vec4(1.0, 1.0, 1.0, 1.0), vec4(tb1));
					    tb2 = lessThan(t0.zzzz, _LightSplitsFar);
					    t2 = mix(vec4(0.0, 0.0, 0.0, 0.0), vec4(1.0, 1.0, 1.0, 1.0), vec4(tb2));
					    t10_1 = t1 * t2;
					    t2 = t0.yyyy * _CameraToWorld[1];
					    t2 = _CameraToWorld[0] * t0.xxxx + t2;
					    t2 = _CameraToWorld[2] * t0.zzzz + t2;
					    t0.x = t0.z * _LightShadowData.z + _LightShadowData.w;
					    t0.x = clamp(t0.x, 0.0, 1.0);
					    t2 = t2 + _CameraToWorld[3];
					    t5.xyz = t2.yyy * unity_World2Shadow[1][1].xyz;
					    t5.xyz = unity_World2Shadow[1][0].xyz * t2.xxx + t5.xyz;
					    t5.xyz = unity_World2Shadow[1][2].xyz * t2.zzz + t5.xyz;
					    t5.xyz = unity_World2Shadow[1][3].xyz * t2.www + t5.xyz;
					    t5.xyz = t10_1.yyy * t5.xyz;
					    t3.xyz = t2.yyy * unity_World2Shadow[0][1].xyz;
					    t3.xyz = unity_World2Shadow[0][0].xyz * t2.xxx + t3.xyz;
					    t3.xyz = unity_World2Shadow[0][2].xyz * t2.zzz + t3.xyz;
					    t3.xyz = unity_World2Shadow[0][3].xyz * t2.www + t3.xyz;
					    t5.xyz = t3.xyz * t10_1.xxx + t5.xyz;
					    t3.xyz = t2.yyy * unity_World2Shadow[2][1].xyz;
					    t3.xyz = unity_World2Shadow[2][0].xyz * t2.xxx + t3.xyz;
					    t3.xyz = unity_World2Shadow[2][2].xyz * t2.zzz + t3.xyz;
					    t3.xyz = unity_World2Shadow[2][3].xyz * t2.www + t3.xyz;
					    t5.xyz = t3.xyz * t10_1.zzz + t5.xyz;
					    t3.xyz = t2.yyy * unity_World2Shadow[3][1].xyz;
					    t3.xyz = unity_World2Shadow[3][0].xyz * t2.xxx + t3.xyz;
					    t2.xyz = unity_World2Shadow[3][2].xyz * t2.zzz + t3.xyz;
					    t2.xyz = unity_World2Shadow[3][3].xyz * t2.www + t2.xyz;
					    t5.xyz = t2.xyz * t10_1.www + t5.xyz;
					    vec3 txVec19 = vec3(t5.xy,t5.z);
					    t10_5 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec19, 0.0);
					    t16_4 = (-_LightShadowData.x) + 1.0;
					    t16_4 = t10_5 * t16_4 + _LightShadowData.x;
					    t0 = t0.xxxx + vec4(t16_4);
					    SV_Target0 = t0;
					    return;
					}
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp vec4 unity_ShadowSplitSpheres[4];
					uniform highp vec4 unity_ShadowSplitSqRadii;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp vec4 unity_ShadowFadeCenterAndType;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 res_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec4 tmpvar_4;
					  tmpvar_4.w = 1.0;
					  tmpvar_4.xyz = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5 = (_CameraToWorld * tmpvar_4);
					  lowp vec4 weights_6;
					  highp vec3 tmpvar_7;
					  tmpvar_7 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[0].xyz);
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[1].xyz);
					  highp vec3 tmpvar_9;
					  tmpvar_9 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[2].xyz);
					  highp vec3 tmpvar_10;
					  tmpvar_10 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[3].xyz);
					  highp vec4 tmpvar_11;
					  tmpvar_11.x = dot (tmpvar_7, tmpvar_7);
					  tmpvar_11.y = dot (tmpvar_8, tmpvar_8);
					  tmpvar_11.z = dot (tmpvar_9, tmpvar_9);
					  tmpvar_11.w = dot (tmpvar_10, tmpvar_10);
					  bvec4 tmpvar_12;
					  tmpvar_12 = lessThan (tmpvar_11, unity_ShadowSplitSqRadii);
					  lowp vec4 tmpvar_13;
					  tmpvar_13 = vec4(tmpvar_12);
					  weights_6.x = tmpvar_13.x;
					  weights_6.yzw = clamp ((tmpvar_13.yzw - tmpvar_13.xyz), 0.0, 1.0);
					  highp vec4 tmpvar_14;
					  tmpvar_14.w = 1.0;
					  tmpvar_14.xyz = (((
					    ((unity_World2Shadow[0] * tmpvar_5).xyz * tmpvar_13.x)
					   + 
					    ((unity_World2Shadow[1] * tmpvar_5).xyz * weights_6.y)
					  ) + (
					    (unity_World2Shadow[2] * tmpvar_5)
					  .xyz * weights_6.z)) + ((unity_World2Shadow[3] * tmpvar_5).xyz * weights_6.w));
					  highp vec4 tmpvar_15;
					  tmpvar_15 = texture2D (_ShadowMapTexture, tmpvar_14.xy);
					  mediump float tmpvar_16;
					  if ((tmpvar_15.x < tmpvar_14.z)) {
					    tmpvar_16 = 0.0;
					  } else {
					    tmpvar_16 = 1.0;
					  };
					  highp float tmpvar_17;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = (tmpvar_5.xyz - unity_ShadowFadeCenterAndType.xyz);
					  mediump float tmpvar_19;
					  highp float tmpvar_20;
					  tmpvar_20 = clamp (((
					    sqrt(dot (tmpvar_18, tmpvar_18))
					   * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  tmpvar_19 = tmpvar_20;
					  tmpvar_17 = tmpvar_19;
					  shadow_2 = (mix (_LightShadowData.x, 1.0, tmpvar_16) + tmpvar_17);
					  mediump vec4 tmpvar_21;
					  tmpvar_21 = vec4(shadow_2);
					  res_1 = tmpvar_21;
					  gl_FragData[0] = res_1;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp vec4 unity_ShadowSplitSpheres[4];
					uniform highp vec4 unity_ShadowSplitSqRadii;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp vec4 unity_ShadowFadeCenterAndType;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 res_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec4 tmpvar_4;
					  tmpvar_4.w = 1.0;
					  tmpvar_4.xyz = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5 = (_CameraToWorld * tmpvar_4);
					  lowp vec4 weights_6;
					  highp vec3 tmpvar_7;
					  tmpvar_7 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[0].xyz);
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[1].xyz);
					  highp vec3 tmpvar_9;
					  tmpvar_9 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[2].xyz);
					  highp vec3 tmpvar_10;
					  tmpvar_10 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[3].xyz);
					  highp vec4 tmpvar_11;
					  tmpvar_11.x = dot (tmpvar_7, tmpvar_7);
					  tmpvar_11.y = dot (tmpvar_8, tmpvar_8);
					  tmpvar_11.z = dot (tmpvar_9, tmpvar_9);
					  tmpvar_11.w = dot (tmpvar_10, tmpvar_10);
					  bvec4 tmpvar_12;
					  tmpvar_12 = lessThan (tmpvar_11, unity_ShadowSplitSqRadii);
					  lowp vec4 tmpvar_13;
					  tmpvar_13 = vec4(tmpvar_12);
					  weights_6.x = tmpvar_13.x;
					  weights_6.yzw = clamp ((tmpvar_13.yzw - tmpvar_13.xyz), 0.0, 1.0);
					  highp vec4 tmpvar_14;
					  tmpvar_14.w = 1.0;
					  tmpvar_14.xyz = (((
					    ((unity_World2Shadow[0] * tmpvar_5).xyz * tmpvar_13.x)
					   + 
					    ((unity_World2Shadow[1] * tmpvar_5).xyz * weights_6.y)
					  ) + (
					    (unity_World2Shadow[2] * tmpvar_5)
					  .xyz * weights_6.z)) + ((unity_World2Shadow[3] * tmpvar_5).xyz * weights_6.w));
					  lowp float tmpvar_15;
					  tmpvar_15 = shadow2DEXT (_ShadowMapTexture, tmpvar_14.xyz);
					  mediump float tmpvar_16;
					  tmpvar_16 = tmpvar_15;
					  highp float tmpvar_17;
					  highp vec3 tmpvar_18;
					  tmpvar_18 = (tmpvar_5.xyz - unity_ShadowFadeCenterAndType.xyz);
					  mediump float tmpvar_19;
					  highp float tmpvar_20;
					  tmpvar_20 = clamp (((
					    sqrt(dot (tmpvar_18, tmpvar_18))
					   * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  tmpvar_19 = tmpvar_20;
					  tmpvar_17 = tmpvar_19;
					  shadow_2 = (mix (_LightShadowData.x, 1.0, tmpvar_16) + tmpvar_17);
					  mediump vec4 tmpvar_21;
					  tmpvar_21 = vec4(shadow_2);
					  res_1 = tmpvar_21;
					  gl_FragData[0] = res_1;
					}
					
					
					#endif
}
SubProgram "gles3 " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#ifdef VERTEX
					#version 300 es
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					in highp vec4 in_POSITION0;
					in highp vec2 in_TEXCOORD0;
					in highp vec3 in_NORMAL0;
					out highp vec2 vs_TEXCOORD0;
					out highp vec3 vs_TEXCOORD1;
					out highp vec3 vs_TEXCOORD2;
					out highp vec3 vs_TEXCOORD3;
					vec4 t0;
					vec4 t1;
					void main()
					{
					    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
					    vs_TEXCOORD1.xyz = in_NORMAL0.xyz;
					    t0 = in_POSITION0.yyyy * glstate_matrix_mvp[1];
					    t0 = glstate_matrix_mvp[0] * in_POSITION0.xxxx + t0;
					    t0 = glstate_matrix_mvp[2] * in_POSITION0.zzzz + t0;
					    t0 = glstate_matrix_mvp[3] * in_POSITION0.wwww + t0;
					    t1.x = t0.y * _ProjectionParams.x;
					    t1.xyz = t1.xxx * unity_CameraInvProjection[1].xyz;
					    t1.xyz = unity_CameraInvProjection[0].xyz * t0.xxx + t1.xyz;
					    gl_Position = t0;
					    t0.xyz = t1.xyz + (-unity_CameraInvProjection[2].xyz);
					    t1.xyz = t1.xyz + unity_CameraInvProjection[2].xyz;
					    t1.xyz = t1.xyz + unity_CameraInvProjection[3].xyz;
					    t0.xyz = t0.xyz + unity_CameraInvProjection[3].xyz;
					    t0.w = (-t0.z);
					    vs_TEXCOORD2.xyz = t0.xyw;
					    t1.w = (-t1.z);
					    vs_TEXCOORD3.xyz = t1.xyw;
					    return;
					}
					#endif
					#ifdef FRAGMENT
					#version 300 es
					precision highp float;
					precision highp int;
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					uniform highp sampler2D _CameraDepthTexture;
					uniform lowp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
					uniform lowp sampler2D _ShadowMapTexture;
					in highp vec2 vs_TEXCOORD0;
					in highp vec3 vs_TEXCOORD1;
					in highp vec3 vs_TEXCOORD2;
					in highp vec3 vs_TEXCOORD3;
					layout(location = 0) out lowp vec4 SV_Target0;
					vec4 t0;
					vec4 t1;
					bvec4 tb1;
					vec3 t2;
					lowp vec3 t10_3;
					mediump float t16_4;
					vec3 t5;
					lowp float t10_5;
					vec3 t6;
					float t10;
					void main()
					{
					    t0.x = texture(_CameraDepthTexture, vs_TEXCOORD0.xy).x;
					    t5.x = _ZBufferParams.x * t0.x + _ZBufferParams.y;
					    t5.x = float(1.0) / t5.x;
					    t10 = (-t5.x) + t0.x;
					    t5.x = unity_OrthoParams.w * t10 + t5.x;
					    t1.xyz = (-vs_TEXCOORD2.xyz) + vs_TEXCOORD3.xyz;
					    t0.xzw = t0.xxx * t1.xyz + vs_TEXCOORD2.xyz;
					    t0.xzw = (-vs_TEXCOORD1.xyz) * t5.xxx + t0.xzw;
					    t1.xyz = t5.xxx * vs_TEXCOORD1.xyz;
					    t0.xyz = unity_OrthoParams.www * t0.xzw + t1.xyz;
					    t1 = t0.yyyy * _CameraToWorld[1];
					    t1 = _CameraToWorld[0] * t0.xxxx + t1;
					    t0 = _CameraToWorld[2] * t0.zzzz + t1;
					    t0 = t0 + _CameraToWorld[3];
					    t1.xyz = t0.xyz + (-unity_ShadowSplitSpheres[0].xyz);
					    t1.x = dot(t1.xyz, t1.xyz);
					    t2.xyz = t0.xyz + (-unity_ShadowSplitSpheres[1].xyz);
					    t1.y = dot(t2.xyz, t2.xyz);
					    t2.xyz = t0.xyz + (-unity_ShadowSplitSpheres[2].xyz);
					    t1.z = dot(t2.xyz, t2.xyz);
					    t2.xyz = t0.xyz + (-unity_ShadowSplitSpheres[3].xyz);
					    t1.w = dot(t2.xyz, t2.xyz);
					    tb1 = lessThan(t1, unity_ShadowSplitSqRadii);
					    t10_3.x = (tb1.x) ? float(-1.0) : float(-0.0);
					    t10_3.y = (tb1.y) ? float(-1.0) : float(-0.0);
					    t10_3.z = (tb1.z) ? float(-1.0) : float(-0.0);
					    t1 = mix(vec4(0.0, 0.0, 0.0, 0.0), vec4(1.0, 1.0, 1.0, 1.0), vec4(tb1));
					    t10_3.xyz = vec3(t10_3.x + t1.y, t10_3.y + t1.z, t10_3.z + t1.w);
					    t10_3.xyz = max(t10_3.xyz, vec3(0.0, 0.0, 0.0));
					    t6.xyz = t0.yyy * unity_World2Shadow[1][1].xyz;
					    t6.xyz = unity_World2Shadow[1][0].xyz * t0.xxx + t6.xyz;
					    t6.xyz = unity_World2Shadow[1][2].xyz * t0.zzz + t6.xyz;
					    t6.xyz = unity_World2Shadow[1][3].xyz * t0.www + t6.xyz;
					    t6.xyz = t10_3.xxx * t6.xyz;
					    t2.xyz = t0.yyy * unity_World2Shadow[0][1].xyz;
					    t2.xyz = unity_World2Shadow[0][0].xyz * t0.xxx + t2.xyz;
					    t2.xyz = unity_World2Shadow[0][2].xyz * t0.zzz + t2.xyz;
					    t2.xyz = unity_World2Shadow[0][3].xyz * t0.www + t2.xyz;
					    t1.xyz = t2.xyz * t1.xxx + t6.xyz;
					    t2.xyz = t0.yyy * unity_World2Shadow[2][1].xyz;
					    t2.xyz = unity_World2Shadow[2][0].xyz * t0.xxx + t2.xyz;
					    t2.xyz = unity_World2Shadow[2][2].xyz * t0.zzz + t2.xyz;
					    t2.xyz = unity_World2Shadow[2][3].xyz * t0.www + t2.xyz;
					    t1.xyz = t2.xyz * t10_3.yyy + t1.xyz;
					    t2.xyz = t0.yyy * unity_World2Shadow[3][1].xyz;
					    t2.xyz = unity_World2Shadow[3][0].xyz * t0.xxx + t2.xyz;
					    t2.xyz = unity_World2Shadow[3][2].xyz * t0.zzz + t2.xyz;
					    t2.xyz = unity_World2Shadow[3][3].xyz * t0.www + t2.xyz;
					    t0.xyz = t0.xyz + (-unity_ShadowFadeCenterAndType.xyz);
					    t0.x = dot(t0.xyz, t0.xyz);
					    t0.x = sqrt(t0.x);
					    t0.x = t0.x * _LightShadowData.z + _LightShadowData.w;
					    t0.x = clamp(t0.x, 0.0, 1.0);
					    t5.xyz = t2.xyz * t10_3.zzz + t1.xyz;
					    vec3 txVec19 = vec3(t5.xy,t5.z);
					    t10_5 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec19, 0.0);
					    t16_4 = (-_LightShadowData.x) + 1.0;
					    t16_4 = t10_5 * t16_4 + _LightShadowData.x;
					    t0 = t0.xxxx + vec4(t16_4);
					    SV_Target0 = t0;
					    return;
					}
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SINGLE_CASCADE" "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 res_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec3 tmpvar_4;
					  tmpvar_4 = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5.w = 1.0;
					  tmpvar_5.xyz = tmpvar_4;
					  highp vec4 tmpvar_6;
					  tmpvar_6.w = 0.0;
					  tmpvar_6.xyz = (unity_World2Shadow[0] * (_CameraToWorld * tmpvar_5)).xyz;
					  highp vec4 tmpvar_7;
					  tmpvar_7 = texture2D (_ShadowMapTexture, tmpvar_6.xy);
					  mediump float tmpvar_8;
					  if ((tmpvar_7.x < tmpvar_6.z)) {
					    tmpvar_8 = 0.0;
					  } else {
					    tmpvar_8 = 1.0;
					  };
					  highp float tmpvar_9;
					  tmpvar_9 = clamp (((tmpvar_4.z * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  shadow_2 = (mix (_LightShadowData.x, 1.0, tmpvar_8) + tmpvar_9);
					  mediump vec4 tmpvar_10;
					  tmpvar_10 = vec4(shadow_2);
					  res_1 = tmpvar_10;
					  gl_FragData[0] = res_1;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 res_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec3 tmpvar_4;
					  tmpvar_4 = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5.w = 1.0;
					  tmpvar_5.xyz = tmpvar_4;
					  highp vec4 tmpvar_6;
					  tmpvar_6.w = 0.0;
					  tmpvar_6.xyz = (unity_World2Shadow[0] * (_CameraToWorld * tmpvar_5)).xyz;
					  lowp float tmpvar_7;
					  tmpvar_7 = shadow2DEXT (_ShadowMapTexture, tmpvar_6.xyz);
					  mediump float tmpvar_8;
					  tmpvar_8 = tmpvar_7;
					  highp float tmpvar_9;
					  tmpvar_9 = clamp (((tmpvar_4.z * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  shadow_2 = (mix (_LightShadowData.x, 1.0, tmpvar_8) + tmpvar_9);
					  mediump vec4 tmpvar_10;
					  tmpvar_10 = vec4(shadow_2);
					  res_1 = tmpvar_10;
					  gl_FragData[0] = res_1;
					}
					
					
					#endif
}
SubProgram "gles3 " {
Keywords { "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
					//ShaderGLESExporter
					#ifdef VERTEX
					#version 300 es
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					in highp vec4 in_POSITION0;
					in highp vec2 in_TEXCOORD0;
					in highp vec3 in_NORMAL0;
					out highp vec2 vs_TEXCOORD0;
					out highp vec3 vs_TEXCOORD1;
					out highp vec3 vs_TEXCOORD2;
					out highp vec3 vs_TEXCOORD3;
					vec4 t0;
					vec4 t1;
					void main()
					{
					    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
					    vs_TEXCOORD1.xyz = in_NORMAL0.xyz;
					    t0 = in_POSITION0.yyyy * glstate_matrix_mvp[1];
					    t0 = glstate_matrix_mvp[0] * in_POSITION0.xxxx + t0;
					    t0 = glstate_matrix_mvp[2] * in_POSITION0.zzzz + t0;
					    t0 = glstate_matrix_mvp[3] * in_POSITION0.wwww + t0;
					    t1.x = t0.y * _ProjectionParams.x;
					    t1.xyz = t1.xxx * unity_CameraInvProjection[1].xyz;
					    t1.xyz = unity_CameraInvProjection[0].xyz * t0.xxx + t1.xyz;
					    gl_Position = t0;
					    t0.xyz = t1.xyz + (-unity_CameraInvProjection[2].xyz);
					    t1.xyz = t1.xyz + unity_CameraInvProjection[2].xyz;
					    t1.xyz = t1.xyz + unity_CameraInvProjection[3].xyz;
					    t0.xyz = t0.xyz + unity_CameraInvProjection[3].xyz;
					    t0.w = (-t0.z);
					    vs_TEXCOORD2.xyz = t0.xyw;
					    t1.w = (-t1.z);
					    vs_TEXCOORD3.xyz = t1.xyw;
					    return;
					}
					#endif
					#ifdef FRAGMENT
					#version 300 es
					precision highp float;
					precision highp int;
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					uniform highp sampler2D _CameraDepthTexture;
					uniform lowp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
					uniform lowp sampler2D _ShadowMapTexture;
					in highp vec2 vs_TEXCOORD0;
					in highp vec3 vs_TEXCOORD1;
					in highp vec3 vs_TEXCOORD2;
					in highp vec3 vs_TEXCOORD3;
					layout(location = 0) out lowp vec4 SV_Target0;
					vec4 t0;
					vec4 t1;
					mediump float t16_2;
					vec3 t3;
					lowp float t10_3;
					float t6;
					void main()
					{
					    t0.x = texture(_CameraDepthTexture, vs_TEXCOORD0.xy).x;
					    t3.x = _ZBufferParams.x * t0.x + _ZBufferParams.y;
					    t3.x = float(1.0) / t3.x;
					    t6 = (-t3.x) + t0.x;
					    t3.x = unity_OrthoParams.w * t6 + t3.x;
					    t1.xyz = (-vs_TEXCOORD2.xyz) + vs_TEXCOORD3.xyz;
					    t0.xzw = t0.xxx * t1.xyz + vs_TEXCOORD2.xyz;
					    t0.xzw = (-vs_TEXCOORD1.xyz) * t3.xxx + t0.xzw;
					    t1.xyz = t3.xxx * vs_TEXCOORD1.xyz;
					    t0.xyz = unity_OrthoParams.www * t0.xzw + t1.xyz;
					    t1 = t0.yyyy * _CameraToWorld[1];
					    t1 = _CameraToWorld[0] * t0.xxxx + t1;
					    t1 = _CameraToWorld[2] * t0.zzzz + t1;
					    t0.x = t0.z * _LightShadowData.z + _LightShadowData.w;
					    t0.x = clamp(t0.x, 0.0, 1.0);
					    t1 = t1 + _CameraToWorld[3];
					    t3.xyz = t1.yyy * unity_World2Shadow[0][1].xyz;
					    t3.xyz = unity_World2Shadow[0][0].xyz * t1.xxx + t3.xyz;
					    t3.xyz = unity_World2Shadow[0][2].xyz * t1.zzz + t3.xyz;
					    t3.xyz = unity_World2Shadow[0][3].xyz * t1.www + t3.xyz;
					    vec3 txVec10 = vec3(t3.xy,t3.z);
					    t10_3 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec10, 0.0);
					    t16_2 = (-_LightShadowData.x) + 1.0;
					    t16_2 = t10_3 * t16_2 + _LightShadowData.x;
					    t0 = t0.xxxx + vec4(t16_2);
					    SV_Target0 = t0;
					    return;
					}
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_SINGLE_CASCADE" "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp vec4 unity_ShadowFadeCenterAndType;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform highp sampler2D _ShadowMapTexture;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 res_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec4 tmpvar_4;
					  tmpvar_4.w = 1.0;
					  tmpvar_4.xyz = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5 = (_CameraToWorld * tmpvar_4);
					  highp vec4 tmpvar_6;
					  tmpvar_6.w = 0.0;
					  tmpvar_6.xyz = (unity_World2Shadow[0] * tmpvar_5).xyz;
					  highp vec4 tmpvar_7;
					  tmpvar_7 = texture2D (_ShadowMapTexture, tmpvar_6.xy);
					  mediump float tmpvar_8;
					  if ((tmpvar_7.x < tmpvar_6.z)) {
					    tmpvar_8 = 0.0;
					  } else {
					    tmpvar_8 = 1.0;
					  };
					  highp float tmpvar_9;
					  highp vec3 tmpvar_10;
					  tmpvar_10 = (tmpvar_5.xyz - unity_ShadowFadeCenterAndType.xyz);
					  mediump float tmpvar_11;
					  highp float tmpvar_12;
					  tmpvar_12 = clamp (((
					    sqrt(dot (tmpvar_10, tmpvar_10))
					   * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  tmpvar_11 = tmpvar_12;
					  tmpvar_9 = tmpvar_11;
					  shadow_2 = (mix (_LightShadowData.x, 1.0, tmpvar_8) + tmpvar_9);
					  mediump vec4 tmpvar_13;
					  tmpvar_13 = vec4(shadow_2);
					  res_1 = tmpvar_13;
					  gl_FragData[0] = res_1;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp vec4 unity_ShadowFadeCenterAndType;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 res_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec4 tmpvar_4;
					  tmpvar_4.w = 1.0;
					  tmpvar_4.xyz = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5 = (_CameraToWorld * tmpvar_4);
					  highp vec4 tmpvar_6;
					  tmpvar_6.w = 0.0;
					  tmpvar_6.xyz = (unity_World2Shadow[0] * tmpvar_5).xyz;
					  lowp float tmpvar_7;
					  tmpvar_7 = shadow2DEXT (_ShadowMapTexture, tmpvar_6.xyz);
					  mediump float tmpvar_8;
					  tmpvar_8 = tmpvar_7;
					  highp float tmpvar_9;
					  highp vec3 tmpvar_10;
					  tmpvar_10 = (tmpvar_5.xyz - unity_ShadowFadeCenterAndType.xyz);
					  mediump float tmpvar_11;
					  highp float tmpvar_12;
					  tmpvar_12 = clamp (((
					    sqrt(dot (tmpvar_10, tmpvar_10))
					   * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  tmpvar_11 = tmpvar_12;
					  tmpvar_9 = tmpvar_11;
					  shadow_2 = (mix (_LightShadowData.x, 1.0, tmpvar_8) + tmpvar_9);
					  mediump vec4 tmpvar_13;
					  tmpvar_13 = vec4(shadow_2);
					  res_1 = tmpvar_13;
					  gl_FragData[0] = res_1;
					}
					
					
					#endif
}
SubProgram "gles3 " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
					//ShaderGLESExporter
					#ifdef VERTEX
					#version 300 es
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					in highp vec4 in_POSITION0;
					in highp vec2 in_TEXCOORD0;
					in highp vec3 in_NORMAL0;
					out highp vec2 vs_TEXCOORD0;
					out highp vec3 vs_TEXCOORD1;
					out highp vec3 vs_TEXCOORD2;
					out highp vec3 vs_TEXCOORD3;
					vec4 t0;
					vec4 t1;
					void main()
					{
					    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
					    vs_TEXCOORD1.xyz = in_NORMAL0.xyz;
					    t0 = in_POSITION0.yyyy * glstate_matrix_mvp[1];
					    t0 = glstate_matrix_mvp[0] * in_POSITION0.xxxx + t0;
					    t0 = glstate_matrix_mvp[2] * in_POSITION0.zzzz + t0;
					    t0 = glstate_matrix_mvp[3] * in_POSITION0.wwww + t0;
					    t1.x = t0.y * _ProjectionParams.x;
					    t1.xyz = t1.xxx * unity_CameraInvProjection[1].xyz;
					    t1.xyz = unity_CameraInvProjection[0].xyz * t0.xxx + t1.xyz;
					    gl_Position = t0;
					    t0.xyz = t1.xyz + (-unity_CameraInvProjection[2].xyz);
					    t1.xyz = t1.xyz + unity_CameraInvProjection[2].xyz;
					    t1.xyz = t1.xyz + unity_CameraInvProjection[3].xyz;
					    t0.xyz = t0.xyz + unity_CameraInvProjection[3].xyz;
					    t0.w = (-t0.z);
					    vs_TEXCOORD2.xyz = t0.xyw;
					    t1.w = (-t1.z);
					    vs_TEXCOORD3.xyz = t1.xyw;
					    return;
					}
					#endif
					#ifdef FRAGMENT
					#version 300 es
					precision highp float;
					precision highp int;
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					uniform highp sampler2D _CameraDepthTexture;
					uniform lowp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
					uniform lowp sampler2D _ShadowMapTexture;
					in highp vec2 vs_TEXCOORD0;
					in highp vec3 vs_TEXCOORD1;
					in highp vec3 vs_TEXCOORD2;
					in highp vec3 vs_TEXCOORD3;
					layout(location = 0) out lowp vec4 SV_Target0;
					vec4 t0;
					vec4 t1;
					mediump float t16_2;
					float t3;
					lowp float t10_3;
					float t6;
					void main()
					{
					    t0.x = texture(_CameraDepthTexture, vs_TEXCOORD0.xy).x;
					    t3 = _ZBufferParams.x * t0.x + _ZBufferParams.y;
					    t3 = float(1.0) / t3;
					    t6 = (-t3) + t0.x;
					    t3 = unity_OrthoParams.w * t6 + t3;
					    t1.xyz = (-vs_TEXCOORD2.xyz) + vs_TEXCOORD3.xyz;
					    t0.xzw = t0.xxx * t1.xyz + vs_TEXCOORD2.xyz;
					    t0.xzw = (-vs_TEXCOORD1.xyz) * vec3(t3) + t0.xzw;
					    t1.xyz = vec3(t3) * vs_TEXCOORD1.xyz;
					    t0.xyz = unity_OrthoParams.www * t0.xzw + t1.xyz;
					    t1 = t0.yyyy * _CameraToWorld[1];
					    t1 = _CameraToWorld[0] * t0.xxxx + t1;
					    t0 = _CameraToWorld[2] * t0.zzzz + t1;
					    t0 = t0 + _CameraToWorld[3];
					    t1.xyz = t0.yyy * unity_World2Shadow[0][1].xyz;
					    t1.xyz = unity_World2Shadow[0][0].xyz * t0.xxx + t1.xyz;
					    t1.xyz = unity_World2Shadow[0][2].xyz * t0.zzz + t1.xyz;
					    t1.xyz = unity_World2Shadow[0][3].xyz * t0.www + t1.xyz;
					    t0.xyz = t0.xyz + (-unity_ShadowFadeCenterAndType.xyz);
					    t0.x = dot(t0.xyz, t0.xyz);
					    t0.x = sqrt(t0.x);
					    t0.x = t0.x * _LightShadowData.z + _LightShadowData.w;
					    t0.x = clamp(t0.x, 0.0, 1.0);
					    vec3 txVec19 = vec3(t1.xy,t1.z);
					    t10_3 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec19, 0.0);
					    t16_2 = (-_LightShadowData.x) + 1.0;
					    t16_2 = t10_3 * t16_2 + _LightShadowData.x;
					    t0 = t0.xxxx + vec4(t16_2);
					    SV_Target0 = t0;
					    return;
					}
					#endif
}
}
Program "fp" {
SubProgram "gles " {
Keywords { "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_NATIVE" }
					
}
SubProgram "gles3 " {
Keywords { "SHADOWS_NATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" }
					
}
SubProgram "gles3 " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SINGLE_CASCADE" "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
}
SubProgram "gles3 " {
Keywords { "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_SINGLE_CASCADE" "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
}
SubProgram "gles3 " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
}
}
 }
}
SubShader { 
 Tags { "ShadowmapFilter"="PCF_5x5" }
 Pass {
  Tags { "ShadowmapFilter"="PCF_5x5" }
  ZTest Always
  ZWrite Off
  Cull Off
  GpuProgramID 128839
Program "vp" {
SubProgram "gles " {
Keywords { "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp vec4 _LightSplitsNear;
					uniform highp vec4 _LightSplitsFar;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform highp sampler2D _ShadowMapTexture;
					uniform highp vec4 _ShadowMapTexture_TexelSize;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 tmpvar_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec3 tmpvar_4;
					  tmpvar_4 = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5.w = 1.0;
					  tmpvar_5.xyz = tmpvar_4;
					  highp vec4 tmpvar_6;
					  tmpvar_6 = (_CameraToWorld * tmpvar_5);
					  bvec4 tmpvar_7;
					  tmpvar_7 = greaterThanEqual (tmpvar_4.zzzz, _LightSplitsNear);
					  bvec4 tmpvar_8;
					  tmpvar_8 = lessThan (tmpvar_4.zzzz, _LightSplitsFar);
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = (vec4(tmpvar_7) * vec4(tmpvar_8));
					  highp vec4 tmpvar_10;
					  tmpvar_10.w = 1.0;
					  tmpvar_10.xyz = (((
					    ((unity_World2Shadow[0] * tmpvar_6).xyz * tmpvar_9.x)
					   + 
					    ((unity_World2Shadow[1] * tmpvar_6).xyz * tmpvar_9.y)
					  ) + (
					    (unity_World2Shadow[2] * tmpvar_6)
					  .xyz * tmpvar_9.z)) + ((unity_World2Shadow[3] * tmpvar_6).xyz * tmpvar_9.w));
					  mediump float shadow_11;
					  shadow_11 = 0.0;
					  highp vec2 tmpvar_12;
					  tmpvar_12 = _ShadowMapTexture_TexelSize.xy;
					  highp vec3 tmpvar_13;
					  tmpvar_13.xy = (tmpvar_10.xy - _ShadowMapTexture_TexelSize.xy);
					  tmpvar_13.z = tmpvar_10.z;
					  highp vec4 tmpvar_14;
					  tmpvar_14 = texture2D (_ShadowMapTexture, tmpvar_13.xy);
					  mediump float tmpvar_15;
					  if ((tmpvar_14.x < tmpvar_10.z)) {
					    tmpvar_15 = 0.0;
					  } else {
					    tmpvar_15 = 1.0;
					  };
					  shadow_11 = tmpvar_15;
					  highp vec2 tmpvar_16;
					  tmpvar_16.x = 0.0;
					  tmpvar_16.y = -(_ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_17;
					  tmpvar_17.xy = (tmpvar_10.xy + tmpvar_16);
					  tmpvar_17.z = tmpvar_10.z;
					  highp vec4 tmpvar_18;
					  tmpvar_18 = texture2D (_ShadowMapTexture, tmpvar_17.xy);
					  highp float tmpvar_19;
					  if ((tmpvar_18.x < tmpvar_10.z)) {
					    tmpvar_19 = 0.0;
					  } else {
					    tmpvar_19 = 1.0;
					  };
					  shadow_11 = (tmpvar_15 + tmpvar_19);
					  highp vec2 tmpvar_20;
					  tmpvar_20.x = tmpvar_12.x;
					  tmpvar_20.y = -(_ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_21;
					  tmpvar_21.xy = (tmpvar_10.xy + tmpvar_20);
					  tmpvar_21.z = tmpvar_10.z;
					  highp vec4 tmpvar_22;
					  tmpvar_22 = texture2D (_ShadowMapTexture, tmpvar_21.xy);
					  highp float tmpvar_23;
					  if ((tmpvar_22.x < tmpvar_10.z)) {
					    tmpvar_23 = 0.0;
					  } else {
					    tmpvar_23 = 1.0;
					  };
					  shadow_11 = (shadow_11 + tmpvar_23);
					  highp vec2 tmpvar_24;
					  tmpvar_24.y = 0.0;
					  tmpvar_24.x = -(_ShadowMapTexture_TexelSize.x);
					  highp vec3 tmpvar_25;
					  tmpvar_25.xy = (tmpvar_10.xy + tmpvar_24);
					  tmpvar_25.z = tmpvar_10.z;
					  highp vec4 tmpvar_26;
					  tmpvar_26 = texture2D (_ShadowMapTexture, tmpvar_25.xy);
					  highp float tmpvar_27;
					  if ((tmpvar_26.x < tmpvar_10.z)) {
					    tmpvar_27 = 0.0;
					  } else {
					    tmpvar_27 = 1.0;
					  };
					  shadow_11 = (shadow_11 + tmpvar_27);
					  highp vec4 tmpvar_28;
					  tmpvar_28 = texture2D (_ShadowMapTexture, tmpvar_10.xy);
					  highp float tmpvar_29;
					  if ((tmpvar_28.x < tmpvar_10.z)) {
					    tmpvar_29 = 0.0;
					  } else {
					    tmpvar_29 = 1.0;
					  };
					  shadow_11 = (shadow_11 + tmpvar_29);
					  highp vec2 tmpvar_30;
					  tmpvar_30.y = 0.0;
					  tmpvar_30.x = tmpvar_12.x;
					  highp vec3 tmpvar_31;
					  tmpvar_31.xy = (tmpvar_10.xy + tmpvar_30);
					  tmpvar_31.z = tmpvar_10.z;
					  highp vec4 tmpvar_32;
					  tmpvar_32 = texture2D (_ShadowMapTexture, tmpvar_31.xy);
					  highp float tmpvar_33;
					  if ((tmpvar_32.x < tmpvar_10.z)) {
					    tmpvar_33 = 0.0;
					  } else {
					    tmpvar_33 = 1.0;
					  };
					  shadow_11 = (shadow_11 + tmpvar_33);
					  highp vec2 tmpvar_34;
					  tmpvar_34.x = -(_ShadowMapTexture_TexelSize.x);
					  tmpvar_34.y = tmpvar_12.y;
					  highp vec3 tmpvar_35;
					  tmpvar_35.xy = (tmpvar_10.xy + tmpvar_34);
					  tmpvar_35.z = tmpvar_10.z;
					  highp vec4 tmpvar_36;
					  tmpvar_36 = texture2D (_ShadowMapTexture, tmpvar_35.xy);
					  highp float tmpvar_37;
					  if ((tmpvar_36.x < tmpvar_10.z)) {
					    tmpvar_37 = 0.0;
					  } else {
					    tmpvar_37 = 1.0;
					  };
					  shadow_11 = (shadow_11 + tmpvar_37);
					  highp vec2 tmpvar_38;
					  tmpvar_38.x = 0.0;
					  tmpvar_38.y = tmpvar_12.y;
					  highp vec3 tmpvar_39;
					  tmpvar_39.xy = (tmpvar_10.xy + tmpvar_38);
					  tmpvar_39.z = tmpvar_10.z;
					  highp vec4 tmpvar_40;
					  tmpvar_40 = texture2D (_ShadowMapTexture, tmpvar_39.xy);
					  highp float tmpvar_41;
					  if ((tmpvar_40.x < tmpvar_10.z)) {
					    tmpvar_41 = 0.0;
					  } else {
					    tmpvar_41 = 1.0;
					  };
					  shadow_11 = (shadow_11 + tmpvar_41);
					  highp vec3 tmpvar_42;
					  tmpvar_42.xy = (tmpvar_10.xy + _ShadowMapTexture_TexelSize.xy);
					  tmpvar_42.z = tmpvar_10.z;
					  highp vec4 tmpvar_43;
					  tmpvar_43 = texture2D (_ShadowMapTexture, tmpvar_42.xy);
					  highp float tmpvar_44;
					  if ((tmpvar_43.x < tmpvar_10.z)) {
					    tmpvar_44 = 0.0;
					  } else {
					    tmpvar_44 = 1.0;
					  };
					  shadow_11 = (shadow_11 + tmpvar_44);
					  shadow_11 = (shadow_11 / 9.0);
					  mediump float tmpvar_45;
					  tmpvar_45 = mix (_LightShadowData.x, 1.0, shadow_11);
					  shadow_11 = tmpvar_45;
					  highp float tmpvar_46;
					  tmpvar_46 = clamp (((tmpvar_4.z * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  shadow_2 = (tmpvar_45 + tmpvar_46);
					  mediump vec4 tmpvar_47;
					  tmpvar_47 = vec4(shadow_2);
					  tmpvar_1 = tmpvar_47;
					  gl_FragData[0] = tmpvar_1;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp vec4 _LightSplitsNear;
					uniform highp vec4 _LightSplitsFar;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					uniform highp vec4 _ShadowMapTexture_TexelSize;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 tmpvar_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec3 tmpvar_4;
					  tmpvar_4 = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5.w = 1.0;
					  tmpvar_5.xyz = tmpvar_4;
					  highp vec4 tmpvar_6;
					  tmpvar_6 = (_CameraToWorld * tmpvar_5);
					  bvec4 tmpvar_7;
					  tmpvar_7 = greaterThanEqual (tmpvar_4.zzzz, _LightSplitsNear);
					  bvec4 tmpvar_8;
					  tmpvar_8 = lessThan (tmpvar_4.zzzz, _LightSplitsFar);
					  lowp vec4 tmpvar_9;
					  tmpvar_9 = (vec4(tmpvar_7) * vec4(tmpvar_8));
					  highp vec4 tmpvar_10;
					  tmpvar_10.w = 1.0;
					  tmpvar_10.xyz = (((
					    ((unity_World2Shadow[0] * tmpvar_6).xyz * tmpvar_9.x)
					   + 
					    ((unity_World2Shadow[1] * tmpvar_6).xyz * tmpvar_9.y)
					  ) + (
					    (unity_World2Shadow[2] * tmpvar_6)
					  .xyz * tmpvar_9.z)) + ((unity_World2Shadow[3] * tmpvar_6).xyz * tmpvar_9.w));
					  mediump vec3 accum_11;
					  mediump float sum_12;
					  mediump float shadow_13;
					  highp vec3 v_14;
					  highp vec3 u_15;
					  highp vec2 tmpvar_16;
					  tmpvar_16 = ((tmpvar_10.xy * _ShadowMapTexture_TexelSize.zw) + vec2(0.5, 0.5));
					  highp vec2 tmpvar_17;
					  tmpvar_17 = ((floor(tmpvar_16) - vec2(0.5, 0.5)) * _ShadowMapTexture_TexelSize.xy);
					  highp vec2 tmpvar_18;
					  tmpvar_18 = fract(tmpvar_16);
					  highp vec3 tmpvar_19;
					  tmpvar_19.y = 7.0;
					  tmpvar_19.x = (4.0 - (3.0 * tmpvar_18.x));
					  tmpvar_19.z = (1.0 + (3.0 * tmpvar_18.x));
					  highp vec3 tmpvar_20;
					  tmpvar_20.x = (((3.0 - 
					    (2.0 * tmpvar_18.x)
					  ) / tmpvar_19.x) - 2.0);
					  tmpvar_20.y = ((3.0 + tmpvar_18.x) / 7.0);
					  tmpvar_20.z = ((tmpvar_18.x / tmpvar_19.z) + 2.0);
					  u_15 = (tmpvar_20 * _ShadowMapTexture_TexelSize.x);
					  highp vec3 tmpvar_21;
					  tmpvar_21.y = 7.0;
					  tmpvar_21.x = (4.0 - (3.0 * tmpvar_18.y));
					  tmpvar_21.z = (1.0 + (3.0 * tmpvar_18.y));
					  highp vec3 tmpvar_22;
					  tmpvar_22.x = (((3.0 - 
					    (2.0 * tmpvar_18.y)
					  ) / tmpvar_21.x) - 2.0);
					  tmpvar_22.y = ((3.0 + tmpvar_18.y) / 7.0);
					  tmpvar_22.z = ((tmpvar_18.y / tmpvar_21.z) + 2.0);
					  v_14 = (tmpvar_22 * _ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_23;
					  tmpvar_23 = (tmpvar_19 * tmpvar_21.x);
					  accum_11 = tmpvar_23;
					  highp vec2 tmpvar_24;
					  tmpvar_24.x = u_15.x;
					  tmpvar_24.y = v_14.x;
					  highp float depth_25;
					  depth_25 = tmpvar_10.z;
					  highp vec3 uv_26;
					  highp vec3 tmpvar_27;
					  tmpvar_27.xy = (tmpvar_17 + tmpvar_24);
					  tmpvar_27.z = depth_25;
					  uv_26.xy = tmpvar_27.xy;
					  uv_26.z = depth_25;
					  lowp float tmpvar_28;
					  tmpvar_28 = shadow2DEXT (_ShadowMapTexture, uv_26);
					  sum_12 = (accum_11.x * tmpvar_28);
					  highp vec2 tmpvar_29;
					  tmpvar_29.x = u_15.y;
					  tmpvar_29.y = v_14.x;
					  highp float depth_30;
					  depth_30 = tmpvar_10.z;
					  highp vec3 uv_31;
					  highp vec3 tmpvar_32;
					  tmpvar_32.xy = (tmpvar_17 + tmpvar_29);
					  tmpvar_32.z = depth_30;
					  uv_31.xy = tmpvar_32.xy;
					  uv_31.z = depth_30;
					  lowp float tmpvar_33;
					  tmpvar_33 = shadow2DEXT (_ShadowMapTexture, uv_31);
					  sum_12 = (sum_12 + (accum_11.y * tmpvar_33));
					  highp vec2 tmpvar_34;
					  tmpvar_34.x = u_15.z;
					  tmpvar_34.y = v_14.x;
					  highp float depth_35;
					  depth_35 = tmpvar_10.z;
					  highp vec3 uv_36;
					  highp vec3 tmpvar_37;
					  tmpvar_37.xy = (tmpvar_17 + tmpvar_34);
					  tmpvar_37.z = depth_35;
					  uv_36.xy = tmpvar_37.xy;
					  uv_36.z = depth_35;
					  lowp float tmpvar_38;
					  tmpvar_38 = shadow2DEXT (_ShadowMapTexture, uv_36);
					  sum_12 = (sum_12 + (accum_11.z * tmpvar_38));
					  accum_11 = (tmpvar_19 * 7.0);
					  highp vec2 tmpvar_39;
					  tmpvar_39.x = u_15.x;
					  tmpvar_39.y = v_14.y;
					  highp float depth_40;
					  depth_40 = tmpvar_10.z;
					  highp vec3 uv_41;
					  highp vec3 tmpvar_42;
					  tmpvar_42.xy = (tmpvar_17 + tmpvar_39);
					  tmpvar_42.z = depth_40;
					  uv_41.xy = tmpvar_42.xy;
					  uv_41.z = depth_40;
					  lowp float tmpvar_43;
					  tmpvar_43 = shadow2DEXT (_ShadowMapTexture, uv_41);
					  sum_12 = (sum_12 + (accum_11.x * tmpvar_43));
					  highp vec2 tmpvar_44;
					  tmpvar_44.x = u_15.y;
					  tmpvar_44.y = v_14.y;
					  highp float depth_45;
					  depth_45 = tmpvar_10.z;
					  highp vec3 uv_46;
					  highp vec3 tmpvar_47;
					  tmpvar_47.xy = (tmpvar_17 + tmpvar_44);
					  tmpvar_47.z = depth_45;
					  uv_46.xy = tmpvar_47.xy;
					  uv_46.z = depth_45;
					  lowp float tmpvar_48;
					  tmpvar_48 = shadow2DEXT (_ShadowMapTexture, uv_46);
					  sum_12 = (sum_12 + (accum_11.y * tmpvar_48));
					  highp vec2 tmpvar_49;
					  tmpvar_49.x = u_15.z;
					  tmpvar_49.y = v_14.y;
					  highp float depth_50;
					  depth_50 = tmpvar_10.z;
					  highp vec3 uv_51;
					  highp vec3 tmpvar_52;
					  tmpvar_52.xy = (tmpvar_17 + tmpvar_49);
					  tmpvar_52.z = depth_50;
					  uv_51.xy = tmpvar_52.xy;
					  uv_51.z = depth_50;
					  lowp float tmpvar_53;
					  tmpvar_53 = shadow2DEXT (_ShadowMapTexture, uv_51);
					  sum_12 = (sum_12 + (accum_11.z * tmpvar_53));
					  accum_11 = (tmpvar_19 * tmpvar_21.z);
					  highp vec2 tmpvar_54;
					  tmpvar_54.x = u_15.x;
					  tmpvar_54.y = v_14.z;
					  highp float depth_55;
					  depth_55 = tmpvar_10.z;
					  highp vec3 uv_56;
					  highp vec3 tmpvar_57;
					  tmpvar_57.xy = (tmpvar_17 + tmpvar_54);
					  tmpvar_57.z = depth_55;
					  uv_56.xy = tmpvar_57.xy;
					  uv_56.z = depth_55;
					  lowp float tmpvar_58;
					  tmpvar_58 = shadow2DEXT (_ShadowMapTexture, uv_56);
					  sum_12 = (sum_12 + (accum_11.x * tmpvar_58));
					  highp vec2 tmpvar_59;
					  tmpvar_59.x = u_15.y;
					  tmpvar_59.y = v_14.z;
					  highp float depth_60;
					  depth_60 = tmpvar_10.z;
					  highp vec3 uv_61;
					  highp vec3 tmpvar_62;
					  tmpvar_62.xy = (tmpvar_17 + tmpvar_59);
					  tmpvar_62.z = depth_60;
					  uv_61.xy = tmpvar_62.xy;
					  uv_61.z = depth_60;
					  lowp float tmpvar_63;
					  tmpvar_63 = shadow2DEXT (_ShadowMapTexture, uv_61);
					  sum_12 = (sum_12 + (accum_11.y * tmpvar_63));
					  highp vec2 tmpvar_64;
					  tmpvar_64.x = u_15.z;
					  tmpvar_64.y = v_14.z;
					  highp float depth_65;
					  depth_65 = tmpvar_10.z;
					  highp vec3 uv_66;
					  highp vec3 tmpvar_67;
					  tmpvar_67.xy = (tmpvar_17 + tmpvar_64);
					  tmpvar_67.z = depth_65;
					  uv_66.xy = tmpvar_67.xy;
					  uv_66.z = depth_65;
					  lowp float tmpvar_68;
					  tmpvar_68 = shadow2DEXT (_ShadowMapTexture, uv_66);
					  sum_12 = (sum_12 + (accum_11.z * tmpvar_68));
					  shadow_13 = (sum_12 / 144.0);
					  mediump float tmpvar_69;
					  tmpvar_69 = mix (_LightShadowData.x, 1.0, shadow_13);
					  shadow_13 = tmpvar_69;
					  highp float tmpvar_70;
					  tmpvar_70 = clamp (((tmpvar_4.z * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  shadow_2 = (tmpvar_69 + tmpvar_70);
					  mediump vec4 tmpvar_71;
					  tmpvar_71 = vec4(shadow_2);
					  tmpvar_1 = tmpvar_71;
					  gl_FragData[0] = tmpvar_1;
					}
					
					
					#endif
}
SubProgram "gles3 " {
Keywords { "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#ifdef VERTEX
					#version 300 es
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					in highp vec4 in_POSITION0;
					in highp vec2 in_TEXCOORD0;
					in highp vec3 in_NORMAL0;
					out highp vec2 vs_TEXCOORD0;
					out highp vec3 vs_TEXCOORD1;
					out highp vec3 vs_TEXCOORD2;
					out highp vec3 vs_TEXCOORD3;
					vec4 t0;
					vec4 t1;
					void main()
					{
					    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
					    vs_TEXCOORD1.xyz = in_NORMAL0.xyz;
					    t0 = in_POSITION0.yyyy * glstate_matrix_mvp[1];
					    t0 = glstate_matrix_mvp[0] * in_POSITION0.xxxx + t0;
					    t0 = glstate_matrix_mvp[2] * in_POSITION0.zzzz + t0;
					    t0 = glstate_matrix_mvp[3] * in_POSITION0.wwww + t0;
					    t1.x = t0.y * _ProjectionParams.x;
					    t1.xyz = t1.xxx * unity_CameraInvProjection[1].xyz;
					    t1.xyz = unity_CameraInvProjection[0].xyz * t0.xxx + t1.xyz;
					    gl_Position = t0;
					    t0.xyz = t1.xyz + (-unity_CameraInvProjection[2].xyz);
					    t1.xyz = t1.xyz + unity_CameraInvProjection[2].xyz;
					    t1.xyz = t1.xyz + unity_CameraInvProjection[3].xyz;
					    t0.xyz = t0.xyz + unity_CameraInvProjection[3].xyz;
					    t0.w = (-t0.z);
					    vs_TEXCOORD2.xyz = t0.xyw;
					    t1.w = (-t1.z);
					    vs_TEXCOORD3.xyz = t1.xyw;
					    return;
					}
					#endif
					#ifdef FRAGMENT
					#version 300 es
					precision highp float;
					precision highp int;
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					uniform highp sampler2D _CameraDepthTexture;
					uniform lowp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
					uniform lowp sampler2D _ShadowMapTexture;
					in highp vec2 vs_TEXCOORD0;
					in highp vec3 vs_TEXCOORD1;
					in highp vec3 vs_TEXCOORD2;
					in highp vec3 vs_TEXCOORD3;
					layout(location = 0) out lowp vec4 SV_Target0;
					vec4 t0;
					vec4 t1;
					lowp vec4 t10_1;
					bvec4 tb1;
					vec4 t2;
					lowp float t10_2;
					bvec4 tb2;
					vec4 t3;
					vec4 t4;
					vec3 t5;
					vec4 t6;
					vec3 t7;
					vec3 t8;
					lowp float t10_8;
					float t16;
					mediump float t16_16;
					lowp float t10_16;
					vec2 t18;
					lowp float t10_18;
					lowp float t10_24;
					void main()
					{
					    t0.x = texture(_CameraDepthTexture, vs_TEXCOORD0.xy).x;
					    t8.x = _ZBufferParams.x * t0.x + _ZBufferParams.y;
					    t8.x = float(1.0) / t8.x;
					    t16 = (-t8.x) + t0.x;
					    t8.x = unity_OrthoParams.w * t16 + t8.x;
					    t1.xyz = (-vs_TEXCOORD2.xyz) + vs_TEXCOORD3.xyz;
					    t0.xzw = t0.xxx * t1.xyz + vs_TEXCOORD2.xyz;
					    t0.xzw = (-vs_TEXCOORD1.xyz) * t8.xxx + t0.xzw;
					    t1.xyz = t8.xxx * vs_TEXCOORD1.xyz;
					    t0.xyz = unity_OrthoParams.www * t0.xzw + t1.xyz;
					    tb1 = greaterThanEqual(t0.zzzz, _LightSplitsNear);
					    t1 = mix(vec4(0.0, 0.0, 0.0, 0.0), vec4(1.0, 1.0, 1.0, 1.0), vec4(tb1));
					    tb2 = lessThan(t0.zzzz, _LightSplitsFar);
					    t2 = mix(vec4(0.0, 0.0, 0.0, 0.0), vec4(1.0, 1.0, 1.0, 1.0), vec4(tb2));
					    t10_1 = t1 * t2;
					    t2 = t0.yyyy * _CameraToWorld[1];
					    t2 = _CameraToWorld[0] * t0.xxxx + t2;
					    t2 = _CameraToWorld[2] * t0.zzzz + t2;
					    t0.x = t0.z * _LightShadowData.z + _LightShadowData.w;
					    t0.x = clamp(t0.x, 0.0, 1.0);
					    t2 = t2 + _CameraToWorld[3];
					    t8.xyz = t2.yyy * unity_World2Shadow[1][1].xyz;
					    t8.xyz = unity_World2Shadow[1][0].xyz * t2.xxx + t8.xyz;
					    t8.xyz = unity_World2Shadow[1][2].xyz * t2.zzz + t8.xyz;
					    t8.xyz = unity_World2Shadow[1][3].xyz * t2.www + t8.xyz;
					    t8.xyz = t10_1.yyy * t8.xyz;
					    t3.xyz = t2.yyy * unity_World2Shadow[0][1].xyz;
					    t3.xyz = unity_World2Shadow[0][0].xyz * t2.xxx + t3.xyz;
					    t3.xyz = unity_World2Shadow[0][2].xyz * t2.zzz + t3.xyz;
					    t3.xyz = unity_World2Shadow[0][3].xyz * t2.www + t3.xyz;
					    t8.xyz = t3.xyz * t10_1.xxx + t8.xyz;
					    t3.xyz = t2.yyy * unity_World2Shadow[2][1].xyz;
					    t3.xyz = unity_World2Shadow[2][0].xyz * t2.xxx + t3.xyz;
					    t3.xyz = unity_World2Shadow[2][2].xyz * t2.zzz + t3.xyz;
					    t3.xyz = unity_World2Shadow[2][3].xyz * t2.www + t3.xyz;
					    t8.xyz = t3.xyz * t10_1.zzz + t8.xyz;
					    t3.xyz = t2.yyy * unity_World2Shadow[3][1].xyz;
					    t3.xyz = unity_World2Shadow[3][0].xyz * t2.xxx + t3.xyz;
					    t2.xyz = unity_World2Shadow[3][2].xyz * t2.zzz + t3.xyz;
					    t2.xyz = unity_World2Shadow[3][3].xyz * t2.www + t2.xyz;
					    t8.xyz = t2.xyz * t10_1.www + t8.xyz;
					    t8.xy = t8.xy * _ShadowMapTexture_TexelSize.zw + vec2(0.5, 0.5);
					    t2.xy = floor(t8.xy);
					    t8.xy = fract(t8.xy);
					    t2.xy = t2.xy + vec2(-0.5, -0.5);
					    t18.xy = (-t8.xy) * vec2(2.0, 2.0) + vec2(3.0, 3.0);
					    t3.xy = (-t8.xy) * vec2(3.0, 3.0) + vec2(4.0, 4.0);
					    t18.xy = t18.xy / t3.xy;
					    t1.xy = t18.xy + vec2(-2.0, -2.0);
					    t4.z = t1.y;
					    t18.xy = t8.xy * vec2(3.0, 3.0) + vec2(1.0, 1.0);
					    t3.xz = t8.xy / t18.xy;
					    t4.xw = t3.xz + vec2(2.0, 2.0);
					    t1.w = t4.x;
					    t3.xz = t8.xy + vec2(3.0, 3.0);
					    t8.x = t8.x * 3.0;
					    t5.xz = t8.xx * vec2(-1.0, 1.0) + vec2(4.0, 1.0);
					    t4.xy = t3.xz * _ShadowMapTexture_TexelSize.xy;
					    t6.xz = _ShadowMapTexture_TexelSize.yy;
					    t6.y = 0.142857149;
					    t6.xyz = vec3(t4.z * t6.x, t4.y * t6.y, t4.w * t6.z);
					    t1.z = t4.x;
					    t4.w = t6.x;
					    t7.xz = _ShadowMapTexture_TexelSize.xx;
					    t7.y = 0.142857149;
					    t4.xyz = t1.zxw * t7.yxz;
					    t1 = t2.xyxy * _ShadowMapTexture_TexelSize.xyxy + t4.ywxw;
					    t8.xy = t2.xy * _ShadowMapTexture_TexelSize.xy + t4.zw;
					    vec3 txVec20 = vec3(t8.xy,t8.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec20, 0.0);
					    vec3 txVec21 = vec3(t1.xy,t8.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec21, 0.0);
					    vec3 txVec22 = vec3(t1.zw,t8.z);
					    t10_18 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec22, 0.0);
					    t5.y = 7.0;
					    t3.xyz = t3.yyy * t5.xyz;
					    t7.xyz = t18.yyy * t5.xyz;
					    t5.xy = t5.xz * vec2(7.0, 7.0);
					    t18.x = t10_18 * t3.y;
					    t16 = t3.x * t10_16 + t18.x;
					    t8.x = t3.z * t10_8 + t16;
					    t6.w = t4.y;
					    t1 = t2.xyxy * _ShadowMapTexture_TexelSize.xyxy + t6.wywz;
					    t4.yw = t6.yz;
					    vec3 txVec23 = vec3(t1.xy,t8.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec23, 0.0);
					    vec3 txVec24 = vec3(t1.zw,t8.z);
					    t10_18 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec24, 0.0);
					    t8.x = t5.x * t10_16 + t8.x;
					    t1 = t2.xyxy * _ShadowMapTexture_TexelSize.xyxy + t4.xyzy;
					    t3 = t2.xyxy * _ShadowMapTexture_TexelSize.xyxy + t4.xwzw;
					    vec3 txVec25 = vec3(t1.xy,t8.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec25, 0.0);
					    vec3 txVec26 = vec3(t1.zw,t8.z);
					    t10_2 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec26, 0.0);
					    t8.x = t10_16 * 49.0 + t8.x;
					    t8.x = t5.y * t10_2 + t8.x;
					    t8.x = t7.x * t10_18 + t8.x;
					    vec3 txVec27 = vec3(t3.xy,t8.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec27, 0.0);
					    vec3 txVec28 = vec3(t3.zw,t8.z);
					    t10_24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec28, 0.0);
					    t8.x = t7.y * t10_16 + t8.x;
					    t8.x = t7.z * t10_24 + t8.x;
					    t8.x = t8.x * 0.0069444445;
					    t16_16 = (-_LightShadowData.x) + 1.0;
					    t8.x = t8.x * t16_16 + _LightShadowData.x;
					    t0 = t0.xxxx + t8.xxxx;
					    SV_Target0 = t0;
					    return;
					}
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp vec4 unity_ShadowSplitSpheres[4];
					uniform highp vec4 unity_ShadowSplitSqRadii;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp vec4 unity_ShadowFadeCenterAndType;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform highp sampler2D _ShadowMapTexture;
					uniform highp vec4 _ShadowMapTexture_TexelSize;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 tmpvar_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec4 tmpvar_4;
					  tmpvar_4.w = 1.0;
					  tmpvar_4.xyz = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5 = (_CameraToWorld * tmpvar_4);
					  lowp vec4 weights_6;
					  highp vec3 tmpvar_7;
					  tmpvar_7 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[0].xyz);
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[1].xyz);
					  highp vec3 tmpvar_9;
					  tmpvar_9 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[2].xyz);
					  highp vec3 tmpvar_10;
					  tmpvar_10 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[3].xyz);
					  highp vec4 tmpvar_11;
					  tmpvar_11.x = dot (tmpvar_7, tmpvar_7);
					  tmpvar_11.y = dot (tmpvar_8, tmpvar_8);
					  tmpvar_11.z = dot (tmpvar_9, tmpvar_9);
					  tmpvar_11.w = dot (tmpvar_10, tmpvar_10);
					  bvec4 tmpvar_12;
					  tmpvar_12 = lessThan (tmpvar_11, unity_ShadowSplitSqRadii);
					  lowp vec4 tmpvar_13;
					  tmpvar_13 = vec4(tmpvar_12);
					  weights_6.x = tmpvar_13.x;
					  weights_6.yzw = clamp ((tmpvar_13.yzw - tmpvar_13.xyz), 0.0, 1.0);
					  highp vec4 tmpvar_14;
					  tmpvar_14.w = 1.0;
					  tmpvar_14.xyz = (((
					    ((unity_World2Shadow[0] * tmpvar_5).xyz * tmpvar_13.x)
					   + 
					    ((unity_World2Shadow[1] * tmpvar_5).xyz * weights_6.y)
					  ) + (
					    (unity_World2Shadow[2] * tmpvar_5)
					  .xyz * weights_6.z)) + ((unity_World2Shadow[3] * tmpvar_5).xyz * weights_6.w));
					  mediump float shadow_15;
					  shadow_15 = 0.0;
					  highp vec2 tmpvar_16;
					  tmpvar_16 = _ShadowMapTexture_TexelSize.xy;
					  highp vec3 tmpvar_17;
					  tmpvar_17.xy = (tmpvar_14.xy - _ShadowMapTexture_TexelSize.xy);
					  tmpvar_17.z = tmpvar_14.z;
					  highp vec4 tmpvar_18;
					  tmpvar_18 = texture2D (_ShadowMapTexture, tmpvar_17.xy);
					  mediump float tmpvar_19;
					  if ((tmpvar_18.x < tmpvar_14.z)) {
					    tmpvar_19 = 0.0;
					  } else {
					    tmpvar_19 = 1.0;
					  };
					  shadow_15 = tmpvar_19;
					  highp vec2 tmpvar_20;
					  tmpvar_20.x = 0.0;
					  tmpvar_20.y = -(_ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_21;
					  tmpvar_21.xy = (tmpvar_14.xy + tmpvar_20);
					  tmpvar_21.z = tmpvar_14.z;
					  highp vec4 tmpvar_22;
					  tmpvar_22 = texture2D (_ShadowMapTexture, tmpvar_21.xy);
					  highp float tmpvar_23;
					  if ((tmpvar_22.x < tmpvar_14.z)) {
					    tmpvar_23 = 0.0;
					  } else {
					    tmpvar_23 = 1.0;
					  };
					  shadow_15 = (tmpvar_19 + tmpvar_23);
					  highp vec2 tmpvar_24;
					  tmpvar_24.x = tmpvar_16.x;
					  tmpvar_24.y = -(_ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_25;
					  tmpvar_25.xy = (tmpvar_14.xy + tmpvar_24);
					  tmpvar_25.z = tmpvar_14.z;
					  highp vec4 tmpvar_26;
					  tmpvar_26 = texture2D (_ShadowMapTexture, tmpvar_25.xy);
					  highp float tmpvar_27;
					  if ((tmpvar_26.x < tmpvar_14.z)) {
					    tmpvar_27 = 0.0;
					  } else {
					    tmpvar_27 = 1.0;
					  };
					  shadow_15 = (shadow_15 + tmpvar_27);
					  highp vec2 tmpvar_28;
					  tmpvar_28.y = 0.0;
					  tmpvar_28.x = -(_ShadowMapTexture_TexelSize.x);
					  highp vec3 tmpvar_29;
					  tmpvar_29.xy = (tmpvar_14.xy + tmpvar_28);
					  tmpvar_29.z = tmpvar_14.z;
					  highp vec4 tmpvar_30;
					  tmpvar_30 = texture2D (_ShadowMapTexture, tmpvar_29.xy);
					  highp float tmpvar_31;
					  if ((tmpvar_30.x < tmpvar_14.z)) {
					    tmpvar_31 = 0.0;
					  } else {
					    tmpvar_31 = 1.0;
					  };
					  shadow_15 = (shadow_15 + tmpvar_31);
					  highp vec4 tmpvar_32;
					  tmpvar_32 = texture2D (_ShadowMapTexture, tmpvar_14.xy);
					  highp float tmpvar_33;
					  if ((tmpvar_32.x < tmpvar_14.z)) {
					    tmpvar_33 = 0.0;
					  } else {
					    tmpvar_33 = 1.0;
					  };
					  shadow_15 = (shadow_15 + tmpvar_33);
					  highp vec2 tmpvar_34;
					  tmpvar_34.y = 0.0;
					  tmpvar_34.x = tmpvar_16.x;
					  highp vec3 tmpvar_35;
					  tmpvar_35.xy = (tmpvar_14.xy + tmpvar_34);
					  tmpvar_35.z = tmpvar_14.z;
					  highp vec4 tmpvar_36;
					  tmpvar_36 = texture2D (_ShadowMapTexture, tmpvar_35.xy);
					  highp float tmpvar_37;
					  if ((tmpvar_36.x < tmpvar_14.z)) {
					    tmpvar_37 = 0.0;
					  } else {
					    tmpvar_37 = 1.0;
					  };
					  shadow_15 = (shadow_15 + tmpvar_37);
					  highp vec2 tmpvar_38;
					  tmpvar_38.x = -(_ShadowMapTexture_TexelSize.x);
					  tmpvar_38.y = tmpvar_16.y;
					  highp vec3 tmpvar_39;
					  tmpvar_39.xy = (tmpvar_14.xy + tmpvar_38);
					  tmpvar_39.z = tmpvar_14.z;
					  highp vec4 tmpvar_40;
					  tmpvar_40 = texture2D (_ShadowMapTexture, tmpvar_39.xy);
					  highp float tmpvar_41;
					  if ((tmpvar_40.x < tmpvar_14.z)) {
					    tmpvar_41 = 0.0;
					  } else {
					    tmpvar_41 = 1.0;
					  };
					  shadow_15 = (shadow_15 + tmpvar_41);
					  highp vec2 tmpvar_42;
					  tmpvar_42.x = 0.0;
					  tmpvar_42.y = tmpvar_16.y;
					  highp vec3 tmpvar_43;
					  tmpvar_43.xy = (tmpvar_14.xy + tmpvar_42);
					  tmpvar_43.z = tmpvar_14.z;
					  highp vec4 tmpvar_44;
					  tmpvar_44 = texture2D (_ShadowMapTexture, tmpvar_43.xy);
					  highp float tmpvar_45;
					  if ((tmpvar_44.x < tmpvar_14.z)) {
					    tmpvar_45 = 0.0;
					  } else {
					    tmpvar_45 = 1.0;
					  };
					  shadow_15 = (shadow_15 + tmpvar_45);
					  highp vec3 tmpvar_46;
					  tmpvar_46.xy = (tmpvar_14.xy + _ShadowMapTexture_TexelSize.xy);
					  tmpvar_46.z = tmpvar_14.z;
					  highp vec4 tmpvar_47;
					  tmpvar_47 = texture2D (_ShadowMapTexture, tmpvar_46.xy);
					  highp float tmpvar_48;
					  if ((tmpvar_47.x < tmpvar_14.z)) {
					    tmpvar_48 = 0.0;
					  } else {
					    tmpvar_48 = 1.0;
					  };
					  shadow_15 = (shadow_15 + tmpvar_48);
					  shadow_15 = (shadow_15 / 9.0);
					  mediump float tmpvar_49;
					  tmpvar_49 = mix (_LightShadowData.x, 1.0, shadow_15);
					  shadow_15 = tmpvar_49;
					  highp float tmpvar_50;
					  highp vec3 tmpvar_51;
					  tmpvar_51 = (tmpvar_5.xyz - unity_ShadowFadeCenterAndType.xyz);
					  mediump float tmpvar_52;
					  highp float tmpvar_53;
					  tmpvar_53 = clamp (((
					    sqrt(dot (tmpvar_51, tmpvar_51))
					   * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  tmpvar_52 = tmpvar_53;
					  tmpvar_50 = tmpvar_52;
					  shadow_2 = (tmpvar_49 + tmpvar_50);
					  mediump vec4 tmpvar_54;
					  tmpvar_54 = vec4(shadow_2);
					  tmpvar_1 = tmpvar_54;
					  gl_FragData[0] = tmpvar_1;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp vec4 unity_ShadowSplitSpheres[4];
					uniform highp vec4 unity_ShadowSplitSqRadii;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp vec4 unity_ShadowFadeCenterAndType;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					uniform highp vec4 _ShadowMapTexture_TexelSize;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 tmpvar_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec4 tmpvar_4;
					  tmpvar_4.w = 1.0;
					  tmpvar_4.xyz = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5 = (_CameraToWorld * tmpvar_4);
					  lowp vec4 weights_6;
					  highp vec3 tmpvar_7;
					  tmpvar_7 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[0].xyz);
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[1].xyz);
					  highp vec3 tmpvar_9;
					  tmpvar_9 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[2].xyz);
					  highp vec3 tmpvar_10;
					  tmpvar_10 = (tmpvar_5.xyz - unity_ShadowSplitSpheres[3].xyz);
					  highp vec4 tmpvar_11;
					  tmpvar_11.x = dot (tmpvar_7, tmpvar_7);
					  tmpvar_11.y = dot (tmpvar_8, tmpvar_8);
					  tmpvar_11.z = dot (tmpvar_9, tmpvar_9);
					  tmpvar_11.w = dot (tmpvar_10, tmpvar_10);
					  bvec4 tmpvar_12;
					  tmpvar_12 = lessThan (tmpvar_11, unity_ShadowSplitSqRadii);
					  lowp vec4 tmpvar_13;
					  tmpvar_13 = vec4(tmpvar_12);
					  weights_6.x = tmpvar_13.x;
					  weights_6.yzw = clamp ((tmpvar_13.yzw - tmpvar_13.xyz), 0.0, 1.0);
					  highp vec4 tmpvar_14;
					  tmpvar_14.w = 1.0;
					  tmpvar_14.xyz = (((
					    ((unity_World2Shadow[0] * tmpvar_5).xyz * tmpvar_13.x)
					   + 
					    ((unity_World2Shadow[1] * tmpvar_5).xyz * weights_6.y)
					  ) + (
					    (unity_World2Shadow[2] * tmpvar_5)
					  .xyz * weights_6.z)) + ((unity_World2Shadow[3] * tmpvar_5).xyz * weights_6.w));
					  mediump vec3 accum_15;
					  mediump float sum_16;
					  mediump float shadow_17;
					  highp vec3 v_18;
					  highp vec3 u_19;
					  highp vec2 tmpvar_20;
					  tmpvar_20 = ((tmpvar_14.xy * _ShadowMapTexture_TexelSize.zw) + vec2(0.5, 0.5));
					  highp vec2 tmpvar_21;
					  tmpvar_21 = ((floor(tmpvar_20) - vec2(0.5, 0.5)) * _ShadowMapTexture_TexelSize.xy);
					  highp vec2 tmpvar_22;
					  tmpvar_22 = fract(tmpvar_20);
					  highp vec3 tmpvar_23;
					  tmpvar_23.y = 7.0;
					  tmpvar_23.x = (4.0 - (3.0 * tmpvar_22.x));
					  tmpvar_23.z = (1.0 + (3.0 * tmpvar_22.x));
					  highp vec3 tmpvar_24;
					  tmpvar_24.x = (((3.0 - 
					    (2.0 * tmpvar_22.x)
					  ) / tmpvar_23.x) - 2.0);
					  tmpvar_24.y = ((3.0 + tmpvar_22.x) / 7.0);
					  tmpvar_24.z = ((tmpvar_22.x / tmpvar_23.z) + 2.0);
					  u_19 = (tmpvar_24 * _ShadowMapTexture_TexelSize.x);
					  highp vec3 tmpvar_25;
					  tmpvar_25.y = 7.0;
					  tmpvar_25.x = (4.0 - (3.0 * tmpvar_22.y));
					  tmpvar_25.z = (1.0 + (3.0 * tmpvar_22.y));
					  highp vec3 tmpvar_26;
					  tmpvar_26.x = (((3.0 - 
					    (2.0 * tmpvar_22.y)
					  ) / tmpvar_25.x) - 2.0);
					  tmpvar_26.y = ((3.0 + tmpvar_22.y) / 7.0);
					  tmpvar_26.z = ((tmpvar_22.y / tmpvar_25.z) + 2.0);
					  v_18 = (tmpvar_26 * _ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_27;
					  tmpvar_27 = (tmpvar_23 * tmpvar_25.x);
					  accum_15 = tmpvar_27;
					  highp vec2 tmpvar_28;
					  tmpvar_28.x = u_19.x;
					  tmpvar_28.y = v_18.x;
					  highp float depth_29;
					  depth_29 = tmpvar_14.z;
					  highp vec3 uv_30;
					  highp vec3 tmpvar_31;
					  tmpvar_31.xy = (tmpvar_21 + tmpvar_28);
					  tmpvar_31.z = depth_29;
					  uv_30.xy = tmpvar_31.xy;
					  uv_30.z = depth_29;
					  lowp float tmpvar_32;
					  tmpvar_32 = shadow2DEXT (_ShadowMapTexture, uv_30);
					  sum_16 = (accum_15.x * tmpvar_32);
					  highp vec2 tmpvar_33;
					  tmpvar_33.x = u_19.y;
					  tmpvar_33.y = v_18.x;
					  highp float depth_34;
					  depth_34 = tmpvar_14.z;
					  highp vec3 uv_35;
					  highp vec3 tmpvar_36;
					  tmpvar_36.xy = (tmpvar_21 + tmpvar_33);
					  tmpvar_36.z = depth_34;
					  uv_35.xy = tmpvar_36.xy;
					  uv_35.z = depth_34;
					  lowp float tmpvar_37;
					  tmpvar_37 = shadow2DEXT (_ShadowMapTexture, uv_35);
					  sum_16 = (sum_16 + (accum_15.y * tmpvar_37));
					  highp vec2 tmpvar_38;
					  tmpvar_38.x = u_19.z;
					  tmpvar_38.y = v_18.x;
					  highp float depth_39;
					  depth_39 = tmpvar_14.z;
					  highp vec3 uv_40;
					  highp vec3 tmpvar_41;
					  tmpvar_41.xy = (tmpvar_21 + tmpvar_38);
					  tmpvar_41.z = depth_39;
					  uv_40.xy = tmpvar_41.xy;
					  uv_40.z = depth_39;
					  lowp float tmpvar_42;
					  tmpvar_42 = shadow2DEXT (_ShadowMapTexture, uv_40);
					  sum_16 = (sum_16 + (accum_15.z * tmpvar_42));
					  accum_15 = (tmpvar_23 * 7.0);
					  highp vec2 tmpvar_43;
					  tmpvar_43.x = u_19.x;
					  tmpvar_43.y = v_18.y;
					  highp float depth_44;
					  depth_44 = tmpvar_14.z;
					  highp vec3 uv_45;
					  highp vec3 tmpvar_46;
					  tmpvar_46.xy = (tmpvar_21 + tmpvar_43);
					  tmpvar_46.z = depth_44;
					  uv_45.xy = tmpvar_46.xy;
					  uv_45.z = depth_44;
					  lowp float tmpvar_47;
					  tmpvar_47 = shadow2DEXT (_ShadowMapTexture, uv_45);
					  sum_16 = (sum_16 + (accum_15.x * tmpvar_47));
					  highp vec2 tmpvar_48;
					  tmpvar_48.x = u_19.y;
					  tmpvar_48.y = v_18.y;
					  highp float depth_49;
					  depth_49 = tmpvar_14.z;
					  highp vec3 uv_50;
					  highp vec3 tmpvar_51;
					  tmpvar_51.xy = (tmpvar_21 + tmpvar_48);
					  tmpvar_51.z = depth_49;
					  uv_50.xy = tmpvar_51.xy;
					  uv_50.z = depth_49;
					  lowp float tmpvar_52;
					  tmpvar_52 = shadow2DEXT (_ShadowMapTexture, uv_50);
					  sum_16 = (sum_16 + (accum_15.y * tmpvar_52));
					  highp vec2 tmpvar_53;
					  tmpvar_53.x = u_19.z;
					  tmpvar_53.y = v_18.y;
					  highp float depth_54;
					  depth_54 = tmpvar_14.z;
					  highp vec3 uv_55;
					  highp vec3 tmpvar_56;
					  tmpvar_56.xy = (tmpvar_21 + tmpvar_53);
					  tmpvar_56.z = depth_54;
					  uv_55.xy = tmpvar_56.xy;
					  uv_55.z = depth_54;
					  lowp float tmpvar_57;
					  tmpvar_57 = shadow2DEXT (_ShadowMapTexture, uv_55);
					  sum_16 = (sum_16 + (accum_15.z * tmpvar_57));
					  accum_15 = (tmpvar_23 * tmpvar_25.z);
					  highp vec2 tmpvar_58;
					  tmpvar_58.x = u_19.x;
					  tmpvar_58.y = v_18.z;
					  highp float depth_59;
					  depth_59 = tmpvar_14.z;
					  highp vec3 uv_60;
					  highp vec3 tmpvar_61;
					  tmpvar_61.xy = (tmpvar_21 + tmpvar_58);
					  tmpvar_61.z = depth_59;
					  uv_60.xy = tmpvar_61.xy;
					  uv_60.z = depth_59;
					  lowp float tmpvar_62;
					  tmpvar_62 = shadow2DEXT (_ShadowMapTexture, uv_60);
					  sum_16 = (sum_16 + (accum_15.x * tmpvar_62));
					  highp vec2 tmpvar_63;
					  tmpvar_63.x = u_19.y;
					  tmpvar_63.y = v_18.z;
					  highp float depth_64;
					  depth_64 = tmpvar_14.z;
					  highp vec3 uv_65;
					  highp vec3 tmpvar_66;
					  tmpvar_66.xy = (tmpvar_21 + tmpvar_63);
					  tmpvar_66.z = depth_64;
					  uv_65.xy = tmpvar_66.xy;
					  uv_65.z = depth_64;
					  lowp float tmpvar_67;
					  tmpvar_67 = shadow2DEXT (_ShadowMapTexture, uv_65);
					  sum_16 = (sum_16 + (accum_15.y * tmpvar_67));
					  highp vec2 tmpvar_68;
					  tmpvar_68.x = u_19.z;
					  tmpvar_68.y = v_18.z;
					  highp float depth_69;
					  depth_69 = tmpvar_14.z;
					  highp vec3 uv_70;
					  highp vec3 tmpvar_71;
					  tmpvar_71.xy = (tmpvar_21 + tmpvar_68);
					  tmpvar_71.z = depth_69;
					  uv_70.xy = tmpvar_71.xy;
					  uv_70.z = depth_69;
					  lowp float tmpvar_72;
					  tmpvar_72 = shadow2DEXT (_ShadowMapTexture, uv_70);
					  sum_16 = (sum_16 + (accum_15.z * tmpvar_72));
					  shadow_17 = (sum_16 / 144.0);
					  mediump float tmpvar_73;
					  tmpvar_73 = mix (_LightShadowData.x, 1.0, shadow_17);
					  shadow_17 = tmpvar_73;
					  highp float tmpvar_74;
					  highp vec3 tmpvar_75;
					  tmpvar_75 = (tmpvar_5.xyz - unity_ShadowFadeCenterAndType.xyz);
					  mediump float tmpvar_76;
					  highp float tmpvar_77;
					  tmpvar_77 = clamp (((
					    sqrt(dot (tmpvar_75, tmpvar_75))
					   * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  tmpvar_76 = tmpvar_77;
					  tmpvar_74 = tmpvar_76;
					  shadow_2 = (tmpvar_73 + tmpvar_74);
					  mediump vec4 tmpvar_78;
					  tmpvar_78 = vec4(shadow_2);
					  tmpvar_1 = tmpvar_78;
					  gl_FragData[0] = tmpvar_1;
					}
					
					
					#endif
}
SubProgram "gles3 " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" }
					
					//ShaderGLESExporter
					#ifdef VERTEX
					#version 300 es
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					in highp vec4 in_POSITION0;
					in highp vec2 in_TEXCOORD0;
					in highp vec3 in_NORMAL0;
					out highp vec2 vs_TEXCOORD0;
					out highp vec3 vs_TEXCOORD1;
					out highp vec3 vs_TEXCOORD2;
					out highp vec3 vs_TEXCOORD3;
					vec4 t0;
					vec4 t1;
					void main()
					{
					    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
					    vs_TEXCOORD1.xyz = in_NORMAL0.xyz;
					    t0 = in_POSITION0.yyyy * glstate_matrix_mvp[1];
					    t0 = glstate_matrix_mvp[0] * in_POSITION0.xxxx + t0;
					    t0 = glstate_matrix_mvp[2] * in_POSITION0.zzzz + t0;
					    t0 = glstate_matrix_mvp[3] * in_POSITION0.wwww + t0;
					    t1.x = t0.y * _ProjectionParams.x;
					    t1.xyz = t1.xxx * unity_CameraInvProjection[1].xyz;
					    t1.xyz = unity_CameraInvProjection[0].xyz * t0.xxx + t1.xyz;
					    gl_Position = t0;
					    t0.xyz = t1.xyz + (-unity_CameraInvProjection[2].xyz);
					    t1.xyz = t1.xyz + unity_CameraInvProjection[2].xyz;
					    t1.xyz = t1.xyz + unity_CameraInvProjection[3].xyz;
					    t0.xyz = t0.xyz + unity_CameraInvProjection[3].xyz;
					    t0.w = (-t0.z);
					    vs_TEXCOORD2.xyz = t0.xyw;
					    t1.w = (-t1.z);
					    vs_TEXCOORD3.xyz = t1.xyw;
					    return;
					}
					#endif
					#ifdef FRAGMENT
					#version 300 es
					precision highp float;
					precision highp int;
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					uniform highp sampler2D _CameraDepthTexture;
					uniform lowp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
					uniform lowp sampler2D _ShadowMapTexture;
					in highp vec2 vs_TEXCOORD0;
					in highp vec3 vs_TEXCOORD1;
					in highp vec3 vs_TEXCOORD2;
					in highp vec3 vs_TEXCOORD3;
					layout(location = 0) out lowp vec4 SV_Target0;
					vec4 t0;
					vec4 t1;
					lowp float t10_1;
					bvec4 tb1;
					vec4 t2;
					vec4 t3;
					lowp vec3 t10_3;
					vec4 t4;
					vec3 t5;
					vec4 t6;
					vec3 t7;
					vec3 t8;
					lowp float t10_8;
					vec3 t9;
					float t16;
					mediump float t16_16;
					lowp float t10_16;
					vec2 t17;
					lowp float t10_17;
					lowp float t10_24;
					void main()
					{
					    t0.x = texture(_CameraDepthTexture, vs_TEXCOORD0.xy).x;
					    t8.x = _ZBufferParams.x * t0.x + _ZBufferParams.y;
					    t8.x = float(1.0) / t8.x;
					    t16 = (-t8.x) + t0.x;
					    t8.x = unity_OrthoParams.w * t16 + t8.x;
					    t1.xyz = (-vs_TEXCOORD2.xyz) + vs_TEXCOORD3.xyz;
					    t0.xzw = t0.xxx * t1.xyz + vs_TEXCOORD2.xyz;
					    t0.xzw = (-vs_TEXCOORD1.xyz) * t8.xxx + t0.xzw;
					    t1.xyz = t8.xxx * vs_TEXCOORD1.xyz;
					    t0.xyz = unity_OrthoParams.www * t0.xzw + t1.xyz;
					    t1 = t0.yyyy * _CameraToWorld[1];
					    t1 = _CameraToWorld[0] * t0.xxxx + t1;
					    t0 = _CameraToWorld[2] * t0.zzzz + t1;
					    t0 = t0 + _CameraToWorld[3];
					    t1.xyz = t0.xyz + (-unity_ShadowSplitSpheres[0].xyz);
					    t1.x = dot(t1.xyz, t1.xyz);
					    t2.xyz = t0.xyz + (-unity_ShadowSplitSpheres[1].xyz);
					    t1.y = dot(t2.xyz, t2.xyz);
					    t2.xyz = t0.xyz + (-unity_ShadowSplitSpheres[2].xyz);
					    t1.z = dot(t2.xyz, t2.xyz);
					    t2.xyz = t0.xyz + (-unity_ShadowSplitSpheres[3].xyz);
					    t1.w = dot(t2.xyz, t2.xyz);
					    tb1 = lessThan(t1, unity_ShadowSplitSqRadii);
					    t10_3.x = (tb1.x) ? float(-1.0) : float(-0.0);
					    t10_3.y = (tb1.y) ? float(-1.0) : float(-0.0);
					    t10_3.z = (tb1.z) ? float(-1.0) : float(-0.0);
					    t1 = mix(vec4(0.0, 0.0, 0.0, 0.0), vec4(1.0, 1.0, 1.0, 1.0), vec4(tb1));
					    t10_3.xyz = vec3(t10_3.x + t1.y, t10_3.y + t1.z, t10_3.z + t1.w);
					    t10_3.xyz = max(t10_3.xyz, vec3(0.0, 0.0, 0.0));
					    t9.xyz = t0.yyy * unity_World2Shadow[1][1].xyz;
					    t9.xyz = unity_World2Shadow[1][0].xyz * t0.xxx + t9.xyz;
					    t9.xyz = unity_World2Shadow[1][2].xyz * t0.zzz + t9.xyz;
					    t9.xyz = unity_World2Shadow[1][3].xyz * t0.www + t9.xyz;
					    t9.xyz = t10_3.xxx * t9.xyz;
					    t2.xyz = t0.yyy * unity_World2Shadow[0][1].xyz;
					    t2.xyz = unity_World2Shadow[0][0].xyz * t0.xxx + t2.xyz;
					    t2.xyz = unity_World2Shadow[0][2].xyz * t0.zzz + t2.xyz;
					    t2.xyz = unity_World2Shadow[0][3].xyz * t0.www + t2.xyz;
					    t1.xyz = t2.xyz * t1.xxx + t9.xyz;
					    t2.xyz = t0.yyy * unity_World2Shadow[2][1].xyz;
					    t2.xyz = unity_World2Shadow[2][0].xyz * t0.xxx + t2.xyz;
					    t2.xyz = unity_World2Shadow[2][2].xyz * t0.zzz + t2.xyz;
					    t2.xyz = unity_World2Shadow[2][3].xyz * t0.www + t2.xyz;
					    t1.xyz = t2.xyz * t10_3.yyy + t1.xyz;
					    t2.xyz = t0.yyy * unity_World2Shadow[3][1].xyz;
					    t2.xyz = unity_World2Shadow[3][0].xyz * t0.xxx + t2.xyz;
					    t2.xyz = unity_World2Shadow[3][2].xyz * t0.zzz + t2.xyz;
					    t2.xyz = unity_World2Shadow[3][3].xyz * t0.www + t2.xyz;
					    t0.xyz = t0.xyz + (-unity_ShadowFadeCenterAndType.xyz);
					    t0.x = dot(t0.xyz, t0.xyz);
					    t0.x = sqrt(t0.x);
					    t0.x = t0.x * _LightShadowData.z + _LightShadowData.w;
					    t0.x = clamp(t0.x, 0.0, 1.0);
					    t8.xyz = t2.xyz * t10_3.zzz + t1.xyz;
					    t8.xy = t8.xy * _ShadowMapTexture_TexelSize.zw + vec2(0.5, 0.5);
					    t1.xy = floor(t8.xy);
					    t8.xy = fract(t8.xy);
					    t1.xy = t1.xy + vec2(-0.5, -0.5);
					    t17.xy = (-t8.xy) * vec2(2.0, 2.0) + vec2(3.0, 3.0);
					    t2.xy = (-t8.xy) * vec2(3.0, 3.0) + vec2(4.0, 4.0);
					    t17.xy = t17.xy / t2.xy;
					    t3.xy = t17.xy + vec2(-2.0, -2.0);
					    t4.z = t3.y;
					    t17.xy = t8.xy * vec2(3.0, 3.0) + vec2(1.0, 1.0);
					    t2.xz = t8.xy / t17.xy;
					    t4.xw = t2.xz + vec2(2.0, 2.0);
					    t3.w = t4.x;
					    t2.xz = t8.xy + vec2(3.0, 3.0);
					    t8.x = t8.x * 3.0;
					    t5.xz = t8.xx * vec2(-1.0, 1.0) + vec2(4.0, 1.0);
					    t4.xy = t2.xz * _ShadowMapTexture_TexelSize.xy;
					    t6.xz = _ShadowMapTexture_TexelSize.yy;
					    t6.y = 0.142857149;
					    t6.xyz = vec3(t4.z * t6.x, t4.y * t6.y, t4.w * t6.z);
					    t3.z = t4.x;
					    t4.w = t6.x;
					    t7.xz = _ShadowMapTexture_TexelSize.xx;
					    t7.y = 0.142857149;
					    t4.xyz = t3.zxw * t7.yxz;
					    t3 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t4.ywxw;
					    t8.xy = t1.xy * _ShadowMapTexture_TexelSize.xy + t4.zw;
					    vec3 txVec1 = vec3(t8.xy,t8.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec1, 0.0);
					    vec3 txVec2 = vec3(t3.xy,t8.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec2, 0.0);
					    vec3 txVec3 = vec3(t3.zw,t8.z);
					    t10_17 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec3, 0.0);
					    t5.y = 7.0;
					    t2.xyz = t2.yyy * t5.xyz;
					    t7.xyz = t17.yyy * t5.xyz;
					    t5.xy = t5.xz * vec2(7.0, 7.0);
					    t17.x = t10_17 * t2.y;
					    t16 = t2.x * t10_16 + t17.x;
					    t8.x = t2.z * t10_8 + t16;
					    t6.w = t4.y;
					    t2 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t6.wywz;
					    t4.yw = t6.yz;
					    vec3 txVec4 = vec3(t2.xy,t8.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec4, 0.0);
					    vec3 txVec5 = vec3(t2.zw,t8.z);
					    t10_17 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec5, 0.0);
					    t8.x = t5.x * t10_16 + t8.x;
					    t2 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t4.xyzy;
					    t3 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t4.xwzw;
					    vec3 txVec6 = vec3(t2.xy,t8.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec6, 0.0);
					    vec3 txVec7 = vec3(t2.zw,t8.z);
					    t10_1 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec7, 0.0);
					    t8.x = t10_16 * 49.0 + t8.x;
					    t8.x = t5.y * t10_1 + t8.x;
					    t8.x = t7.x * t10_17 + t8.x;
					    vec3 txVec8 = vec3(t3.xy,t8.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec8, 0.0);
					    vec3 txVec9 = vec3(t3.zw,t8.z);
					    t10_24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec9, 0.0);
					    t8.x = t7.y * t10_16 + t8.x;
					    t8.x = t7.z * t10_24 + t8.x;
					    t8.x = t8.x * 0.0069444445;
					    t16_16 = (-_LightShadowData.x) + 1.0;
					    t8.x = t8.x * t16_16 + _LightShadowData.x;
					    t0 = t0.xxxx + t8.xxxx;
					    SV_Target0 = t0;
					    return;
					}
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SINGLE_CASCADE" "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform highp sampler2D _ShadowMapTexture;
					uniform highp vec4 _ShadowMapTexture_TexelSize;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 tmpvar_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec3 tmpvar_4;
					  tmpvar_4 = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5.w = 1.0;
					  tmpvar_5.xyz = tmpvar_4;
					  highp vec4 tmpvar_6;
					  tmpvar_6.w = 0.0;
					  tmpvar_6.xyz = (unity_World2Shadow[0] * (_CameraToWorld * tmpvar_5)).xyz;
					  mediump float shadow_7;
					  shadow_7 = 0.0;
					  highp vec2 tmpvar_8;
					  tmpvar_8 = _ShadowMapTexture_TexelSize.xy;
					  highp vec3 tmpvar_9;
					  tmpvar_9.xy = (tmpvar_6.xy - _ShadowMapTexture_TexelSize.xy);
					  tmpvar_9.z = tmpvar_6.z;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = texture2D (_ShadowMapTexture, tmpvar_9.xy);
					  mediump float tmpvar_11;
					  if ((tmpvar_10.x < tmpvar_6.z)) {
					    tmpvar_11 = 0.0;
					  } else {
					    tmpvar_11 = 1.0;
					  };
					  shadow_7 = tmpvar_11;
					  highp vec2 tmpvar_12;
					  tmpvar_12.x = 0.0;
					  tmpvar_12.y = -(_ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_13;
					  tmpvar_13.xy = (tmpvar_6.xy + tmpvar_12);
					  tmpvar_13.z = tmpvar_6.z;
					  highp vec4 tmpvar_14;
					  tmpvar_14 = texture2D (_ShadowMapTexture, tmpvar_13.xy);
					  highp float tmpvar_15;
					  if ((tmpvar_14.x < tmpvar_6.z)) {
					    tmpvar_15 = 0.0;
					  } else {
					    tmpvar_15 = 1.0;
					  };
					  shadow_7 = (tmpvar_11 + tmpvar_15);
					  highp vec2 tmpvar_16;
					  tmpvar_16.x = tmpvar_8.x;
					  tmpvar_16.y = -(_ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_17;
					  tmpvar_17.xy = (tmpvar_6.xy + tmpvar_16);
					  tmpvar_17.z = tmpvar_6.z;
					  highp vec4 tmpvar_18;
					  tmpvar_18 = texture2D (_ShadowMapTexture, tmpvar_17.xy);
					  highp float tmpvar_19;
					  if ((tmpvar_18.x < tmpvar_6.z)) {
					    tmpvar_19 = 0.0;
					  } else {
					    tmpvar_19 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_19);
					  highp vec2 tmpvar_20;
					  tmpvar_20.y = 0.0;
					  tmpvar_20.x = -(_ShadowMapTexture_TexelSize.x);
					  highp vec3 tmpvar_21;
					  tmpvar_21.xy = (tmpvar_6.xy + tmpvar_20);
					  tmpvar_21.z = tmpvar_6.z;
					  highp vec4 tmpvar_22;
					  tmpvar_22 = texture2D (_ShadowMapTexture, tmpvar_21.xy);
					  highp float tmpvar_23;
					  if ((tmpvar_22.x < tmpvar_6.z)) {
					    tmpvar_23 = 0.0;
					  } else {
					    tmpvar_23 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_23);
					  highp vec4 tmpvar_24;
					  tmpvar_24 = texture2D (_ShadowMapTexture, tmpvar_6.xy);
					  highp float tmpvar_25;
					  if ((tmpvar_24.x < tmpvar_6.z)) {
					    tmpvar_25 = 0.0;
					  } else {
					    tmpvar_25 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_25);
					  highp vec2 tmpvar_26;
					  tmpvar_26.y = 0.0;
					  tmpvar_26.x = tmpvar_8.x;
					  highp vec3 tmpvar_27;
					  tmpvar_27.xy = (tmpvar_6.xy + tmpvar_26);
					  tmpvar_27.z = tmpvar_6.z;
					  highp vec4 tmpvar_28;
					  tmpvar_28 = texture2D (_ShadowMapTexture, tmpvar_27.xy);
					  highp float tmpvar_29;
					  if ((tmpvar_28.x < tmpvar_6.z)) {
					    tmpvar_29 = 0.0;
					  } else {
					    tmpvar_29 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_29);
					  highp vec2 tmpvar_30;
					  tmpvar_30.x = -(_ShadowMapTexture_TexelSize.x);
					  tmpvar_30.y = tmpvar_8.y;
					  highp vec3 tmpvar_31;
					  tmpvar_31.xy = (tmpvar_6.xy + tmpvar_30);
					  tmpvar_31.z = tmpvar_6.z;
					  highp vec4 tmpvar_32;
					  tmpvar_32 = texture2D (_ShadowMapTexture, tmpvar_31.xy);
					  highp float tmpvar_33;
					  if ((tmpvar_32.x < tmpvar_6.z)) {
					    tmpvar_33 = 0.0;
					  } else {
					    tmpvar_33 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_33);
					  highp vec2 tmpvar_34;
					  tmpvar_34.x = 0.0;
					  tmpvar_34.y = tmpvar_8.y;
					  highp vec3 tmpvar_35;
					  tmpvar_35.xy = (tmpvar_6.xy + tmpvar_34);
					  tmpvar_35.z = tmpvar_6.z;
					  highp vec4 tmpvar_36;
					  tmpvar_36 = texture2D (_ShadowMapTexture, tmpvar_35.xy);
					  highp float tmpvar_37;
					  if ((tmpvar_36.x < tmpvar_6.z)) {
					    tmpvar_37 = 0.0;
					  } else {
					    tmpvar_37 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_37);
					  highp vec3 tmpvar_38;
					  tmpvar_38.xy = (tmpvar_6.xy + _ShadowMapTexture_TexelSize.xy);
					  tmpvar_38.z = tmpvar_6.z;
					  highp vec4 tmpvar_39;
					  tmpvar_39 = texture2D (_ShadowMapTexture, tmpvar_38.xy);
					  highp float tmpvar_40;
					  if ((tmpvar_39.x < tmpvar_6.z)) {
					    tmpvar_40 = 0.0;
					  } else {
					    tmpvar_40 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_40);
					  shadow_7 = (shadow_7 / 9.0);
					  mediump float tmpvar_41;
					  tmpvar_41 = mix (_LightShadowData.x, 1.0, shadow_7);
					  shadow_7 = tmpvar_41;
					  highp float tmpvar_42;
					  tmpvar_42 = clamp (((tmpvar_4.z * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  shadow_2 = (tmpvar_41 + tmpvar_42);
					  mediump vec4 tmpvar_43;
					  tmpvar_43 = vec4(shadow_2);
					  tmpvar_1 = tmpvar_43;
					  gl_FragData[0] = tmpvar_1;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					uniform highp vec4 _ShadowMapTexture_TexelSize;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 tmpvar_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec3 tmpvar_4;
					  tmpvar_4 = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5.w = 1.0;
					  tmpvar_5.xyz = tmpvar_4;
					  highp vec4 tmpvar_6;
					  tmpvar_6.w = 0.0;
					  tmpvar_6.xyz = (unity_World2Shadow[0] * (_CameraToWorld * tmpvar_5)).xyz;
					  mediump vec3 accum_7;
					  mediump float sum_8;
					  mediump float shadow_9;
					  highp vec3 v_10;
					  highp vec3 u_11;
					  highp vec2 tmpvar_12;
					  tmpvar_12 = ((tmpvar_6.xy * _ShadowMapTexture_TexelSize.zw) + vec2(0.5, 0.5));
					  highp vec2 tmpvar_13;
					  tmpvar_13 = ((floor(tmpvar_12) - vec2(0.5, 0.5)) * _ShadowMapTexture_TexelSize.xy);
					  highp vec2 tmpvar_14;
					  tmpvar_14 = fract(tmpvar_12);
					  highp vec3 tmpvar_15;
					  tmpvar_15.y = 7.0;
					  tmpvar_15.x = (4.0 - (3.0 * tmpvar_14.x));
					  tmpvar_15.z = (1.0 + (3.0 * tmpvar_14.x));
					  highp vec3 tmpvar_16;
					  tmpvar_16.x = (((3.0 - 
					    (2.0 * tmpvar_14.x)
					  ) / tmpvar_15.x) - 2.0);
					  tmpvar_16.y = ((3.0 + tmpvar_14.x) / 7.0);
					  tmpvar_16.z = ((tmpvar_14.x / tmpvar_15.z) + 2.0);
					  u_11 = (tmpvar_16 * _ShadowMapTexture_TexelSize.x);
					  highp vec3 tmpvar_17;
					  tmpvar_17.y = 7.0;
					  tmpvar_17.x = (4.0 - (3.0 * tmpvar_14.y));
					  tmpvar_17.z = (1.0 + (3.0 * tmpvar_14.y));
					  highp vec3 tmpvar_18;
					  tmpvar_18.x = (((3.0 - 
					    (2.0 * tmpvar_14.y)
					  ) / tmpvar_17.x) - 2.0);
					  tmpvar_18.y = ((3.0 + tmpvar_14.y) / 7.0);
					  tmpvar_18.z = ((tmpvar_14.y / tmpvar_17.z) + 2.0);
					  v_10 = (tmpvar_18 * _ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_19;
					  tmpvar_19 = (tmpvar_15 * tmpvar_17.x);
					  accum_7 = tmpvar_19;
					  highp vec2 tmpvar_20;
					  tmpvar_20.x = u_11.x;
					  tmpvar_20.y = v_10.x;
					  highp float depth_21;
					  depth_21 = tmpvar_6.z;
					  highp vec3 uv_22;
					  highp vec3 tmpvar_23;
					  tmpvar_23.xy = (tmpvar_13 + tmpvar_20);
					  tmpvar_23.z = depth_21;
					  uv_22.xy = tmpvar_23.xy;
					  uv_22.z = depth_21;
					  lowp float tmpvar_24;
					  tmpvar_24 = shadow2DEXT (_ShadowMapTexture, uv_22);
					  sum_8 = (accum_7.x * tmpvar_24);
					  highp vec2 tmpvar_25;
					  tmpvar_25.x = u_11.y;
					  tmpvar_25.y = v_10.x;
					  highp float depth_26;
					  depth_26 = tmpvar_6.z;
					  highp vec3 uv_27;
					  highp vec3 tmpvar_28;
					  tmpvar_28.xy = (tmpvar_13 + tmpvar_25);
					  tmpvar_28.z = depth_26;
					  uv_27.xy = tmpvar_28.xy;
					  uv_27.z = depth_26;
					  lowp float tmpvar_29;
					  tmpvar_29 = shadow2DEXT (_ShadowMapTexture, uv_27);
					  sum_8 = (sum_8 + (accum_7.y * tmpvar_29));
					  highp vec2 tmpvar_30;
					  tmpvar_30.x = u_11.z;
					  tmpvar_30.y = v_10.x;
					  highp float depth_31;
					  depth_31 = tmpvar_6.z;
					  highp vec3 uv_32;
					  highp vec3 tmpvar_33;
					  tmpvar_33.xy = (tmpvar_13 + tmpvar_30);
					  tmpvar_33.z = depth_31;
					  uv_32.xy = tmpvar_33.xy;
					  uv_32.z = depth_31;
					  lowp float tmpvar_34;
					  tmpvar_34 = shadow2DEXT (_ShadowMapTexture, uv_32);
					  sum_8 = (sum_8 + (accum_7.z * tmpvar_34));
					  accum_7 = (tmpvar_15 * 7.0);
					  highp vec2 tmpvar_35;
					  tmpvar_35.x = u_11.x;
					  tmpvar_35.y = v_10.y;
					  highp float depth_36;
					  depth_36 = tmpvar_6.z;
					  highp vec3 uv_37;
					  highp vec3 tmpvar_38;
					  tmpvar_38.xy = (tmpvar_13 + tmpvar_35);
					  tmpvar_38.z = depth_36;
					  uv_37.xy = tmpvar_38.xy;
					  uv_37.z = depth_36;
					  lowp float tmpvar_39;
					  tmpvar_39 = shadow2DEXT (_ShadowMapTexture, uv_37);
					  sum_8 = (sum_8 + (accum_7.x * tmpvar_39));
					  highp vec2 tmpvar_40;
					  tmpvar_40.x = u_11.y;
					  tmpvar_40.y = v_10.y;
					  highp float depth_41;
					  depth_41 = tmpvar_6.z;
					  highp vec3 uv_42;
					  highp vec3 tmpvar_43;
					  tmpvar_43.xy = (tmpvar_13 + tmpvar_40);
					  tmpvar_43.z = depth_41;
					  uv_42.xy = tmpvar_43.xy;
					  uv_42.z = depth_41;
					  lowp float tmpvar_44;
					  tmpvar_44 = shadow2DEXT (_ShadowMapTexture, uv_42);
					  sum_8 = (sum_8 + (accum_7.y * tmpvar_44));
					  highp vec2 tmpvar_45;
					  tmpvar_45.x = u_11.z;
					  tmpvar_45.y = v_10.y;
					  highp float depth_46;
					  depth_46 = tmpvar_6.z;
					  highp vec3 uv_47;
					  highp vec3 tmpvar_48;
					  tmpvar_48.xy = (tmpvar_13 + tmpvar_45);
					  tmpvar_48.z = depth_46;
					  uv_47.xy = tmpvar_48.xy;
					  uv_47.z = depth_46;
					  lowp float tmpvar_49;
					  tmpvar_49 = shadow2DEXT (_ShadowMapTexture, uv_47);
					  sum_8 = (sum_8 + (accum_7.z * tmpvar_49));
					  accum_7 = (tmpvar_15 * tmpvar_17.z);
					  highp vec2 tmpvar_50;
					  tmpvar_50.x = u_11.x;
					  tmpvar_50.y = v_10.z;
					  highp float depth_51;
					  depth_51 = tmpvar_6.z;
					  highp vec3 uv_52;
					  highp vec3 tmpvar_53;
					  tmpvar_53.xy = (tmpvar_13 + tmpvar_50);
					  tmpvar_53.z = depth_51;
					  uv_52.xy = tmpvar_53.xy;
					  uv_52.z = depth_51;
					  lowp float tmpvar_54;
					  tmpvar_54 = shadow2DEXT (_ShadowMapTexture, uv_52);
					  sum_8 = (sum_8 + (accum_7.x * tmpvar_54));
					  highp vec2 tmpvar_55;
					  tmpvar_55.x = u_11.y;
					  tmpvar_55.y = v_10.z;
					  highp float depth_56;
					  depth_56 = tmpvar_6.z;
					  highp vec3 uv_57;
					  highp vec3 tmpvar_58;
					  tmpvar_58.xy = (tmpvar_13 + tmpvar_55);
					  tmpvar_58.z = depth_56;
					  uv_57.xy = tmpvar_58.xy;
					  uv_57.z = depth_56;
					  lowp float tmpvar_59;
					  tmpvar_59 = shadow2DEXT (_ShadowMapTexture, uv_57);
					  sum_8 = (sum_8 + (accum_7.y * tmpvar_59));
					  highp vec2 tmpvar_60;
					  tmpvar_60.x = u_11.z;
					  tmpvar_60.y = v_10.z;
					  highp float depth_61;
					  depth_61 = tmpvar_6.z;
					  highp vec3 uv_62;
					  highp vec3 tmpvar_63;
					  tmpvar_63.xy = (tmpvar_13 + tmpvar_60);
					  tmpvar_63.z = depth_61;
					  uv_62.xy = tmpvar_63.xy;
					  uv_62.z = depth_61;
					  lowp float tmpvar_64;
					  tmpvar_64 = shadow2DEXT (_ShadowMapTexture, uv_62);
					  sum_8 = (sum_8 + (accum_7.z * tmpvar_64));
					  shadow_9 = (sum_8 / 144.0);
					  mediump float tmpvar_65;
					  tmpvar_65 = mix (_LightShadowData.x, 1.0, shadow_9);
					  shadow_9 = tmpvar_65;
					  highp float tmpvar_66;
					  tmpvar_66 = clamp (((tmpvar_4.z * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  shadow_2 = (tmpvar_65 + tmpvar_66);
					  mediump vec4 tmpvar_67;
					  tmpvar_67 = vec4(shadow_2);
					  tmpvar_1 = tmpvar_67;
					  gl_FragData[0] = tmpvar_1;
					}
					
					
					#endif
}
SubProgram "gles3 " {
Keywords { "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
					//ShaderGLESExporter
					#ifdef VERTEX
					#version 300 es
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					in highp vec4 in_POSITION0;
					in highp vec2 in_TEXCOORD0;
					in highp vec3 in_NORMAL0;
					out highp vec2 vs_TEXCOORD0;
					out highp vec3 vs_TEXCOORD1;
					out highp vec3 vs_TEXCOORD2;
					out highp vec3 vs_TEXCOORD3;
					vec4 t0;
					vec4 t1;
					void main()
					{
					    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
					    vs_TEXCOORD1.xyz = in_NORMAL0.xyz;
					    t0 = in_POSITION0.yyyy * glstate_matrix_mvp[1];
					    t0 = glstate_matrix_mvp[0] * in_POSITION0.xxxx + t0;
					    t0 = glstate_matrix_mvp[2] * in_POSITION0.zzzz + t0;
					    t0 = glstate_matrix_mvp[3] * in_POSITION0.wwww + t0;
					    t1.x = t0.y * _ProjectionParams.x;
					    t1.xyz = t1.xxx * unity_CameraInvProjection[1].xyz;
					    t1.xyz = unity_CameraInvProjection[0].xyz * t0.xxx + t1.xyz;
					    gl_Position = t0;
					    t0.xyz = t1.xyz + (-unity_CameraInvProjection[2].xyz);
					    t1.xyz = t1.xyz + unity_CameraInvProjection[2].xyz;
					    t1.xyz = t1.xyz + unity_CameraInvProjection[3].xyz;
					    t0.xyz = t0.xyz + unity_CameraInvProjection[3].xyz;
					    t0.w = (-t0.z);
					    vs_TEXCOORD2.xyz = t0.xyw;
					    t1.w = (-t1.z);
					    vs_TEXCOORD3.xyz = t1.xyw;
					    return;
					}
					#endif
					#ifdef FRAGMENT
					#version 300 es
					precision highp float;
					precision highp int;
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					uniform highp sampler2D _CameraDepthTexture;
					uniform lowp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
					uniform lowp sampler2D _ShadowMapTexture;
					in highp vec2 vs_TEXCOORD0;
					in highp vec3 vs_TEXCOORD1;
					in highp vec3 vs_TEXCOORD2;
					in highp vec3 vs_TEXCOORD3;
					layout(location = 0) out lowp vec4 SV_Target0;
					vec4 t0;
					lowp float t10_0;
					vec4 t1;
					lowp float t10_1;
					vec4 t2;
					vec3 t3;
					vec4 t4;
					vec4 t5;
					vec3 t6;
					vec4 t7;
					float t8;
					mediump float t16_8;
					lowp float t10_8;
					vec3 t9;
					vec2 t10;
					float t16;
					lowp float t10_16;
					vec2 t18;
					float t24;
					float t25;
					void main()
					{
					    t0.xz = _ShadowMapTexture_TexelSize.yy;
					    t0.y = 0.142857149;
					    t24 = texture(_CameraDepthTexture, vs_TEXCOORD0.xy).x;
					    t1.x = _ZBufferParams.x * t24 + _ZBufferParams.y;
					    t1.x = float(1.0) / t1.x;
					    t9.x = t24 + (-t1.x);
					    t1.x = unity_OrthoParams.w * t9.x + t1.x;
					    t9.xyz = (-vs_TEXCOORD2.xyz) + vs_TEXCOORD3.xyz;
					    t9.xyz = vec3(t24) * t9.xyz + vs_TEXCOORD2.xyz;
					    t9.xyz = (-vs_TEXCOORD1.xyz) * t1.xxx + t9.xyz;
					    t2.xyz = t1.xxx * vs_TEXCOORD1.xyz;
					    t1.xyz = unity_OrthoParams.www * t9.xyz + t2.xyz;
					    t2 = t1.yyyy * _CameraToWorld[1];
					    t2 = _CameraToWorld[0] * t1.xxxx + t2;
					    t2 = _CameraToWorld[2] * t1.zzzz + t2;
					    t24 = t1.z * _LightShadowData.z + _LightShadowData.w;
					    t24 = clamp(t24, 0.0, 1.0);
					    t1 = t2 + _CameraToWorld[3];
					    t2.xyz = t1.yyy * unity_World2Shadow[0][1].xyz;
					    t2.xyz = unity_World2Shadow[0][0].xyz * t1.xxx + t2.xyz;
					    t1.xyz = unity_World2Shadow[0][2].xyz * t1.zzz + t2.xyz;
					    t1.xyz = unity_World2Shadow[0][3].xyz * t1.www + t1.xyz;
					    t1.xy = t1.xy * _ShadowMapTexture_TexelSize.zw + vec2(0.5, 0.5);
					    t2.xy = fract(t1.xy);
					    t1.xy = floor(t1.xy);
					    t1.xy = t1.xy + vec2(-0.5, -0.5);
					    t18.xy = (-t2.xy) * vec2(2.0, 2.0) + vec2(3.0, 3.0);
					    t3.xy = (-t2.xy) * vec2(3.0, 3.0) + vec2(4.0, 4.0);
					    t18.xy = t18.xy / t3.xy;
					    t4.xy = t18.xy + vec2(-2.0, -2.0);
					    t5.z = t4.y;
					    t18.xy = t2.xy * vec2(3.0, 3.0) + vec2(1.0, 1.0);
					    t3.xz = t2.xy / t18.xy;
					    t5.xw = t3.xz + vec2(2.0, 2.0);
					    t4.w = t5.x;
					    t10.xy = t2.xy + vec2(3.0, 3.0);
					    t25 = t2.x * 3.0;
					    t6.xz = vec2(t25) * vec2(-1.0, 1.0) + vec2(4.0, 1.0);
					    t5.xy = t10.xy * _ShadowMapTexture_TexelSize.xy;
					    t7.xyz = vec3(t0.x * t5.z, t0.y * t5.y, t0.z * t5.w);
					    t4.z = t5.x;
					    t5.w = t7.x;
					    t0.xz = _ShadowMapTexture_TexelSize.xx;
					    t0.y = 0.142857149;
					    t5.xyz = t0.yxz * t4.zxw;
					    t4 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t5.ywxw;
					    t0.xy = t1.xy * _ShadowMapTexture_TexelSize.xy + t5.zw;
					    vec3 txVec1 = vec3(t0.xy,t1.z);
					    t10_0 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec1, 0.0);
					    vec3 txVec2 = vec3(t4.xy,t1.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec2, 0.0);
					    vec3 txVec3 = vec3(t4.zw,t1.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec3, 0.0);
					    t6.y = 7.0;
					    t2.xyz = t3.yyy * t6.xyz;
					    t3.xyz = t18.yyy * t6.xyz;
					    t4.xy = t6.xz * vec2(7.0, 7.0);
					    t16 = t10_16 * t2.y;
					    t8 = t2.x * t10_8 + t16;
					    t0.x = t2.z * t10_0 + t8;
					    t7.w = t5.y;
					    t2 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t7.wywz;
					    t5.yw = t7.yz;
					    vec3 txVec4 = vec3(t2.xy,t1.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec4, 0.0);
					    vec3 txVec5 = vec3(t2.zw,t1.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec5, 0.0);
					    t0.x = t4.x * t10_8 + t0.x;
					    t2 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t5.xyzy;
					    t5 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t5.xwzw;
					    vec3 txVec6 = vec3(t2.xy,t1.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec6, 0.0);
					    vec3 txVec7 = vec3(t2.zw,t1.z);
					    t10_1 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec7, 0.0);
					    t0.x = t10_8 * 49.0 + t0.x;
					    t0.x = t4.y * t10_1 + t0.x;
					    t0.x = t3.x * t10_16 + t0.x;
					    vec3 txVec8 = vec3(t5.xy,t1.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec8, 0.0);
					    vec3 txVec9 = vec3(t5.zw,t1.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec9, 0.0);
					    t0.x = t3.y * t10_8 + t0.x;
					    t0.x = t3.z * t10_16 + t0.x;
					    t0.x = t0.x * 0.0069444445;
					    t16_8 = (-_LightShadowData.x) + 1.0;
					    t0.x = t0.x * t16_8 + _LightShadowData.x;
					    t0 = vec4(t24) + t0.xxxx;
					    SV_Target0 = t0;
					    return;
					}
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_SINGLE_CASCADE" "SHADOWS_NONATIVE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp vec4 unity_ShadowFadeCenterAndType;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform highp sampler2D _ShadowMapTexture;
					uniform highp vec4 _ShadowMapTexture_TexelSize;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 tmpvar_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec4 tmpvar_4;
					  tmpvar_4.w = 1.0;
					  tmpvar_4.xyz = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5 = (_CameraToWorld * tmpvar_4);
					  highp vec4 tmpvar_6;
					  tmpvar_6.w = 0.0;
					  tmpvar_6.xyz = (unity_World2Shadow[0] * tmpvar_5).xyz;
					  mediump float shadow_7;
					  shadow_7 = 0.0;
					  highp vec2 tmpvar_8;
					  tmpvar_8 = _ShadowMapTexture_TexelSize.xy;
					  highp vec3 tmpvar_9;
					  tmpvar_9.xy = (tmpvar_6.xy - _ShadowMapTexture_TexelSize.xy);
					  tmpvar_9.z = tmpvar_6.z;
					  highp vec4 tmpvar_10;
					  tmpvar_10 = texture2D (_ShadowMapTexture, tmpvar_9.xy);
					  mediump float tmpvar_11;
					  if ((tmpvar_10.x < tmpvar_6.z)) {
					    tmpvar_11 = 0.0;
					  } else {
					    tmpvar_11 = 1.0;
					  };
					  shadow_7 = tmpvar_11;
					  highp vec2 tmpvar_12;
					  tmpvar_12.x = 0.0;
					  tmpvar_12.y = -(_ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_13;
					  tmpvar_13.xy = (tmpvar_6.xy + tmpvar_12);
					  tmpvar_13.z = tmpvar_6.z;
					  highp vec4 tmpvar_14;
					  tmpvar_14 = texture2D (_ShadowMapTexture, tmpvar_13.xy);
					  highp float tmpvar_15;
					  if ((tmpvar_14.x < tmpvar_6.z)) {
					    tmpvar_15 = 0.0;
					  } else {
					    tmpvar_15 = 1.0;
					  };
					  shadow_7 = (tmpvar_11 + tmpvar_15);
					  highp vec2 tmpvar_16;
					  tmpvar_16.x = tmpvar_8.x;
					  tmpvar_16.y = -(_ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_17;
					  tmpvar_17.xy = (tmpvar_6.xy + tmpvar_16);
					  tmpvar_17.z = tmpvar_6.z;
					  highp vec4 tmpvar_18;
					  tmpvar_18 = texture2D (_ShadowMapTexture, tmpvar_17.xy);
					  highp float tmpvar_19;
					  if ((tmpvar_18.x < tmpvar_6.z)) {
					    tmpvar_19 = 0.0;
					  } else {
					    tmpvar_19 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_19);
					  highp vec2 tmpvar_20;
					  tmpvar_20.y = 0.0;
					  tmpvar_20.x = -(_ShadowMapTexture_TexelSize.x);
					  highp vec3 tmpvar_21;
					  tmpvar_21.xy = (tmpvar_6.xy + tmpvar_20);
					  tmpvar_21.z = tmpvar_6.z;
					  highp vec4 tmpvar_22;
					  tmpvar_22 = texture2D (_ShadowMapTexture, tmpvar_21.xy);
					  highp float tmpvar_23;
					  if ((tmpvar_22.x < tmpvar_6.z)) {
					    tmpvar_23 = 0.0;
					  } else {
					    tmpvar_23 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_23);
					  highp vec4 tmpvar_24;
					  tmpvar_24 = texture2D (_ShadowMapTexture, tmpvar_6.xy);
					  highp float tmpvar_25;
					  if ((tmpvar_24.x < tmpvar_6.z)) {
					    tmpvar_25 = 0.0;
					  } else {
					    tmpvar_25 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_25);
					  highp vec2 tmpvar_26;
					  tmpvar_26.y = 0.0;
					  tmpvar_26.x = tmpvar_8.x;
					  highp vec3 tmpvar_27;
					  tmpvar_27.xy = (tmpvar_6.xy + tmpvar_26);
					  tmpvar_27.z = tmpvar_6.z;
					  highp vec4 tmpvar_28;
					  tmpvar_28 = texture2D (_ShadowMapTexture, tmpvar_27.xy);
					  highp float tmpvar_29;
					  if ((tmpvar_28.x < tmpvar_6.z)) {
					    tmpvar_29 = 0.0;
					  } else {
					    tmpvar_29 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_29);
					  highp vec2 tmpvar_30;
					  tmpvar_30.x = -(_ShadowMapTexture_TexelSize.x);
					  tmpvar_30.y = tmpvar_8.y;
					  highp vec3 tmpvar_31;
					  tmpvar_31.xy = (tmpvar_6.xy + tmpvar_30);
					  tmpvar_31.z = tmpvar_6.z;
					  highp vec4 tmpvar_32;
					  tmpvar_32 = texture2D (_ShadowMapTexture, tmpvar_31.xy);
					  highp float tmpvar_33;
					  if ((tmpvar_32.x < tmpvar_6.z)) {
					    tmpvar_33 = 0.0;
					  } else {
					    tmpvar_33 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_33);
					  highp vec2 tmpvar_34;
					  tmpvar_34.x = 0.0;
					  tmpvar_34.y = tmpvar_8.y;
					  highp vec3 tmpvar_35;
					  tmpvar_35.xy = (tmpvar_6.xy + tmpvar_34);
					  tmpvar_35.z = tmpvar_6.z;
					  highp vec4 tmpvar_36;
					  tmpvar_36 = texture2D (_ShadowMapTexture, tmpvar_35.xy);
					  highp float tmpvar_37;
					  if ((tmpvar_36.x < tmpvar_6.z)) {
					    tmpvar_37 = 0.0;
					  } else {
					    tmpvar_37 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_37);
					  highp vec3 tmpvar_38;
					  tmpvar_38.xy = (tmpvar_6.xy + _ShadowMapTexture_TexelSize.xy);
					  tmpvar_38.z = tmpvar_6.z;
					  highp vec4 tmpvar_39;
					  tmpvar_39 = texture2D (_ShadowMapTexture, tmpvar_38.xy);
					  highp float tmpvar_40;
					  if ((tmpvar_39.x < tmpvar_6.z)) {
					    tmpvar_40 = 0.0;
					  } else {
					    tmpvar_40 = 1.0;
					  };
					  shadow_7 = (shadow_7 + tmpvar_40);
					  shadow_7 = (shadow_7 / 9.0);
					  mediump float tmpvar_41;
					  tmpvar_41 = mix (_LightShadowData.x, 1.0, shadow_7);
					  shadow_7 = tmpvar_41;
					  highp float tmpvar_42;
					  highp vec3 tmpvar_43;
					  tmpvar_43 = (tmpvar_5.xyz - unity_ShadowFadeCenterAndType.xyz);
					  mediump float tmpvar_44;
					  highp float tmpvar_45;
					  tmpvar_45 = clamp (((
					    sqrt(dot (tmpvar_43, tmpvar_43))
					   * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  tmpvar_44 = tmpvar_45;
					  tmpvar_42 = tmpvar_44;
					  shadow_2 = (tmpvar_41 + tmpvar_42);
					  mediump vec4 tmpvar_46;
					  tmpvar_46 = vec4(shadow_2);
					  tmpvar_1 = tmpvar_46;
					  gl_FragData[0] = tmpvar_1;
					}
					
					
					#endif
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					#extension GL_EXT_shadow_samplers : enable
					attribute vec4 _glesVertex;
					attribute vec3 _glesNormal;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp vec4 _ProjectionParams;
					uniform highp mat4 unity_CameraInvProjection;
					uniform highp mat4 glstate_matrix_mvp;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  highp vec3 orthoPosFar_1;
					  highp vec3 orthoPosNear_2;
					  highp vec4 clipPos_3;
					  highp vec4 tmpvar_4;
					  tmpvar_4 = (glstate_matrix_mvp * _glesVertex);
					  clipPos_3.xzw = tmpvar_4.xzw;
					  clipPos_3.y = (tmpvar_4.y * _ProjectionParams.x);
					  highp vec4 tmpvar_5;
					  tmpvar_5.zw = vec2(-1.0, 1.0);
					  tmpvar_5.xy = clipPos_3.xy;
					  highp vec3 tmpvar_6;
					  tmpvar_6 = (unity_CameraInvProjection * tmpvar_5).xyz;
					  orthoPosNear_2.xy = tmpvar_6.xy;
					  highp vec4 tmpvar_7;
					  tmpvar_7.zw = vec2(1.0, 1.0);
					  tmpvar_7.xy = clipPos_3.xy;
					  highp vec3 tmpvar_8;
					  tmpvar_8 = (unity_CameraInvProjection * tmpvar_7).xyz;
					  orthoPosFar_1.xy = tmpvar_8.xy;
					  orthoPosNear_2.z = -(tmpvar_6.z);
					  orthoPosFar_1.z = -(tmpvar_8.z);
					  xlv_TEXCOORD0 = _glesMultiTexCoord0.xy;
					  xlv_TEXCOORD1 = _glesNormal;
					  xlv_TEXCOORD2 = orthoPosNear_2;
					  xlv_TEXCOORD3 = orthoPosFar_1;
					  gl_Position = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					#extension GL_EXT_shadow_samplers : enable
					uniform highp vec4 _ZBufferParams;
					uniform highp vec4 unity_OrthoParams;
					uniform highp mat4 unity_World2Shadow[4];
					uniform mediump vec4 _LightShadowData;
					uniform highp vec4 unity_ShadowFadeCenterAndType;
					uniform highp sampler2D _CameraDepthTexture;
					uniform highp mat4 _CameraToWorld;
					uniform lowp sampler2DShadow _ShadowMapTexture;
					uniform highp vec4 _ShadowMapTexture_TexelSize;
					varying highp vec2 xlv_TEXCOORD0;
					varying highp vec3 xlv_TEXCOORD1;
					varying highp vec3 xlv_TEXCOORD2;
					varying highp vec3 xlv_TEXCOORD3;
					void main ()
					{
					  lowp vec4 tmpvar_1;
					  mediump float shadow_2;
					  highp vec4 tmpvar_3;
					  tmpvar_3 = texture2D (_CameraDepthTexture, xlv_TEXCOORD0);
					  highp vec4 tmpvar_4;
					  tmpvar_4.w = 1.0;
					  tmpvar_4.xyz = mix ((xlv_TEXCOORD1 * mix (
					    (1.0/(((_ZBufferParams.x * tmpvar_3.x) + _ZBufferParams.y)))
					  , tmpvar_3.x, unity_OrthoParams.w)), mix (xlv_TEXCOORD2, xlv_TEXCOORD3, tmpvar_3.xxx), unity_OrthoParams.www);
					  highp vec4 tmpvar_5;
					  tmpvar_5 = (_CameraToWorld * tmpvar_4);
					  highp vec4 tmpvar_6;
					  tmpvar_6.w = 0.0;
					  tmpvar_6.xyz = (unity_World2Shadow[0] * tmpvar_5).xyz;
					  mediump vec3 accum_7;
					  mediump float sum_8;
					  mediump float shadow_9;
					  highp vec3 v_10;
					  highp vec3 u_11;
					  highp vec2 tmpvar_12;
					  tmpvar_12 = ((tmpvar_6.xy * _ShadowMapTexture_TexelSize.zw) + vec2(0.5, 0.5));
					  highp vec2 tmpvar_13;
					  tmpvar_13 = ((floor(tmpvar_12) - vec2(0.5, 0.5)) * _ShadowMapTexture_TexelSize.xy);
					  highp vec2 tmpvar_14;
					  tmpvar_14 = fract(tmpvar_12);
					  highp vec3 tmpvar_15;
					  tmpvar_15.y = 7.0;
					  tmpvar_15.x = (4.0 - (3.0 * tmpvar_14.x));
					  tmpvar_15.z = (1.0 + (3.0 * tmpvar_14.x));
					  highp vec3 tmpvar_16;
					  tmpvar_16.x = (((3.0 - 
					    (2.0 * tmpvar_14.x)
					  ) / tmpvar_15.x) - 2.0);
					  tmpvar_16.y = ((3.0 + tmpvar_14.x) / 7.0);
					  tmpvar_16.z = ((tmpvar_14.x / tmpvar_15.z) + 2.0);
					  u_11 = (tmpvar_16 * _ShadowMapTexture_TexelSize.x);
					  highp vec3 tmpvar_17;
					  tmpvar_17.y = 7.0;
					  tmpvar_17.x = (4.0 - (3.0 * tmpvar_14.y));
					  tmpvar_17.z = (1.0 + (3.0 * tmpvar_14.y));
					  highp vec3 tmpvar_18;
					  tmpvar_18.x = (((3.0 - 
					    (2.0 * tmpvar_14.y)
					  ) / tmpvar_17.x) - 2.0);
					  tmpvar_18.y = ((3.0 + tmpvar_14.y) / 7.0);
					  tmpvar_18.z = ((tmpvar_14.y / tmpvar_17.z) + 2.0);
					  v_10 = (tmpvar_18 * _ShadowMapTexture_TexelSize.y);
					  highp vec3 tmpvar_19;
					  tmpvar_19 = (tmpvar_15 * tmpvar_17.x);
					  accum_7 = tmpvar_19;
					  highp vec2 tmpvar_20;
					  tmpvar_20.x = u_11.x;
					  tmpvar_20.y = v_10.x;
					  highp float depth_21;
					  depth_21 = tmpvar_6.z;
					  highp vec3 uv_22;
					  highp vec3 tmpvar_23;
					  tmpvar_23.xy = (tmpvar_13 + tmpvar_20);
					  tmpvar_23.z = depth_21;
					  uv_22.xy = tmpvar_23.xy;
					  uv_22.z = depth_21;
					  lowp float tmpvar_24;
					  tmpvar_24 = shadow2DEXT (_ShadowMapTexture, uv_22);
					  sum_8 = (accum_7.x * tmpvar_24);
					  highp vec2 tmpvar_25;
					  tmpvar_25.x = u_11.y;
					  tmpvar_25.y = v_10.x;
					  highp float depth_26;
					  depth_26 = tmpvar_6.z;
					  highp vec3 uv_27;
					  highp vec3 tmpvar_28;
					  tmpvar_28.xy = (tmpvar_13 + tmpvar_25);
					  tmpvar_28.z = depth_26;
					  uv_27.xy = tmpvar_28.xy;
					  uv_27.z = depth_26;
					  lowp float tmpvar_29;
					  tmpvar_29 = shadow2DEXT (_ShadowMapTexture, uv_27);
					  sum_8 = (sum_8 + (accum_7.y * tmpvar_29));
					  highp vec2 tmpvar_30;
					  tmpvar_30.x = u_11.z;
					  tmpvar_30.y = v_10.x;
					  highp float depth_31;
					  depth_31 = tmpvar_6.z;
					  highp vec3 uv_32;
					  highp vec3 tmpvar_33;
					  tmpvar_33.xy = (tmpvar_13 + tmpvar_30);
					  tmpvar_33.z = depth_31;
					  uv_32.xy = tmpvar_33.xy;
					  uv_32.z = depth_31;
					  lowp float tmpvar_34;
					  tmpvar_34 = shadow2DEXT (_ShadowMapTexture, uv_32);
					  sum_8 = (sum_8 + (accum_7.z * tmpvar_34));
					  accum_7 = (tmpvar_15 * 7.0);
					  highp vec2 tmpvar_35;
					  tmpvar_35.x = u_11.x;
					  tmpvar_35.y = v_10.y;
					  highp float depth_36;
					  depth_36 = tmpvar_6.z;
					  highp vec3 uv_37;
					  highp vec3 tmpvar_38;
					  tmpvar_38.xy = (tmpvar_13 + tmpvar_35);
					  tmpvar_38.z = depth_36;
					  uv_37.xy = tmpvar_38.xy;
					  uv_37.z = depth_36;
					  lowp float tmpvar_39;
					  tmpvar_39 = shadow2DEXT (_ShadowMapTexture, uv_37);
					  sum_8 = (sum_8 + (accum_7.x * tmpvar_39));
					  highp vec2 tmpvar_40;
					  tmpvar_40.x = u_11.y;
					  tmpvar_40.y = v_10.y;
					  highp float depth_41;
					  depth_41 = tmpvar_6.z;
					  highp vec3 uv_42;
					  highp vec3 tmpvar_43;
					  tmpvar_43.xy = (tmpvar_13 + tmpvar_40);
					  tmpvar_43.z = depth_41;
					  uv_42.xy = tmpvar_43.xy;
					  uv_42.z = depth_41;
					  lowp float tmpvar_44;
					  tmpvar_44 = shadow2DEXT (_ShadowMapTexture, uv_42);
					  sum_8 = (sum_8 + (accum_7.y * tmpvar_44));
					  highp vec2 tmpvar_45;
					  tmpvar_45.x = u_11.z;
					  tmpvar_45.y = v_10.y;
					  highp float depth_46;
					  depth_46 = tmpvar_6.z;
					  highp vec3 uv_47;
					  highp vec3 tmpvar_48;
					  tmpvar_48.xy = (tmpvar_13 + tmpvar_45);
					  tmpvar_48.z = depth_46;
					  uv_47.xy = tmpvar_48.xy;
					  uv_47.z = depth_46;
					  lowp float tmpvar_49;
					  tmpvar_49 = shadow2DEXT (_ShadowMapTexture, uv_47);
					  sum_8 = (sum_8 + (accum_7.z * tmpvar_49));
					  accum_7 = (tmpvar_15 * tmpvar_17.z);
					  highp vec2 tmpvar_50;
					  tmpvar_50.x = u_11.x;
					  tmpvar_50.y = v_10.z;
					  highp float depth_51;
					  depth_51 = tmpvar_6.z;
					  highp vec3 uv_52;
					  highp vec3 tmpvar_53;
					  tmpvar_53.xy = (tmpvar_13 + tmpvar_50);
					  tmpvar_53.z = depth_51;
					  uv_52.xy = tmpvar_53.xy;
					  uv_52.z = depth_51;
					  lowp float tmpvar_54;
					  tmpvar_54 = shadow2DEXT (_ShadowMapTexture, uv_52);
					  sum_8 = (sum_8 + (accum_7.x * tmpvar_54));
					  highp vec2 tmpvar_55;
					  tmpvar_55.x = u_11.y;
					  tmpvar_55.y = v_10.z;
					  highp float depth_56;
					  depth_56 = tmpvar_6.z;
					  highp vec3 uv_57;
					  highp vec3 tmpvar_58;
					  tmpvar_58.xy = (tmpvar_13 + tmpvar_55);
					  tmpvar_58.z = depth_56;
					  uv_57.xy = tmpvar_58.xy;
					  uv_57.z = depth_56;
					  lowp float tmpvar_59;
					  tmpvar_59 = shadow2DEXT (_ShadowMapTexture, uv_57);
					  sum_8 = (sum_8 + (accum_7.y * tmpvar_59));
					  highp vec2 tmpvar_60;
					  tmpvar_60.x = u_11.z;
					  tmpvar_60.y = v_10.z;
					  highp float depth_61;
					  depth_61 = tmpvar_6.z;
					  highp vec3 uv_62;
					  highp vec3 tmpvar_63;
					  tmpvar_63.xy = (tmpvar_13 + tmpvar_60);
					  tmpvar_63.z = depth_61;
					  uv_62.xy = tmpvar_63.xy;
					  uv_62.z = depth_61;
					  lowp float tmpvar_64;
					  tmpvar_64 = shadow2DEXT (_ShadowMapTexture, uv_62);
					  sum_8 = (sum_8 + (accum_7.z * tmpvar_64));
					  shadow_9 = (sum_8 / 144.0);
					  mediump float tmpvar_65;
					  tmpvar_65 = mix (_LightShadowData.x, 1.0, shadow_9);
					  shadow_9 = tmpvar_65;
					  highp float tmpvar_66;
					  highp vec3 tmpvar_67;
					  tmpvar_67 = (tmpvar_5.xyz - unity_ShadowFadeCenterAndType.xyz);
					  mediump float tmpvar_68;
					  highp float tmpvar_69;
					  tmpvar_69 = clamp (((
					    sqrt(dot (tmpvar_67, tmpvar_67))
					   * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
					  tmpvar_68 = tmpvar_69;
					  tmpvar_66 = tmpvar_68;
					  shadow_2 = (tmpvar_65 + tmpvar_66);
					  mediump vec4 tmpvar_70;
					  tmpvar_70 = vec4(shadow_2);
					  tmpvar_1 = tmpvar_70;
					  gl_FragData[0] = tmpvar_1;
					}
					
					
					#endif
}
SubProgram "gles3 " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
					//ShaderGLESExporter
					#ifdef VERTEX
					#version 300 es
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					in highp vec4 in_POSITION0;
					in highp vec2 in_TEXCOORD0;
					in highp vec3 in_NORMAL0;
					out highp vec2 vs_TEXCOORD0;
					out highp vec3 vs_TEXCOORD1;
					out highp vec3 vs_TEXCOORD2;
					out highp vec3 vs_TEXCOORD3;
					vec4 t0;
					vec4 t1;
					void main()
					{
					    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
					    vs_TEXCOORD1.xyz = in_NORMAL0.xyz;
					    t0 = in_POSITION0.yyyy * glstate_matrix_mvp[1];
					    t0 = glstate_matrix_mvp[0] * in_POSITION0.xxxx + t0;
					    t0 = glstate_matrix_mvp[2] * in_POSITION0.zzzz + t0;
					    t0 = glstate_matrix_mvp[3] * in_POSITION0.wwww + t0;
					    t1.x = t0.y * _ProjectionParams.x;
					    t1.xyz = t1.xxx * unity_CameraInvProjection[1].xyz;
					    t1.xyz = unity_CameraInvProjection[0].xyz * t0.xxx + t1.xyz;
					    gl_Position = t0;
					    t0.xyz = t1.xyz + (-unity_CameraInvProjection[2].xyz);
					    t1.xyz = t1.xyz + unity_CameraInvProjection[2].xyz;
					    t1.xyz = t1.xyz + unity_CameraInvProjection[3].xyz;
					    t0.xyz = t0.xyz + unity_CameraInvProjection[3].xyz;
					    t0.w = (-t0.z);
					    vs_TEXCOORD2.xyz = t0.xyw;
					    t1.w = (-t1.z);
					    vs_TEXCOORD3.xyz = t1.xyw;
					    return;
					}
					#endif
					#ifdef FRAGMENT
					#version 300 es
					precision highp float;
					precision highp int;
					uniform 	vec4 _Time;
					uniform 	vec4 _SinTime;
					uniform 	vec4 _CosTime;
					uniform 	vec4 unity_DeltaTime;
					uniform 	vec3 _WorldSpaceCameraPos;
					uniform 	vec4 _ProjectionParams;
					uniform 	vec4 _ScreenParams;
					uniform 	vec4 _ZBufferParams;
					uniform 	vec4 unity_OrthoParams;
					uniform 	vec4 unity_CameraWorldClipPlanes[6];
					uniform 	mat4x4 unity_CameraProjection;
					uniform 	mat4x4 unity_CameraInvProjection;
					uniform 	vec4 _WorldSpaceLightPos0;
					uniform 	vec4 _LightPositionRange;
					uniform 	vec4 unity_4LightPosX0;
					uniform 	vec4 unity_4LightPosY0;
					uniform 	vec4 unity_4LightPosZ0;
					uniform 	mediump vec4 unity_4LightAtten0;
					uniform 	mediump vec4 unity_LightColor[8];
					uniform 	vec4 unity_LightPosition[8];
					uniform 	mediump vec4 unity_LightAtten[8];
					uniform 	vec4 unity_SpotDirection[8];
					uniform 	mediump vec4 unity_SHAr;
					uniform 	mediump vec4 unity_SHAg;
					uniform 	mediump vec4 unity_SHAb;
					uniform 	mediump vec4 unity_SHBr;
					uniform 	mediump vec4 unity_SHBg;
					uniform 	mediump vec4 unity_SHBb;
					uniform 	mediump vec4 unity_SHC;
					uniform 	mediump vec3 unity_LightColor0;
					uniform 	mediump vec3 unity_LightColor1;
					uniform 	mediump vec3 unity_LightColor2;
					uniform 	mediump vec3 unity_LightColor3;
					uniform 	vec4 unity_ShadowSplitSpheres[4];
					uniform 	vec4 unity_ShadowSplitSqRadii;
					uniform 	vec4 unity_LightShadowBias;
					uniform 	vec4 _LightSplitsNear;
					uniform 	vec4 _LightSplitsFar;
					uniform 	mat4x4 unity_World2Shadow[4];
					uniform 	mediump vec4 _LightShadowData;
					uniform 	vec4 unity_ShadowFadeCenterAndType;
					uniform 	mat4x4 glstate_matrix_mvp;
					uniform 	mat4x4 glstate_matrix_modelview0;
					uniform 	mat4x4 glstate_matrix_invtrans_modelview0;
					uniform 	mat4x4 _Object2World;
					uniform 	mat4x4 _World2Object;
					uniform 	vec4 unity_LODFade;
					uniform 	vec4 unity_WorldTransformParams;
					uniform 	mat4x4 glstate_matrix_transpose_modelview0;
					uniform 	mat4x4 glstate_matrix_projection;
					uniform 	lowp vec4 glstate_lightmodel_ambient;
					uniform 	mat4x4 unity_MatrixV;
					uniform 	mat4x4 unity_MatrixVP;
					uniform 	lowp vec4 unity_AmbientSky;
					uniform 	lowp vec4 unity_AmbientEquator;
					uniform 	lowp vec4 unity_AmbientGround;
					uniform 	lowp vec4 unity_FogColor;
					uniform 	vec4 unity_FogParams;
					uniform 	vec4 unity_LightmapST;
					uniform 	vec4 unity_DynamicLightmapST;
					uniform 	vec4 unity_SpecCube0_BoxMax;
					uniform 	vec4 unity_SpecCube0_BoxMin;
					uniform 	vec4 unity_SpecCube0_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube0_HDR;
					uniform 	vec4 unity_SpecCube1_BoxMax;
					uniform 	vec4 unity_SpecCube1_BoxMin;
					uniform 	vec4 unity_SpecCube1_ProbePosition;
					uniform 	mediump vec4 unity_SpecCube1_HDR;
					uniform 	lowp vec4 unity_ColorSpaceGrey;
					uniform 	lowp vec4 unity_ColorSpaceDouble;
					uniform 	mediump vec4 unity_ColorSpaceDielectricSpec;
					uniform 	mediump vec4 unity_ColorSpaceLuminance;
					uniform 	mediump vec4 unity_Lightmap_HDR;
					uniform 	mediump vec4 unity_DynamicLightmap_HDR;
					uniform 	vec4 unity_ShadowCascadeScales;
					uniform 	mat4x4 _CameraToWorld;
					uniform 	vec4 _ShadowMapTexture_TexelSize;
					uniform highp sampler2D _CameraDepthTexture;
					uniform lowp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
					uniform lowp sampler2D _ShadowMapTexture;
					in highp vec2 vs_TEXCOORD0;
					in highp vec3 vs_TEXCOORD1;
					in highp vec3 vs_TEXCOORD2;
					in highp vec3 vs_TEXCOORD3;
					layout(location = 0) out lowp vec4 SV_Target0;
					vec4 t0;
					lowp float t10_0;
					vec4 t1;
					lowp float t10_1;
					vec4 t2;
					vec4 t3;
					vec4 t4;
					vec4 t5;
					vec3 t6;
					vec4 t7;
					float t8;
					mediump float t16_8;
					lowp float t10_8;
					vec3 t9;
					float t16;
					lowp float t10_16;
					vec2 t17;
					float t24;
					void main()
					{
					    t0.xz = _ShadowMapTexture_TexelSize.yy;
					    t0.y = 0.142857149;
					    t24 = texture(_CameraDepthTexture, vs_TEXCOORD0.xy).x;
					    t1.x = _ZBufferParams.x * t24 + _ZBufferParams.y;
					    t1.x = float(1.0) / t1.x;
					    t9.x = t24 + (-t1.x);
					    t1.x = unity_OrthoParams.w * t9.x + t1.x;
					    t9.xyz = (-vs_TEXCOORD2.xyz) + vs_TEXCOORD3.xyz;
					    t9.xyz = vec3(t24) * t9.xyz + vs_TEXCOORD2.xyz;
					    t9.xyz = (-vs_TEXCOORD1.xyz) * t1.xxx + t9.xyz;
					    t2.xyz = t1.xxx * vs_TEXCOORD1.xyz;
					    t1.xyz = unity_OrthoParams.www * t9.xyz + t2.xyz;
					    t2 = t1.yyyy * _CameraToWorld[1];
					    t2 = _CameraToWorld[0] * t1.xxxx + t2;
					    t1 = _CameraToWorld[2] * t1.zzzz + t2;
					    t1 = t1 + _CameraToWorld[3];
					    t2.xyz = t1.yyy * unity_World2Shadow[0][1].xyz;
					    t2.xyz = unity_World2Shadow[0][0].xyz * t1.xxx + t2.xyz;
					    t2.xyz = unity_World2Shadow[0][2].xyz * t1.zzz + t2.xyz;
					    t2.xyz = unity_World2Shadow[0][3].xyz * t1.www + t2.xyz;
					    t1.xyz = t1.xyz + (-unity_ShadowFadeCenterAndType.xyz);
					    t24 = dot(t1.xyz, t1.xyz);
					    t24 = sqrt(t24);
					    t24 = t24 * _LightShadowData.z + _LightShadowData.w;
					    t24 = clamp(t24, 0.0, 1.0);
					    t1.xy = t2.xy * _ShadowMapTexture_TexelSize.zw + vec2(0.5, 0.5);
					    t17.xy = fract(t1.xy);
					    t1.xy = floor(t1.xy);
					    t1.xy = t1.xy + vec2(-0.5, -0.5);
					    t2.xy = (-t17.xy) * vec2(2.0, 2.0) + vec2(3.0, 3.0);
					    t3.xy = (-t17.xy) * vec2(3.0, 3.0) + vec2(4.0, 4.0);
					    t2.xy = t2.xy / t3.xy;
					    t4.xy = t2.xy + vec2(-2.0, -2.0);
					    t5.z = t4.y;
					    t2.xy = t17.xy * vec2(3.0, 3.0) + vec2(1.0, 1.0);
					    t2.xw = t17.xy / t2.xy;
					    t5.xw = t2.xw + vec2(2.0, 2.0);
					    t4.w = t5.x;
					    t2.xw = t17.xy + vec2(3.0, 3.0);
					    t17.x = t17.x * 3.0;
					    t6.xz = t17.xx * vec2(-1.0, 1.0) + vec2(4.0, 1.0);
					    t5.xy = t2.xw * _ShadowMapTexture_TexelSize.xy;
					    t7.xyz = vec3(t0.x * t5.z, t0.y * t5.y, t0.z * t5.w);
					    t4.z = t5.x;
					    t5.w = t7.x;
					    t0.xz = _ShadowMapTexture_TexelSize.xx;
					    t0.y = 0.142857149;
					    t5.xyz = t0.yxz * t4.zxw;
					    t4 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t5.ywxw;
					    t0.xy = t1.xy * _ShadowMapTexture_TexelSize.xy + t5.zw;
					    vec3 txVec20 = vec3(t0.xy,t2.z);
					    t10_0 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec20, 0.0);
					    vec3 txVec21 = vec3(t4.xy,t2.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec21, 0.0);
					    vec3 txVec22 = vec3(t4.zw,t2.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec22, 0.0);
					    t6.y = 7.0;
					    t3.xyz = t3.yyy * t6.xyz;
					    t2.xyw = t2.yyy * t6.xyz;
					    t17.xy = t6.xz * vec2(7.0, 7.0);
					    t16 = t10_16 * t3.y;
					    t8 = t3.x * t10_8 + t16;
					    t0.x = t3.z * t10_0 + t8;
					    t7.w = t5.y;
					    t3 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t7.wywz;
					    t5.yw = t7.yz;
					    vec3 txVec23 = vec3(t3.xy,t2.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec23, 0.0);
					    vec3 txVec24 = vec3(t3.zw,t2.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec24, 0.0);
					    t0.x = t17.x * t10_8 + t0.x;
					    t3 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t5.xyzy;
					    t4 = t1.xyxy * _ShadowMapTexture_TexelSize.xyxy + t5.xwzw;
					    vec3 txVec25 = vec3(t3.xy,t2.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec25, 0.0);
					    vec3 txVec26 = vec3(t3.zw,t2.z);
					    t10_1 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec26, 0.0);
					    t0.x = t10_8 * 49.0 + t0.x;
					    t0.x = t17.y * t10_1 + t0.x;
					    t0.x = t2.x * t10_16 + t0.x;
					    vec3 txVec27 = vec3(t4.xy,t2.z);
					    t10_8 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec27, 0.0);
					    vec3 txVec28 = vec3(t4.zw,t2.z);
					    t10_16 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec28, 0.0);
					    t0.x = t2.y * t10_8 + t0.x;
					    t0.x = t2.w * t10_16 + t0.x;
					    t0.x = t0.x * 0.0069444445;
					    t16_8 = (-_LightShadowData.x) + 1.0;
					    t0.x = t0.x * t16_8 + _LightShadowData.x;
					    t0 = vec4(t24) + t0.xxxx;
					    SV_Target0 = t0;
					    return;
					}
					#endif
}
}
Program "fp" {
SubProgram "gles " {
Keywords { "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_NATIVE" }
					
}
SubProgram "gles3 " {
Keywords { "SHADOWS_NATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" }
					
}
SubProgram "gles3 " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SINGLE_CASCADE" "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
}
SubProgram "gles3 " {
Keywords { "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_SINGLE_CASCADE" "SHADOWS_NONATIVE" }
					
}
SubProgram "gles " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
}
SubProgram "gles3 " {
Keywords { "SHADOWS_SPLIT_SPHERES" "SHADOWS_NATIVE" "SHADOWS_SINGLE_CASCADE" }
					
}
}
 }
}
Fallback Off
}