using System.IO;
using Microsoft.Maui.Media;
using Microsoft.Maui.ApplicationModel;

namespace BinGo;

[QueryProperty(nameof(RecyclePoint), "point")]
public partial class CameraPage : ContentPage
{
    private string _recyclePoint = string.Empty;
    private byte[] _capturedPhoto = null;

    public string RecyclePoint
    {
        get => _recyclePoint;
        set
        {
            _recyclePoint = Uri.UnescapeDataString(value ?? string.Empty);
            if (lblRecyclePoint != null)
            {
                lblRecyclePoint.Text = $"📍 {_recyclePoint} ✅";
            }
        }
    }

    public CameraPage()
    {
        InitializeComponent();
    }

    // Take Photo button click event
    private async void OnTakePhotoClicked(object sender, EventArgs e)
    {
        try
        {
            // Step 1: Request camera permission (required for Android)
            var cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (cameraStatus != PermissionStatus.Granted)
            {
                cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (cameraStatus != PermissionStatus.Granted)
            {
                await DisplayAlert("Permission Denied", "Camera permission is required to take photos. Please grant it in settings.", "OK");
                return;
            }

            // Step 2: Check if device supports taking photos
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                await DisplayAlert("Not Supported", "This device does not support taking photos.", "OK");
                return;
            }

            // Step 3: Open system camera to take photo
            var photo = await MediaPicker.CapturePhotoAsync();

            if (photo == null)
            {
                // User cancelled taking photo
                return;
            }

            // Step 4: Read photo data into memory
            using var stream = await photo.OpenReadAsync();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            _capturedPhoto = memoryStream.ToArray();

            // ===== 新增：显示拍到的照片到预览区域 =====
            if (cameraPreview != null)
            {
                // 将照片数据显示到 Image 控件
                cameraPreview.Source = ImageSource.FromStream(() => new MemoryStream(_capturedPhoto));
                cameraPreview.IsVisible = true;      // 显示照片

                // 隐藏占位元素
                if (placeholderBox != null)
                    placeholderBox.IsVisible = false;
                if (placeholderLabel != null)
                    placeholderLabel.IsVisible = false;
            }
            // ========================================

            // Step 5: Notify user photo taken successfully
            await DisplayAlert("Success", "Photo taken! Click 'Submit Check-in' to submit and earn 50 points.", "OK");
        }
        catch (FeatureNotSupportedException)
        {
            await DisplayAlert("Not Supported", "Camera is not supported on this device.", "OK");
        }
        catch (PermissionException)
        {
            await DisplayAlert("Permission Error", "Camera permission was denied.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Failed", $"Error: {ex.Message}", "OK");
        }
    }

    // Submit button click event
    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        // Check if photo has been taken
        if (_capturedPhoto == null || _capturedPhoto.Length == 0)
        {
            bool wantToTakePhoto = await DisplayAlert("No Photo", "Please take a photo of your waste classification first.", "Take Photo", "Cancel");
            if (wantToTakePhoto)
            {
                // Automatically trigger taking photo
                OnTakePhotoClicked(sender, e);
            }
            return;
        }

        // Show loading status
        var submitButton = (Button)sender;
        submitButton.IsEnabled = false;
        submitButton.Text = "Verifying...";

        try
        {
            // Simulate AI waste classification verification (can be replaced with real API)
            bool isCorrectWaste = await VerifyWasteClassification(_capturedPhoto);

            if (isCorrectWaste)
            {
                // Verification successful, navigate to success page
                string escapedPoint = Uri.EscapeDataString(_recyclePoint);
                await Shell.Current.GoToAsync($"success?point={escapedPoint}&points=50");
            }
            else
            {
                await DisplayAlert("Verification Failed", "Incorrect waste classification. Please try again.", "Retry");
                _capturedPhoto = null; // Clear the incorrect photo data

                // ===== 新增：重置预览区域显示 =====
                if (cameraPreview != null)
                    cameraPreview.IsVisible = false;
                if (placeholderBox != null)
                    placeholderBox.IsVisible = true;
                if (placeholderLabel != null)
                    placeholderLabel.IsVisible = true;
                // ================================
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Submit Failed", ex.Message, "OK");
        }
        finally
        {
            // Restore button state
            submitButton.IsEnabled = true;
            submitButton.Text = "✅ Submit Check-in";
        }
    }

    // Waste classification verification method (currently simulated, always returns success)
    private async Task<bool> VerifyWasteClassification(byte[] photoData)
    {
        // Simulate network request verification (can be replaced with real AI API)
        await Task.Delay(800); // Simulate verification process

        // TODO: Replace with real waste classification API
        // For example: Baidu AI, Tencent Cloud, custom model, etc.

        // For demo purposes: always returns success
        return true;

        // In production, you should:
        // 1. Upload photoData to server
        // 2. Server calls AI to recognize waste type
        // 3. Return whether it matches _recyclePoint
    }
}
   
 