shader_type spatial;
instance uniform vec3 phase;
uniform float period = 64.0;
uniform vec3 dark : source_color = vec3(0.30,0.45,0.22);
uniform vec3 light_green : source_color = vec3(0.34,0.49,0.26);
varying vec3 ground;
varying vec3 weights;

float hash(vec2 p, float repeat_count) {
    vec3 q = fract(mod(p.xyx, repeat_count) * vec3(0.1031,0.11369,0.13787));
    q += dot(q, q.yzx + 19.19);
    return fract((q.x+q.y)*q.z);
}
float field(vec2 p,float count) {
    vec2 q = p * count / period;
    vec2 a = floor(q);
    vec2 t = smoothstep(vec2(0.0),vec2(1.0),fract(q));
    return mix(mix(hash(a,count),hash(a+vec2(1,0),count),t.x),
               mix(hash(a+vec2(0,1),count),hash(a+vec2(1),count),t.x),t.y);
}
float grass(vec2 p) {
    return 0.48*field(p,8.0)+0.32*field(p,64.0)+0.2*field(p,512.0);
}
void vertex(){
    ground = VERTEX + phase;
    weights = pow(abs(NORMAL),vec3(4.0));
}
void fragment(){
    vec3 w = weights / max(dot(weights,vec3(1.0)),0.001);
    float g = dot(w,vec3(grass(ground.yz),grass(ground.xz),grass(ground.xy)));
    ALBEDO = mix(dark,light_green,g);
    ROUGHNESS = 1.0;
}
