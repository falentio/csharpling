#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The member has to be qualified.
var colour = TrafficLight.Red;

Check.That(colour == TrafficLight.Red, "red is red");

enum TrafficLight
{
    Red,
    Amber,
    Green,
}
