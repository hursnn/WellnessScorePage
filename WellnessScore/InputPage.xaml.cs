using System;

namespace WellnessScore;

public partial class InputPage : ContentPage
{
    private string _gender = "Male"; // default

    public InputPage()
    {
        InitializeComponent();

        // Set initial highlights + labels
        SetGenderHighlight();
        UpdateSleepLabel(SleepSlider.Value);
        UpdateStressLabel(StressSlider.Value);
        UpdateActivityLabel(ActivitySlider.Value);
    }

    private void OnMaleTapped(object sender, TappedEventArgs e)
    {
        _gender = "Male";
        SetGenderHighlight();
    }

    private void OnFemaleTapped(object sender, TappedEventArgs e)
    {
        _gender = "Female";
        SetGenderHighlight();
    }

    private void SetGenderHighlight()
    {
        // Selected: purple stroke, light background
        // Unselected: gray stroke, white background
        if (_gender == "Male")
        {
            MaleBorder.Stroke = Color.FromArgb("#6D28D9");
            MaleBorder.BackgroundColor = Color.FromArgb("#F3EEFF");

            FemaleBorder.Stroke = Color.FromArgb("#DDDDDD");
            FemaleBorder.BackgroundColor = Colors.White;
        }
        else
        {
            FemaleBorder.Stroke = Color.FromArgb("#6D28D9");
            FemaleBorder.BackgroundColor = Color.FromArgb("#F3EEFF");

            MaleBorder.Stroke = Color.FromArgb("#DDDDDD");
            MaleBorder.BackgroundColor = Colors.White;
        }
    }

    private void OnSleepChanged(object sender, ValueChangedEventArgs e)
        => UpdateSleepLabel(e.NewValue);

    private void UpdateSleepLabel(double value)
        => SleepValueLabel.Text = $"{value:F1} h";

    private void OnStressChanged(object sender, ValueChangedEventArgs e)
        => UpdateStressLabel(e.NewValue);

    private void UpdateStressLabel(double value)
        => StressValueLabel.Text = $"{Math.Round(value)}";

    private void OnActivityChanged(object sender, ValueChangedEventArgs e)
        => UpdateActivityLabel(e.NewValue);

    private void UpdateActivityLabel(double value)
        => ActivityValueLabel.Text = $"{Math.Round(value)} min";

    private async void OnNextClicked(object sender, EventArgs e)
    {
        double sleep = SleepSlider.Value;
        double stress = StressSlider.Value;
        double activity = ActivitySlider.Value;

        // Page1 -> Page2 (PushAsync) + state passing (constructor)
        await Navigation.PushAsync(new ResultPage(_gender, sleep, stress, activity));
    }
}


