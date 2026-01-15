namespace BotaSamuelLab7;

using BotaSamuelLab7.Models;
using Plugin.LocalNotification;

public partial class ShopPage : ContentPage
{
	public ShopPage()
	{
		InitializeComponent();
	}
    
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        
        // Check if this is an existing shop (has an ID)
        if (shop.ID == 0)
        {
            await DisplayAlert("Error", "Cannot delete a shop that hasn't been saved yet", "OK");
            return;
        }

        // Ask for confirmation before deleting
        bool answer = await DisplayAlert("Confirm Delete", 
            $"Are you sure you want to delete '{shop.ShopName}'?", 
            "Yes", "No");
        
        if (answer)
        {
            await App.Database.DeleteShopAsync(shop);
            await Navigation.PopAsync();
        }
    }

   

   
    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        try
        {
            var shop = (Shop)BindingContext;
            
            // Check if address is provided
            if (string.IsNullOrWhiteSpace(shop?.Adress))
            {
                await DisplayAlert("Error", "Please enter a shop address first", "OK");
                return;
            }

            var address = shop.Adress;
            
            // Try to geocode the address
            var locations = await Geocoding.Default.GetLocationsAsync(address);
            var location = locations?.FirstOrDefault();
            
            if (location != null)
            {
                // Get user's current location
                var myLocation = await Geolocation.Default.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Medium,
                    Timeout = TimeSpan.FromSeconds(10)
                });

                // Calculate distance if user location is available
                if (myLocation != null)
                {
                    var distance = myLocation.CalculateDistance(location, DistanceUnits.Kilometers);
                    
                    if (distance < 4)
                    {
                        var request = new NotificationRequest
                        {
                            Title = "Ai de facut cumparaturi in apropiere!",
                            Description = address,
                            Schedule = new NotificationRequestSchedule
                            {
                                NotifyTime = DateTime.Now.AddSeconds(1)
                            }
                        };
                        await LocalNotificationCenter.Current.Show(request);
                    }
                }

                var options = new MapLaunchOptions
                {
                    Name = shop.ShopName ?? "My Shop"
                };

                await Map.Default.OpenAsync(location, options);
            }
            else
            {
                // If geocoding fails, show error with address details
                await DisplayAlert("Location Not Found", 
                    $"Could not find location for address: {address}\n\nPlease check the address and try again.", 
                    "OK");
            }
        }
        catch (FeatureNotSupportedException)
        {
            await DisplayAlert("Not Supported", "Maps are not supported on this device", "OK");
        }
        catch (PermissionException)
        {
            await DisplayAlert("Permission Required", "Location permission is required to open maps", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Unable to open map: {ex.Message}", "OK");
        }
    }
}