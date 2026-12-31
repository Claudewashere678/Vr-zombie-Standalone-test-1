using System;

// Values run 0 (fine) to 1 (critical). Time is in in-game hours.
[Serializable]
public class SurvivalNeeds
{
    public float hunger, thirst, fatigue, health = 1f;

    public void Tick(float hours)
    {
        hunger = Clamp(hunger + hours / 72f);
        thirst = Clamp(thirst + hours / 36f);
        fatigue = Clamp(fatigue + hours / 20f);
        if (hunger >= 1f) health = Clamp(health - hours / 48f);
        if (thirst >= 1f) health = Clamp(health - hours / 24f);
    }

    public void Eat(float amount) => hunger = Clamp(hunger - amount);
    public void Drink(float amount) => thirst = Clamp(thirst - amount);
    public void Sleep(float hours) => fatigue = Clamp(fatigue - hours / 8f);

    static float Clamp(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
}
