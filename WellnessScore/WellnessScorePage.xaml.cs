namespace WellnessScore;

public partial class WellnessScorePage : ContentPage
{
    string genderChoice = "Male";

    public WellnessScorePage()
    {
        InitializeComponent();

        FrameMale.BorderColor = Color.FromArgb("#0a0e29");
        FrameFemale.BorderColor = Color.FromArgb("#fdfdfd");

        UpdateWellnessScore();
    }

    private void TapMale_Tapped(object sender, TappedEventArgs e)
    {
        genderChoice = "Male";
        FrameMale.BorderColor = Color.FromArgb("#0a0e29");
        FrameFemale.BorderColor = Color.FromArgb("#fdfdfd");
        UpdateWellnessScore();
    }

    private void TapFemale_Tapped(object sender, TappedEventArgs e)
    {
        genderChoice = "Female";
        FrameFemale.BorderColor = Color.FromArgb("#0a0e29");
        FrameMale.BorderColor = Color.FromArgb("#fdfdfd");
        UpdateWellnessScore();
    }

    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateWellnessScore();
    }

    private void UpdateWellnessScore()
    {
        double sleepHours = SliderSleep.Value;
        double stressLevel = SliderStress.Value;
        double activityMinutes = SliderActivity.Value;

        double rawWellnessScore =
            (sleepHours * 8.0) - (stressLevel * 5.0) + (activityMinutes * 0.5);

        double clampedWellnessScore = rawWellnessScore;
        if (clampedWellnessScore < 0) clampedWellnessScore = 0;
        if (clampedWellnessScore > 100) clampedWellnessScore = 100;

        int wellnessScore =
            (int)Math.Round(clampedWellnessScore, MidpointRounding.AwayFromZero);

        string wellnessStatus = GetWellnessStatus(wellnessScore);
        string wellnessRecommendation = GetWellnessRecommendation(genderChoice, wellnessStatus);

        LblWellnessScore.Text = wellnessScore.ToString();
        LblWellnessStatus.Text = "Status: " + wellnessStatus;
        LblWellnessRecommendation.Text = wellnessRecommendation;
    }

    private string GetWellnessStatus(int wellnessScore)
    {
        if (wellnessScore >= 80) return "Excellent";
        if (wellnessScore >= 60) return "Good";
        if (wellnessScore >= 40) return "Fair";
        return "Poor";
    }

    private string GetWellnessRecommendation(string genderChoice, string wellnessStatus)
    {
        //
        if (wellnessStatus == "Excellent")
            return (genderChoice == "Male")
                ? "Maintain routine; include resistance training 2–3× per week; ensure protein intake across meals."
                : "Keep strong habits; add yoga/pilates for recovery; prioritize calcium + vitamin D intake.";

        if (wellnessStatus == "Good")
            return (genderChoice == "Male")
                ? "Improve recovery with an earlier bedtime; add 15 min of light cardio or stretching; keep hydration steady."
                : "Boost energy with a balanced breakfast; add 15 min of walking; focus on iron-rich foods if feeling low.";

        if (wellnessStatus == "Fair")
            return (genderChoice == "Male")
                ? "Aim for +1 hour of sleep; reduce caffeine after noon; schedule light mobility or an easy walk."
                : "Increase sleep consistency; reduce evening screen time; include calming routines like meditation or journaling.";

        return (genderChoice == "Male")
            ? "Rest today; avoid strenuous workouts; focus on hydration and 20–30 min of gentle walking."
            : "Prioritize rest and self-care; consider a short nap if possible; gentle yoga/stretching only.";
    }
}
