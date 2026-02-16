using System;

namespace WellnessScore;

public partial class ResultPage : ContentPage
{
    private readonly string _gender;
    private readonly double _sleep;
    private readonly double _stress;
    private readonly double _activity;

    private readonly int _score;
    private readonly string _status;

    public ResultPage(string gender, double sleep, double stress, double activity)
    {
        InitializeComponent();

        _gender = gender;
        _sleep = sleep;
        _stress = stress;
        _activity = activity;

        _score = CalculateWellnessScore(_sleep, _stress, _activity);
        _status = GetStatus(_score);

        ScoreLabel.Text = $"{_score}";
        StatusLabel.Text = $"Status: {_status}";
        SummaryLabel.Text = $"{_gender} ? Sleep {sleep:F1}h ? Stress {Math.Round(stress)} ? Activity {Math.Round(activity)}min";
    }


    private static int CalculateWellnessScore(double sleep, double stress, double activity)
    {

        double sleepDiff = Math.Abs(8.0 - sleep);           
        double sleepScore = Math.Max(0, 40 - (sleepDiff * 8)); 

        // Activity score:
        double activityScore = Math.Min(30, (activity / 120.0) * 30);

        // Stress penalty: 
        double stressPenalty = Math.Min(30, (stress / 10.0) * 30);

        double raw = sleepScore + activityScore + (30 - stressPenalty);

        int score = (int)Math.Round(Math.Max(0, Math.Min(100, raw)));
        return score;
    }

    private static string GetStatus(int score)
    {
        if (score >= 80) return "Excellent";
        if (score >= 60) return "Good";
        if (score >= 40) return "Fair";
        return "Poor";
    }

    private async void OnRecommendationsClicked(object sender, EventArgs e)
    {
        // Page2 -> Page3 (PushAsync) + state passing (Status + Gender)
        await Navigation.PushAsync(new RecommendationsPage(_gender, _status));
    }

    private async void OnBackToInputsClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}

