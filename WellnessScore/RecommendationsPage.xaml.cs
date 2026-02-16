using System;

namespace WellnessScore;

public partial class RecommendationsPage : ContentPage
{
    public RecommendationsPage(string gender, string status)
    {
        InitializeComponent();

        // UI 요구사항: FEMALE / Stress: Fair
        GenderLabel.Text = (gender ?? "").ToUpper();
        StressLabel.Text = $"Stress: {status}";

        RecommendationLabel.Text = GetRecommendation(gender ?? "", status ?? "");
    }

    private static string GetRecommendation(string gender, string status)
    {
        bool isMale = gender.Equals("Male", StringComparison.OrdinalIgnoreCase);

        if (status == "Excellent")
            return isMale
                ? "Maintain routine; include resistance training 2–3×/week; ensure protein intake across meals."
                : "Keep strong habits; add yoga/pilates for recovery; prioritize calcium + vitamin D intake.";

        if (status == "Good")
            return isMale
                ? "Earlier bedtime for recovery; add 15 min light cardio/stretching; maintain hydration."
                : "Balanced breakfast; add 15 min walking; focus on iron-rich foods if feeling low.";

        if (status == "Fair")
            return isMale
                ? "Aim for +1 hour sleep; reduce caffeine after noon; schedule light mobility/easy walk."
                : "Improve sleep consistency; reduce evening screen time; add calming routines (meditation/journaling).";

        return isMale
            ? "Rest today; avoid strenuous workouts; hydrate and take 20–30 min gentle walk."
            : "Prioritize rest/self-care; short nap if possible; gentle yoga/stretching only.";
    }

    private async void OnBackToResultsClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnBackToInputsClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
