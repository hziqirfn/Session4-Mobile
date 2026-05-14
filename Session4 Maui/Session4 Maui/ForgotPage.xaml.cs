using Session4_Maui.Models;

namespace Session4_Maui;

public partial class ForgotPage : ContentPage
{
    public int UserId;
	public ForgotPage()
	{
		InitializeComponent();
	}

    private void Cancel_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private async void Reset_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(pass.Text) || pass.Text.Length < 8)
        {
            await DisplayAlertAsync("Error", "Fill New Password at least 8 character", "OK");
            return;
        }
        else if (string.IsNullOrEmpty(conPass.Text) || pass.Text != conPass.Text)
        {
            await DisplayAlertAsync("Error", "Fill New Confirm Password... Must same with Password", "OK");
            return;
        }

        var data = new User
        {
            Password = pass.Text,
        };
        var keep = await Helper.put<User>($"users/{UserId}", data) ?? new();
        if (keep != null)
        {
            await DisplayAlertAsync("Success", "Register Success!!!", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlertAsync("Error", "Registration failed", "OK");
        }
    }

    public class Reset
    {
        public string Email { get; set; }
        public string secuAns { get; set; }
        public string NewPass { get; set; }
    }

    private async void VerifyAns_Clicked(object sender, EventArgs e)
    {
        var check = await Helper.get<List<Reset>>("reset") ?? new();
        var valid = check.FirstOrDefault(x => x.Email == email.Text);

 
    }

    public class Forgot
    {
        public string Email { get; set; }
    }

    private async void VerifyEmail_Clicked(object sender, EventArgs e)
    {
        var data = new 
        { 
            Email = email.Text
        };

        var check = await Helper.post<Forgot>("forgot", data) ?? new();

        if (check == null || check.Email != email.Text)
        {
            await DisplayAlertAsync("Error", "Email is WRONG!!!", "OK");
            return;
        }
        else
        {
            LabelQues.IsVisible = true;
            secuAns.IsVisible = true;
            LabelAns.IsVisible = true;
            ans.IsVisible = true;
            verifyAns.IsVisible = true;
            cancel.IsVisible = true;
        }
    }
}