using ScottPlot;

namespace BlazorApp2.Pages
{
    public partial class Counter
    {
        protected override void OnAfterRender(bool firstRender)
        {
            double[] a = Generate. Sin();
            //currentCount++;
            a = Generate.AddNoise(a, 0.15);
            BlazorPlot.Plot.Add.Signal(a);
            BlazorPlot.Plot.Add.Signal(Generate.Cos());
            BlazorPlot.Refresh();
        }

    }
}
