using Session4_Maui.Models;

namespace Session4_Maui;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    private void Create_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new RegisterPage());
    }

    public class Login
    {
        public string Email { get; set; }
        public string password { get; set; }
    }

    private async void Login_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(email.Text))
        {
            await DisplayAlertAsync("Error", "Email can't be null", "OK");
            return;
        }
        else if (string.IsNullOrEmpty(pass.Text))
        {
            await DisplayAlertAsync("Error", "Password can't be null", "OK");
            return;
        }

        var data = new
        {
            Email = email.Text,
            Password = pass.Text
        };
        var log = await Helper.post<User>("login", data);

        if (log == null)
        {
            await DisplayAlertAsync("Error", "Login failed", "OK");
            return;
        }
        else
        {
            await Navigation.PushAsync(new ProfilePage(log.Id));
            email.Text = "";
            pass.Text = "";
        }   
    }

    private void Forgot_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ForgotPage());
    }
}