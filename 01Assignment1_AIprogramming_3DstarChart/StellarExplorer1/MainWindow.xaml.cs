
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;
using StellarExplorer1.Models;
using System.Diagnostics;
using System.Windows.Threading;
using System.Linq;
using System.Windows.Media.Animation;

namespace StellarExplorer1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Star> _stars = new List<Star>();

        // Stores the 10 nearest stars to Sol.
        private List<Star> _localStars = new List<Star>();

        private readonly List<Visual3D> _starVisuals =
            new List<Visual3D>();

        private bool _isCatalogueLoaded = false;

        // Camera navigation settings.
        private PerspectiveCamera? _camera;

        private const double CameraMoveSpeed = 5.0;

        // Minimum distance allowed when zooming towards the camera's
        // current look-at point.
        private const double MinimumZoomDistance = 0.5;

        // Prevent the initial camera animation from starting more than once.
        private bool _isAnimationStarted = false;

        // Stores the dust particle visual separately from the star visuals.
        private PointsVisual3D? _dustVisual;

        // Dust animation state.
        private bool _isDustAnimationRunning = false;

        private DateTime _lastDustUpdateTime;

        // Controls how quickly dust particles move towards the camera.
        private const double DustMovementSpeed = 2.0;

        public MainWindow()
        {
            InitializeComponent();

            // Respond to changes in the star filter checkbox.
            ShowAllStarsCheckBox.Checked +=
                ShowAllStarsCheckBox_Changed;

            ShowAllStarsCheckBox.Unchecked +=
                ShowAllStarsCheckBox_Changed;

            // Handle selection of a star in the nearest-star list.
            LocalStarsListBox.SelectionChanged +=
                LocalStarsListBox_SelectionChanged;

            // Handle mouse-wheel zoom while preventing the camera
            // from passing through the point it is looking at.
            viewport.PreviewMouseWheel +=
                Viewport_PreviewMouseWheel;

            // Handle keyboard navigation.
            PreviewKeyDown += MainWindow_PreviewKeyDown;

            // Load the stars after the window has loaded.
            Loaded += MainWindow_Loaded;

            // Clean up the dust animation when the window closes.
            Closed += MainWindow_Closed;
        }

        // Handles mouse-wheel zoom while keeping the camera in front
        // of its current look-at point.
        private void Viewport_PreviewMouseWheel(
            object sender,
            MouseWheelEventArgs e)
        {
            if (_camera == null)
                return;

            Vector3D lookDirection = _camera.LookDirection;

            double currentDistance = lookDirection.Length;

            if (currentDistance <= 0.000001)
                return;

            // Calculate the camera's current look-at point.
            Point3D lookAtPoint =
                _camera.Position + lookDirection;

            // Calculate the zoom factor.
            // Positive wheel movement zooms in.
            // Negative wheel movement zooms out.
            double zoomFactor = Math.Pow(
                0.8,
                e.Delta / 120.0);

            double newDistance =
                currentDistance * zoomFactor;

            // Prevent the camera from moving through the look-at point.
            newDistance = Math.Max(
                MinimumZoomDistance,
                newDistance);

            // Preserve the current viewing direction.
            lookDirection.Normalize();

            // Calculate the new camera position.
            Point3D newPosition =
                lookAtPoint - lookDirection * newDistance;

            // Update the camera position and look direction.
            _camera.Position = newPosition;
            _camera.LookDirection =
                lookDirection * newDistance;

            // Prevent the default HelixToolkit mouse-wheel handler
            // from applying a second zoom operation.
            e.Handled = true;
        }

        // Handles selection of a star from the nearest-star list.
        private void LocalStarsListBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (_camera == null)
                return;

            if (LocalStarsListBox.SelectedItem is not Star selectedStar)
                return;

            // Calculate the selected star's navigation details.
            var navigation =
                CalculateNavigationDetails(selectedStar);

            // Display the selected star's name.
            SelectedStarNameTextBlock.Text =
                selectedStar.Name;

            // Display the distance in light-years.
            DistanceTextBlock.Text =
                $"Distance: {navigation.Distance:F2} LY";

            // Display the bearing in degrees.
            BearingTextBlock.Text =
                $"Bearing: {navigation.Bearing:F2}°";

            // Display the path angle in degrees.
            PathTextBlock.Text =
                $"Path: {navigation.Path:F2}°";

            // Animate the camera towards the selected star.
            AnimateCameraTowardsStar(selectedStar);
        }

        // Stops the dust animation and releases its rendering event subscription.
        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            if (_isDustAnimationRunning)
            {
                // Stop updating the dust particles.
                _isDustAnimationRunning = false;

                // Unsubscribe from the static rendering event.
                CompositionTarget.Rendering -= DustAnimation_Rendering;
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadStars();

            // Get the existing perspective camera.
            _camera = viewport.Camera as PerspectiveCamera;

            if (_camera == null)
            {
                MessageBox.Show(
                    "The 3D viewport does not have a PerspectiveCamera.",
                    "Camera Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            // Allow the camera to get closer to stars before clipping them.
            _camera.NearPlaneDistance = 0.01;

            // Do not animate if the star catalogue failed to load.
            if (!_isCatalogueLoaded)
            {
                return;
            }

            // Start the initial camera animation after the viewport
            // has had an opportunity to complete its layout.
            Dispatcher.BeginInvoke(
                DispatcherPriority.Loaded,
                new Action(() =>
                {
                    if (_isAnimationStarted)
                    {
                        return;
                    }

                    _isAnimationStarted = true;

                    AnimateCameraTowardsSun();
                }));
        }

        // Animates the camera towards the Sun (Sol).
        private void AnimateCameraTowardsSun()
        {
            if (_camera == null)
                return;

            var sun = _stars.FirstOrDefault(s => s.Name == "Sol");

            if (sun == null)
                return;

            Point3D sunPosition = new Point3D(
                sun.X,
                sun.Y,
                sun.Z);

            Vector3D directionToSun = new Vector3D(
                sunPosition.X - _camera.Position.X,
                sunPosition.Y - _camera.Position.Y,
                sunPosition.Z - _camera.Position.Z);

            if (directionToSun.Length <= 0.000001)
                return;

            directionToSun.Normalize();

            Point3D finalPosition =
                sunPosition - directionToSun * 3.0;

            Vector3D finalLookDirection = new Vector3D(
                sunPosition.X - finalPosition.X,
                sunPosition.Y - finalPosition.Y,
                sunPosition.Z - finalPosition.Z);

            // Save the original camera values before changing them.
            Point3D originalPosition = _camera.Position;
            Vector3D originalLookDirection = _camera.LookDirection;

            // Set the underlying camera properties to their final values.
            _camera.Position = finalPosition;
            _camera.LookDirection = finalLookDirection;

            // Track completion of both camera animations.
            bool positionAnimationComplete = false;
            bool lookDirectionAnimationComplete = false;
            bool dustInitialized = false;

            // Initialize dust only after both animations have completed.
            Action initializeDustWhenReady = () =>
            {
                if (positionAnimationComplete &&
                    lookDirectionAnimationComplete &&
                    !dustInitialized)
                {
                    dustInitialized = true;
                    InitializeDustVisual();
                }
            };

            // Create the camera position animation.
            Point3DAnimation positionAnimation =
                new Point3DAnimation
                {
                    From = originalPosition,
                    To = finalPosition,
                    Duration = TimeSpan.FromSeconds(10),
                    FillBehavior = FillBehavior.Stop
                };

            // Create the camera look direction animation.
            Vector3DAnimation lookDirectionAnimation =
                new Vector3DAnimation
                {
                    From = originalLookDirection,
                    To = finalLookDirection,
                    Duration = TimeSpan.FromSeconds(10),
                    FillBehavior = FillBehavior.Stop
                };

            // Detect when the position animation finishes.
            positionAnimation.Completed += (sender, e) =>
            {
                positionAnimationComplete = true;
                initializeDustWhenReady();
            };

            // Detect when the look direction animation finishes.
            lookDirectionAnimation.Completed += (sender, e) =>
            {
                lookDirectionAnimationComplete = true;
                initializeDustWhenReady();
            };

            // Start both camera animations.
            _camera.BeginAnimation(
                PerspectiveCamera.PositionProperty,
                positionAnimation);

            _camera.BeginAnimation(
                PerspectiveCamera.LookDirectionProperty,
                lookDirectionAnimation);
        }

        // Animates the camera towards a selected star.
        private void AnimateCameraTowardsStar(Star selectedStar)
        {
            if (_camera == null)
                return;

            // Check that the star has valid coordinates.
            if (!HasValidCoordinates(selectedStar))
                return;

            // Get the selected star's 3D position.
            Point3D targetPosition = new Point3D(
                selectedStar.X,
                selectedStar.Y,
                selectedStar.Z);

            // Calculate the direction from the camera to the selected star.
            Vector3D directionToStar = new Vector3D(
                targetPosition.X - _camera.Position.X,
                targetPosition.Y - _camera.Position.Y,
                targetPosition.Z - _camera.Position.Z);

            if (directionToStar.Length <= 0.000001)
                return;

            directionToStar.Normalize();

            // Position the camera 3 units away from the selected star.
            Point3D finalPosition =
                targetPosition - directionToStar * 3.0;

            // Make the camera look directly towards the selected star.
            Vector3D finalLookDirection = new Vector3D(
                targetPosition.X - finalPosition.X,
                targetPosition.Y - finalPosition.Y,
                targetPosition.Z - finalPosition.Z);

            // Save the camera's current position and viewing direction.
            Point3D originalPosition = _camera.Position;
            Vector3D originalLookDirection = _camera.LookDirection;

            // Set the underlying camera properties to their final values.
            _camera.Position = finalPosition;
            _camera.LookDirection = finalLookDirection;

            // Create a smooth camera position animation.
            Point3DAnimation positionAnimation =
                new Point3DAnimation
                {
                    From = originalPosition,
                    To = finalPosition,
                    Duration = TimeSpan.FromSeconds(3),
                    FillBehavior = FillBehavior.Stop
                };

            // Create a smooth camera viewing-direction animation.
            Vector3DAnimation lookDirectionAnimation =
                new Vector3DAnimation
                {
                    From = originalLookDirection,
                    To = finalLookDirection,
                    Duration = TimeSpan.FromSeconds(3),
                    FillBehavior = FillBehavior.Stop
                };

            // Start the camera animations.
            _camera.BeginAnimation(
                PerspectiveCamera.PositionProperty,
                positionAnimation);

            _camera.BeginAnimation(
                PerspectiveCamera.LookDirectionProperty,
                lookDirectionAnimation);
        }

        // Creates and displays the initial dust particle field.
        private void InitializeDustVisual()
        {
            if (_camera == null || _dustVisual != null)
                return;

            // Get the camera's forward and up directions.
            Vector3D forward = _camera.LookDirection;
            Vector3D up = _camera.UpDirection;

            if (forward.LengthSquared < 0.000001 ||
                up.LengthSquared < 0.000001)
                return;

            forward.Normalize();
            up.Normalize();

            // Calculate the camera's right direction.
            Vector3D right = Vector3D.CrossProduct(forward, up);

            if (right.LengthSquared < 0.000001)
                return;

            right.Normalize();

            // Recalculate the up direction to make the camera basis
            // perpendicular and consistent.
            up = Vector3D.CrossProduct(right, forward);
            up.Normalize();

            Random random = new Random();

            // Create a separate visual for the dust particles.
            _dustVisual = new PointsVisual3D
            {
                Color = Color.FromArgb(220, 220, 220, 220),
                Size = 3
            };

            // Generate 200 dust particles across a wider 3D space.
            for (int i = 0; i < 200; i++)
            {
                // Random distance in front of the camera.
                double distance =
                    5 + random.NextDouble() * 25;

                // Increase the spread as the distance increases.
                double horizontalSpread = distance * 0.8;
                double verticalSpread = distance * 0.45;

                double horizontalOffset =
                    (random.NextDouble() - 0.5) *
                    2 * horizontalSpread;

                double verticalOffset =
                    (random.NextDouble() - 0.5) *
                    2 * verticalSpread;

                Point3D particlePosition =
                    _camera.Position +
                    forward * distance +
                    right * horizontalOffset +
                    up * verticalOffset;

                _dustVisual.Points.Add(particlePosition);
            }

            // Add the dust visual to the viewport.
            viewport.Children.Add(_dustVisual);

            // Record the initial time for dust animation.
            _lastDustUpdateTime = DateTime.Now;

            // Start listening for viewport rendering events.
            CompositionTarget.Rendering += DustAnimation_Rendering;

            _isDustAnimationRunning = true;
        }

        // Handles each rendering frame for the dust animation.
        private void DustAnimation_Rendering(object? sender, EventArgs e)
        {
            if (!_isDustAnimationRunning ||
                _dustVisual == null ||
                _camera == null)
            {
                return;
            }

            // Calculate elapsed time since the previous frame.
            DateTime currentTime = DateTime.Now;

            double elapsedSeconds =
                (currentTime - _lastDustUpdateTime).TotalSeconds;

            _lastDustUpdateTime = currentTime;

            // Ignore unusually large time intervals.
            if (elapsedSeconds <= 0 || elapsedSeconds > 0.1)
            {
                return;
            }

            // Get the camera's current viewing direction.
            Vector3D forward = _camera.LookDirection;
            Vector3D up = _camera.UpDirection;

            if (forward.LengthSquared < 0.000001 ||
                up.LengthSquared < 0.000001)
            {
                return;
            }

            forward.Normalize();
            up.Normalize();

            // Calculate the camera's right direction.
            Vector3D right = Vector3D.CrossProduct(forward, up);

            if (right.LengthSquared < 0.000001)
                return;

            right.Normalize();

            // Recalculate the up direction to maintain perpendicular axes.
            up = Vector3D.CrossProduct(right, forward);
            up.Normalize();

            // Calculate movement distance for this rendering frame.
            double movementDistance = DustMovementSpeed * elapsedSeconds;

            // Update every dust particle.
            for (int i = 0; i < _dustVisual.Points.Count; i++)
            {
                Point3D particlePosition = _dustVisual.Points[i];

                // Move the particle towards the camera.
                particlePosition -= forward * movementDistance;

                // Calculate the particle's distance in front of the camera.
                Vector3D cameraToParticle =
                    particlePosition - _camera.Position;

                double distanceInFront =
                    Vector3D.DotProduct(cameraToParticle, forward);

                // Recycle particles that have reached the camera.
                if (distanceInFront <= 1.5)
                {
                    // Place the particle farther ahead.
                    double newDistance =
                        25 + Random.Shared.NextDouble() * 10;

                    // Generate a new random horizontal offset.
                    double horizontalSpread = newDistance * 0.8;

                    double horizontalOffset =
                        (Random.Shared.NextDouble() - 0.5) *
                        2 * horizontalSpread;

                    // Generate a new random vertical offset.
                    double verticalSpread = newDistance * 0.45;

                    double verticalOffset =
                        (Random.Shared.NextDouble() - 0.5) *
                        2 * verticalSpread;

                    // Calculate the particle's new position.
                    particlePosition =
                        _camera.Position +
                        forward * newDistance +
                        right * horizontalOffset +
                        up * verticalOffset;
                }

                // Update the particle in the visual collection.
                _dustVisual.Points[i] = particlePosition;
            }
        }

        // Identifies the 10 nearest stars to Sol.
        private void LoadLocalStars()
        {
            _localStars = _stars
                .Where(star =>
                    !string.Equals(
                        star.Name,
                        "Sol",
                        StringComparison.OrdinalIgnoreCase) &&
                    HasValidCoordinates(star) &&
                    double.IsFinite(star.Distance) &&
                    star.Distance > 0)
                .OrderBy(star => star.Distance)
                .Take(10)
                .ToList();
        }

        // Calculates the navigation details for a selected star.
        private (double Distance, double Bearing, double Path)
            CalculateNavigationDetails(Star star)
        {
            // Calculate the horizontal distance from Sol.
            double horizontalDistance = Math.Sqrt(
                star.X * star.X +
                star.Z * star.Z);

            // Calculate the bearing in degrees.
            double bearing = Math.Atan2(
                star.X,
                star.Z) * (180.0 / Math.PI);

            // Convert the bearing to a 0–360 degree range.
            bearing = (bearing + 360.0) % 360.0;

            // Calculate the vertical path angle in degrees.
            double path = Math.Atan2(
                star.Y,
                horizontalDistance) * (180.0 / Math.PI);

            // Return the navigation details.
            return (
                star.Distance,
                bearing,
                path
            );
        }

        private void LoadStars()
        {
            try
            {
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "bigstarchart.csv");

                if (!File.Exists(filePath))
                {
                    MessageBox.Show(
                        $"Star catalogue file not found:\n{filePath}",
                        "File Not Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);

                    return;
                }

                // Load the star collection.
                StarCollection starCollection =
                    new StarCollection(filePath);

                _stars = starCollection.GetLoadedStars();

                // Identify the 10 nearest stars to Sol.
                LoadLocalStars();

                // Display the nearest 10 stars in the interface.
                LocalStarsListBox.ItemsSource = _localStars;

                _isCatalogueLoaded = true;

                // Display the stars using the current filter setting.
                DisplayStars(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred while loading the star catalogue:\n{ex.Message}",
                    "Loading Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Rebuilds the star chart according to the checkbox setting.
        private void DisplayStars(bool zoomToExtents)
        {
            try
            {
                // Remove previously displayed star visuals.
                foreach (Visual3D visual in _starVisuals)
                {
                    viewport.Children.Remove(visual);
                }

                _starVisuals.Clear();

                // Create separate visual collections for each spectral class.
                PointsVisual3D oStars = CreateStarVisual(Colors.Blue);

                PointsVisual3D bStars = CreateStarVisual(
                    Color.FromRgb(170, 210, 255));

                PointsVisual3D aStars = CreateStarVisual(Colors.White);

                PointsVisual3D fStars = CreateStarVisual(
                    Color.FromRgb(255, 240, 180));

                PointsVisual3D gStars = CreateStarVisual(Colors.Yellow);

                PointsVisual3D kStars = CreateStarVisual(Colors.Orange);

                PointsVisual3D mStars = CreateStarVisual(Colors.Red);

                PointsVisual3D unknownStars = CreateStarVisual(Colors.Gray);

                bool showAllStars =
                    ShowAllStarsCheckBox.IsChecked == true;

                int displayedCount = 0;
                int namedStarCount = 0;

                List<Star> displayedStars = new List<Star>();

                // Assign stars to their spectral-class collections.
                foreach (Star star in _stars)
                {
                    if (!HasValidCoordinates(star))
                    {
                        continue;
                    }

                    bool hasProperName = HasProperName(star.Name);

                    // Hide unnamed stars when the filter is unchecked.
                    if (!showAllStars && !hasProperName)
                    {
                        continue;
                    }

                    Point3D point = new Point3D(
                        star.X,
                        star.Y,
                        star.Z);

                    string spectralClass =
                        star.Spect?.Trim().ToUpperInvariant() ?? "";

                    if (spectralClass.Length == 0)
                    {
                        unknownStars.Points.Add(point);
                    }
                    else
                    {
                        switch (spectralClass[0])
                        {
                            case 'O':
                                oStars.Points.Add(point);
                                break;

                            case 'B':
                                bStars.Points.Add(point);
                                break;

                            case 'A':
                                aStars.Points.Add(point);
                                break;

                            case 'F':
                                fStars.Points.Add(point);
                                break;

                            case 'G':
                                gStars.Points.Add(point);
                                break;

                            case 'K':
                                kStars.Points.Add(point);
                                break;

                            case 'M':
                                mStars.Points.Add(point);
                                break;

                            default:
                                unknownStars.Points.Add(point);
                                break;
                        }
                    }

                    displayedStars.Add(star);
                    displayedCount++;

                    if (hasProperName)
                    {
                        namedStarCount++;
                    }
                }

                // Add the coloured star collections to the viewport.
                AddStarVisual(oStars);
                AddStarVisual(bStars);
                AddStarVisual(aStars);
                AddStarVisual(fStars);
                AddStarVisual(gStars);
                AddStarVisual(kStars);
                AddStarVisual(mStars);
                AddStarVisual(unknownStars);

                // Add labels for stars with genuine proper names.
                foreach (Star star in displayedStars)
                {
                    if (!HasProperName(star.Name))
                    {
                        continue;
                    }

                    BillboardTextVisual3D label =
                        new BillboardTextVisual3D
                        {
                            Text = star.Name.Trim(),

                            Position = new Point3D(
                                star.X,
                                star.Y,
                                star.Z),

                            Foreground = Brushes.White,
                            Background = Brushes.Transparent,
                            FontSize = 12
                        };

                    AddStarVisual(label);
                }

                // Update the application title.
                Title = $"Stellar Explorer - {displayedCount} Stars | " +
                        $"{namedStarCount} Named Stars";

                // Zoom to all stars only during the initial display.
                if (zoomToExtents)
                {
                    viewport.ZoomExtents();
                }

                if (displayedCount == 0)
                {
                    MessageBox.Show(
                        "No stars match the current filter.",
                        "No Stars Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred while displaying the stars:\n{ex.Message}",
                    "Display Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Adds a visual to the viewport and tracks it for later removal.
        private void AddStarVisual(Visual3D visual)
        {
            viewport.Children.Add(visual);
            _starVisuals.Add(visual);
        }

        // Handles changes to the star filter checkbox.
        private void ShowAllStarsCheckBox_Changed(
            object sender,
            RoutedEventArgs e)
        {
            if (_isCatalogueLoaded)
            {
                DisplayStars(false);
            }
        }

        // Handles keyboard navigation using the camera's local directions.
        private void MainWindow_PreviewKeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (_camera == null)
            {
                return;
            }

            Vector3D forward = _camera.LookDirection;

            if (forward.LengthSquared < 0.000001)
            {
                return;
            }

            forward.Normalize();

            Vector3D right = Vector3D.CrossProduct(
                forward,
                _camera.UpDirection);

            if (right.LengthSquared < 0.000001)
            {
                return;
            }

            right.Normalize();

            Vector3D localUp = Vector3D.CrossProduct(
                right,
                forward);

            localUp.Normalize();

            Vector3D movement;

            switch (e.Key)
            {
                case Key.W:
                    movement = forward;
                    break;

                case Key.S:
                    movement = -forward;
                    break;

                case Key.A:
                    movement = -right;
                    break;

                case Key.D:
                    movement = right;
                    break;

                case Key.Q:
                    movement = localUp;
                    break;

                case Key.E:
                    movement = -localUp;
                    break;

                default:
                    return;
            }

            // Move the camera without changing its orientation.
            _camera.Position += movement * CameraMoveSpeed;

            e.Handled = true;
        }

        // Creates a visual collection with the specified colour.
        private PointsVisual3D CreateStarVisual(Color color)
        {
            return new PointsVisual3D
            {
                Color = color,
                Size = 6
            };
        }

        // Checks whether the star has valid 3D coordinates.
        private bool HasValidCoordinates(Star star)
        {
            return double.IsFinite(star.X) &&
                   double.IsFinite(star.Y) &&
                   double.IsFinite(star.Z);
        }

        // Identifies genuine proper names and excludes catalogue identifiers.
        private bool HasProperName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            string trimmedName = name.Trim();

            if (trimmedName.Equals(
                "Unknown",
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string[] cataloguePrefixes =
            {
                "HIP-",
                "HD-",
                "HR-",
                "Gl-",
                "Bayer-",
                "Flamsteed-",
                "STAR-"
            };

            foreach (string prefix in cataloguePrefixes)
            {
                if (trimmedName.StartsWith(
                    prefix,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
