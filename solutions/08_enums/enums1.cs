#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var colour = TrafficLight.Red;

Check.That(colour == TrafficLight.Red, "red is red");

enum TrafficLight
{
    Red,
    Amber,
    Green,
}
