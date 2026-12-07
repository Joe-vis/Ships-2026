shader_type spatial;
render_mode unshaded;
uniform float progress : hint_range(0.0, 1.0, 0.01) = 1.0f;
uniform sampler2D color_range : source_color;

void vertex() {
    mat4 modified_model_view = VIEW_MATRIX * mat4(
        INV_VIEW_MATRIX[0],
        INV_VIEW_MATRIX[1],
        INV_VIEW_MATRIX[2],
        MODEL_MATRIX[3]
    );
    MODELVIEW_MATRIX = modified_model_view;
}
void fragment() {
	float alpha = step(UV.x, progress);
	ALPHA = alpha;
	ALBEDO = texture(color_range, vec2(clamp(progress, 0, 0.99f), UV.y)).rgb;
}
