Shader "Custom/Distorted/Unlit" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" { }
}
SubShader { 
 Pass {
  GpuProgramID 13459
Program "vp" {
SubProgram "gles " {

					//ShaderGLESExporter
					#version 100
					
					#ifdef VERTEX
					attribute vec4 _glesVertex;
					attribute vec4 _glesMultiTexCoord0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform lowp vec4 _SkyGradientTopColor;
					uniform lowp vec4 _SkyGradientBottomColor;
					uniform lowp vec4 _FogSilhouetteColor;
					uniform lowp float _SkyGradientOffset;
					uniform highp vec2 _Distort;
					uniform mediump vec4 _MainTex_ST;
					varying mediump vec2 xlv_TEXCOORD0;
					varying lowp vec4 xlv_TEXCOORD1;
					varying highp vec4 xlv_TEXCOORD2;
					void main ()
					{
					  lowp float screenPosY_1;
					  highp vec4 tmpvar_2;
					  mediump vec2 tmpvar_3;
					  lowp vec4 tmpvar_4;
					  highp vec4 tmpvar_5;
					  tmpvar_2 = (glstate_matrix_mvp * _glesVertex);
					  tmpvar_2.x = (tmpvar_2.x + ((tmpvar_2.z * tmpvar_2.z) * _Distort.x));
					  tmpvar_2.y = (tmpvar_2.y + ((tmpvar_2.z * tmpvar_2.z) * _Distort.y));
					  highp float tmpvar_6;
					  tmpvar_6 = (tmpvar_2.y / tmpvar_2.w);
					  screenPosY_1 = tmpvar_6;
					  tmpvar_4.xyz = mix (_SkyGradientBottomColor.xyz, _SkyGradientTopColor.xyz, vec3(clamp ((
					    (screenPosY_1 - _SkyGradientOffset)
					   / 
					    (1.0 - _SkyGradientOffset)
					  ), 0.0, 1.0)));
					  lowp float tmpvar_7;
					  highp float tmpvar_8;
					  tmpvar_8 = clamp (((1100.0 - tmpvar_2.w) / 300.0), 0.0, 1.0);
					  tmpvar_7 = tmpvar_8;
					  tmpvar_4.xyz = mix (tmpvar_4.xyz, _FogSilhouetteColor.xyz, vec3(tmpvar_7));
					  highp float tmpvar_9;
					  tmpvar_9 = clamp (((800.0 - tmpvar_2.w) / 500.0), 0.0, 1.0);
					  tmpvar_4.w = tmpvar_9;
					  tmpvar_3 = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  gl_Position = tmpvar_2;
					  xlv_TEXCOORD0 = tmpvar_3;
					  xlv_TEXCOORD1 = tmpvar_4;
					  xlv_TEXCOORD2 = tmpvar_5;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform sampler2D _MainTex;
					varying mediump vec2 xlv_TEXCOORD0;
					varying lowp vec4 xlv_TEXCOORD1;
					void main ()
					{
					  lowp vec4 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0);
					  c_1.w = tmpvar_2.w;
					  c_1.xyz = mix (xlv_TEXCOORD1.xyz, tmpvar_2.xyz, xlv_TEXCOORD1.www);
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
					attribute vec4 _glesMultiTexCoord0;
					uniform highp mat4 glstate_matrix_mvp;
					uniform lowp vec4 _FogSilhouetteColor;
					uniform highp vec2 _Distort;
					uniform mediump vec4 _MainTex_ST;
					varying mediump vec2 xlv_TEXCOORD0;
					varying lowp vec4 xlv_TEXCOORD1;
					varying highp vec4 xlv_TEXCOORD2;
					void main ()
					{
					  highp vec4 tmpvar_1;
					  mediump vec2 tmpvar_2;
					  lowp vec4 tmpvar_3;
					  highp vec4 tmpvar_4;
					  tmpvar_1 = (glstate_matrix_mvp * _glesVertex);
					  tmpvar_1.x = (tmpvar_1.x + ((tmpvar_1.z * tmpvar_1.z) * _Distort.x));
					  tmpvar_1.y = (tmpvar_1.y + ((tmpvar_1.z * tmpvar_1.z) * _Distort.y));
					  tmpvar_3.xyz = _FogSilhouetteColor.xyz;
					  highp float tmpvar_5;
					  tmpvar_5 = clamp (((800.0 - tmpvar_1.w) / 500.0), 0.0, 1.0);
					  tmpvar_3.w = tmpvar_5;
					  tmpvar_2 = ((_glesMultiTexCoord0.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
					  gl_Position = tmpvar_1;
					  xlv_TEXCOORD0 = tmpvar_2;
					  xlv_TEXCOORD1 = tmpvar_3;
					  xlv_TEXCOORD2 = tmpvar_4;
					}
					
					
					#endif
					#ifdef FRAGMENT
					uniform sampler2D _MainTex;
					varying mediump vec2 xlv_TEXCOORD0;
					varying lowp vec4 xlv_TEXCOORD1;
					void main ()
					{
					  lowp vec4 c_1;
					  lowp vec4 tmpvar_2;
					  tmpvar_2 = texture2D (_MainTex, xlv_TEXCOORD0);
					  c_1.w = tmpvar_2.w;
					  c_1.xyz = mix (xlv_TEXCOORD1.xyz, tmpvar_2.xyz, xlv_TEXCOORD1.www);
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