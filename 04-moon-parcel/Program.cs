Parcel first = new Parcel("MX-101", "Luna Station", 12);
Parcel second = new Parcel("MX-102", "Crater Lab", 7);
Parcel third = new Parcel("MX-103", "Lunar Surface", 125);

PrintValues(first);
PrintValues(second);
PrintValues(third);

void PrintValues(Parcel parcel)
{
    Console.WriteLine($"{parcel.TrackingCode} -> {parcel.Destination} ({parcel.Weight} kg)");
}

//Console.WriteLine($"{first.TrackingCode} -> {first.Destination} ({first.Weight} kg)");
//Console.WriteLine($"{second.TrackingCode} -> {second.Destination} ({second.Weight} kg)");
