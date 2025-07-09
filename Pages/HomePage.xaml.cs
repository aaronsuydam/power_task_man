using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using PowerTaskMan.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace PowerTaskMan.Pages;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class HomePage : Page
{
    // Default data for graph
    private IList<ICoordinatePair> _dataPoints;
    public IList<ICoordinatePair> DataPoints
    {
        get => _dataPoints;
        set
        {
            _dataPoints = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DataPoints)));
        }
    }
    public HomePage()
    {
        this.InitializeComponent();
        this.DataContext = this;

        DataPoints = new List<ICoordinatePair>
            {
                new CoordinatePair { X = 0, Y = 0 },
                new CoordinatePair { X = 1, Y = 1 },
                new CoordinatePair { X = 2, Y = 2 },
                new CoordinatePair { X = 3, Y = 3 },
                new CoordinatePair { X = 4, Y = 4 },
                new CoordinatePair { X = 5, Y = 5 },
                new CoordinatePair { X = 6, Y = 6 },
                new CoordinatePair { X = 7, Y = 7 },
                new CoordinatePair { X = 8, Y = 8 },
                new CoordinatePair { X = 9, Y = 9 },
                new CoordinatePair { X = 10, Y = 10 }
            };
    }

    public event PropertyChangedEventHandler PropertyChanged;

    private async void DataChange_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        var newDataPoints = new List<ICoordinatePair>();
        for (int i = 0; i < 1000; i++)
        {
            newDataPoints.Add(new CoordinatePair { X = i, Y = (float)(Math.Sin(i) * 10 + 10) });
            DataPoints = new List<ICoordinatePair>(newDataPoints); // Update DataPoints to trigger property-changed callback
            await Task.Delay(50); // Wait for 1 second before adding the next point
        }
    }
}
