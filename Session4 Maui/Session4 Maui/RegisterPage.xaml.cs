using Session4_Maui.Models;

namespace Session4_Maui
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
            _ = load();
        }

        public async Task load()
        {
            var secu = await Helper.get<List<string>>("users/ques") ?? new();
            ques.ItemsSource = secu;
        }

        private async void Register_Clicked(object sender, EventArgs e)
        {
            var check = await Helper.get<List<User>>("users") ?? new();

            if (string.IsNullOrEmpty(first.Text))
            {
                await DisplayAlertAsync("Error", "First Name can't be null", "OK");
                return;
            }
            else if (string.IsNullOrEmpty(last.Text))
            {
                await DisplayAlertAsync("Error", "Last Name can't be null", "OK");
                return;
            }
            else if (string.IsNullOrEmpty(email.Text) || !email.Text.Contains("@"))
            {
                await DisplayAlertAsync("Error", "Email Address can't be null... Must have @", "OK");
                return;
            }
            else if (string.IsNullOrEmpty(pass.Text) || pass.Text.Length < 8)
            {
                await DisplayAlertAsync("Error", "Fill Password at least 8 character", "OK");
                return;
            }
            else if (string.IsNullOrEmpty(conPass.Text) || pass.Text != conPass.Text)
            {
                await DisplayAlertAsync("Error", "Fill Confirm Password... Must same with Password", "OK");
                return;
            }
            else if (ques.SelectedItem == null)
            {
                await DisplayAlertAsync("Error", "Select Security Question", "OK");
                return;
            }
            else if (string.IsNullOrEmpty(ans.Text))
            {
                await DisplayAlertAsync("Error", "Security Question can't be null", "OK");
                return;
            }

            if (check.Any(x => x.Email == email.Text))
            {
                await DisplayAlertAsync("Error", "Email already exist", "OK");
                return;
            }
            else
            {
                var soalan = ques.SelectedItem.ToString();
                var data = new User
                {
                    FirstName = first.Text,
                    LastName = last.Text,
                    Email = email.Text,
                    Password = pass.Text,
                    SecurityQuestion = soalan,
                    SecurityAnswer = ans.Text,
                    MailingListSubscription = subs.IsChecked
                };

                var keep = await Helper.post<User>("users", data) ?? new();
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
        }

        private void Cancel_Clicked(object sender, EventArgs e)
        {
            Navigation.PopAsync();
        }
    }
}
