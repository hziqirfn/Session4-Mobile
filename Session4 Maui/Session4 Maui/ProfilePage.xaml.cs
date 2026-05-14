using Session4_Maui.Models;

namespace Session4_Maui;

public partial class ProfilePage : ContentPage
{
	public int UserId;
	public ProfilePage(int user)
	{
		InitializeComponent();
        UserId = user;
        _ = load(UserId);
	}


	public async Task load(int id)
	{
		var profile = await Helper.get<List<User>>("users") ?? new();
		BindingContext = profile.FirstOrDefault(x => x.Id == id);

		var address = await Helper.get<List<Address>>("addresses") ?? new();
		var filter = address.FirstOrDefault(x => x.UserId == id);
		AddressList.BindingContext = filter;

        var order = await Helper.get<List<Order>>("orders") ?? new();
		OrderList.ItemsSource = order;
    }

    private async void Upload_Clicked(object sender, EventArgs e)
    {
		var photo = await MediaPicker.Default.PickPhotoAsync();

		if (photo != null)
		{
			Button btn = sender as Button;
			VerticalStackLayout layout = btn.Parent as VerticalStackLayout;

			Border bord = layout.Children[0] as Border;
			Image img = bord.Content as Image;

			img.Source = ImageSource.FromFile(photo.FullPath);

			using var stream = await photo.OpenReadAsync();
			using MemoryStream ms = new();
			await stream.CopyToAsync(ms);

			byte[] imageByte = ms.ToArray();
			string base64 = Convert.ToBase64String(imageByte);

			var data = new
			{ 
				Image = base64
			};
			await Helper.put<User>($"users/{UserId}", data);
		}
	}
}