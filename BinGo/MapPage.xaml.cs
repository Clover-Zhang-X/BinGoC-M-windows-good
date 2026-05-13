using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using System.Diagnostics;

namespace BinGo;

public partial class MapPage : ContentPage
{
    public MapPage()
    {
        InitializeComponent();
    }

    private async void OnCameraClicked(object sender, EventArgs e)
    {
        // 获取按钮传递的回收点参数
        Button btn = (Button)sender;
        string recyclePoint = btn.CommandParameter?.ToString() ?? "未知回收点";
        // 跳转到 CameraPage，并传递点名称
        await Shell.Current.GoToAsync($"camera?point={Uri.EscapeDataString(recyclePoint)}");
    }

    // ========== 以下是新添加的代码 ==========

    // 页面加载时自动获取位置
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await GetCurrentLocation();
    }

    // 刷新位置按钮点击事件
    private async void OnRefreshLocationClicked(object sender, EventArgs e)
    {
        await GetCurrentLocation();
    }

    // 点击小地图打开完整地图
    private async void OnMiniMapTapped(object sender, EventArgs e)
    {
        try
        {
            // 获取当前位置
            var location = await GetLocationAsync();

            if (location != null)
            {
                // 如果有位置，打开地图并导航
                var options = new MapLaunchOptions
                {
                    Name = "Campus Recycling Points",
                    NavigationMode = NavigationMode.Walking
                };
                await Map.Default.OpenAsync(location, options);
            }
            else
            {
                // 如果没有获取到位置，打开默认位置（学校图书馆坐标）
                await Map.Default.OpenAsync(34.1305, 108.9586, new MapLaunchOptions
                {
                    Name = "XKU Campus - Library",
                    NavigationMode = NavigationMode.Walking
                });
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Open map error: {ex.Message}");
            // 修复 CS0618：使用 this.DisplayAlert 代替 DisplayAlert
            await this.DisplayAlert("Map Error", "Unable to open map.", "OK");
        }
    }

    private async Task<Location?> GetLocationAsync()
    {
        try
        {
            // 请求位置权限
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (status != PermissionStatus.Granted)
            {
                lblGpsStatus.Text = "❌ Location permission denied";
                lblGpsStatus.TextColor = Colors.Red;
                return null;
            }

            // 获取位置：优先用缓存，没有的话发起实时定位
            var location = await Geolocation.Default.GetLastKnownLocationAsync();

            if (location == null)
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(15));
                location = await Geolocation.Default.GetLocationAsync(request);
            }

            if (location != null)
            {
                if (lblCoordinates != null)
                {
                    lblCoordinates.Text = $"{location.Latitude:F4}°, {location.Longitude:F4}°";
                    lblCoordinates.IsVisible = true;
                }
                if (lblGpsStatus != null)
                {
                    lblGpsStatus.Text = "✅ Location verified";
                    lblGpsStatus.TextColor = Colors.Green;
                }

                await UpdateLocationName(location);
                return location;
            }
            else
            {
                if (lblGpsStatus != null)
                {
                    lblGpsStatus.Text = "⚠️ Unable to get location";
                    lblGpsStatus.TextColor = Colors.Orange;
                }
                return null;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Location error: {ex.Message}");
            if (lblGpsStatus != null)
            {
                lblGpsStatus.Text = $"❌ Error: {ex.Message}";
                lblGpsStatus.TextColor = Colors.Red;
            }
            return null;
        }
    }

    // 调用 GetLocationAsync 的包装方法
    private async Task GetCurrentLocation()
    {
        await GetLocationAsync();
    }

    // 根据坐标获取位置名称
    private async Task UpdateLocationName(Location location)
    {
        try
        {
            var placemarks = await Geocoding.Default.GetPlacemarksAsync(location.Latitude, location.Longitude);
            var placemark = placemarks?.FirstOrDefault();

            if (placemark != null && lblLocation != null)
            {
                var area = placemark.SubLocality ?? placemark.Locality ?? placemark.FeatureName;
                if (!string.IsNullOrEmpty(area))
                {
                    lblLocation.Text = $"📍 {area}, XKU";
                    return;
                }
            }

            // 默认显示
            if (lblLocation != null)
            {
                lblLocation.Text = $"📍 Near Library, XKU Main Campus";
            }
        }
        catch
        {
            // 保持原有显示
            if (lblLocation != null)
            {
                lblLocation.Text = $"📍 Near Library, XKU Main Campus";
            }
        }
    }
}