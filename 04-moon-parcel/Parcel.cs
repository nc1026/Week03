public class Parcel
{
    public string TrackingCode { get; set; } = "";
    public string Destination { get; set; } = "";
    public int Weight { get; set; }

    public Parcel(string trackingCode, string destination, int weight)
    {
        if (string.IsNullOrEmpty(trackingCode))
        {
            throw new NullReferenceException();
        }
        else
        {
            TrackingCode = trackingCode;
        }

        if (string.IsNullOrEmpty(destination))
        {
            throw new NullReferenceException();
        }
        else
        {
            Destination = destination;
        }

        if (weight <= 0)
        {
            throw new ArgumentException("Weight too low");
        }
        else
        {
            Weight = weight;
        }
    }
}
