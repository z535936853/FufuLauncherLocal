namespace FufuLauncher.Services.Background;

internal readonly record struct EdgeAntialiasProfile(float EdgeThreshold, float EdgeThresholdMin, float SubpixelQuality, int SearchSteps);
