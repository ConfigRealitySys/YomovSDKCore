// 定义常量
#define NUM_SAMPLES 3
#define LINE_WIDTH 0.1
#define TIME_SPEED 0.21
#define SMOOTHING 0.5

// 权重数组
static const float weights[NUM_SAMPLES] = {0.3, 0.4, 0.3};

// 采样函数
float SampleLineNoise(sampler2D tex, float uvX, float time) {
    float2 baseUV = float2(uvX, time * 0.1);

    // 采样点相对中心的偏移，间距间隔
    float offsetStep = SMOOTHING * 0.007;

    float noiseSum = 0.0;

    // 3次采样
    for (int i = 0; i < NUM_SAMPLES; i++) {
        float offset = (float(i) - 2.0) * offsetStep;

        // 采样纹理
        float sampleVal = tex2D(tex, baseUV + float2(offset, 0.0)).r;

        noiseSum += sampleVal * weights[i];
    }

    // 简单时间动态偏移
    float timeSmooth = sin(time * 0.5) * 0.02;

    return noiseSum + timeSmooth;
}

// 主函数
float3 mainImage(float2 uv, float iTime,sampler2D iChannel0,half strength = 1,half YOffset=0.4) {

    float noiseVal = SampleLineNoise(iChannel0, uv.x + 0.5, iTime * TIME_SPEED);
    float waveCenter = noiseVal * 0.3* strength; // 控制Wave强度

    float dist = abs((uv.y*2-1)+strength*0.1 - waveCenter);

    float intensity = 1.0 - smoothstep(0.0, LINE_WIDTH * 2.0, dist);

    return float3(1,1,1) * intensity;
}