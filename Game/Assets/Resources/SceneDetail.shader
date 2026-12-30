Shader "Hidden/ExtractOne/SceneDetail" {
 Properties { _MainTex ("Source", 2D) = "white" {} }
 SubShader { Cull Off ZWrite Off ZTest Always
 Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _MainTex_TexelSize;
 float _Strength;
 float4 cubic(float t) {
   float s=t*t;
   return float4(-.5*t+s-.5*s*t,1-2.5*s+1.5*s*t,.5*t+2*s-1.5*s*t,-.5*s+.5*s*t);
 }
 float4 frag(v2f_img i):SV_Target {
   float2 stepUV=abs(_MainTex_TexelSize.xy);
   float2 pos=i.uv*_MainTex_TexelSize.zw-.5;
   float2 st=frac(pos);
   float2 baseUV=(floor(pos)+.5)*stepUV;
   float4 wx=cubic(st.x),wy=cubic(st.y);
   float3 val=0,lo=1,hi=0;
   [unroll] for(int y=0;y<4;y++){
    [unroll] for(int x=0;x<4;x++){
     float3 c=tex2D(_MainTex,baseUV+float2(x-1,y-1)*stepUV).rgb;
     val+=c*wx[x]*wy[y];
     lo=min(lo,c);hi=max(hi,c);
    }
   }
   float2 d=stepUV*1.35;
   float3 blur=(tex2D(_MainTex,i.uv+d).rgb+tex2D(_MainTex,i.uv-d).rgb+
     tex2D(_MainTex,i.uv+float2(d.x,-d.y)).rgb+tex2D(_MainTex,i.uv+float2(-d.x,d.y)).rgb)*.25;
   float3 detail=clamp((val-blur)*_Strength,-.062,.062);
   return float4(clamp(val+detail,lo,hi),1);
 }
 ENDCG
 }
 }
}
