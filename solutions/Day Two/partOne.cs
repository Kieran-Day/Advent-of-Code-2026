namespace AdventOfCode
{
    class DayTwo
    {
        static void Main(String[] args)
        {
            // Values for positional subtraction
            Dictionary<char, int> wpValues = [];
            wpValues.Add('r', 0);
            wpValues.Add('o', 1);
            wpValues.Add('y', 2);
            wpValues.Add('g', 3);
            wpValues.Add('b', 4);
            wpValues.Add('v', 5);

            string input = "vvbbyobvroovbrvbyvrbbovobrybvbrvoyorrvbrvroybyoyyvyvrooyoyrobrrrboyvorybybyvbobyoyyvboybbrrobvboyorrovyyobrybovbovrvbvbvvbboyrbvyrbvvoybybvbrobyvvrvovooyyboovybbvyrbovrvyvvbvvvvbrboborvrbbvvbybovoryoboobyvvyvbvryyoooorbovbovorbrbrybrovbrbbyvrbbvbbyvboororrbobbyororryrovbobbovobyroybryvvybbbrybvobyvoyyrrbrvbroovryoybroybvybbbbryvoborbvbboovboovrrvvbbyorbboyvroorobyobyovyrboboyvbvyrvroyyvyvvovrvvvbbvbbbbvbobvvrbroyooryobvoyvyovroyybvyyyoovvborbobyrorrbrryvyyyvovvvyvbbyrrvoybobyrobobbobvyovvryvvbbobrrbrbyybooorbboybbrryvvrbbbovyyvvbboobbrvrvobvyvvvrvbrrvvyobyvvrbboyoobobyvyybvoyoobrbvbrrvrbrvbyyyyvrrbyovovvbobyoobvoyrryrryorvrvvbboboyyvobrvybvovovbryyyoobrvrybbryrrbrorvvrvoorbboyooyrvboyooooyoyrorboybbbbbbyvvrrrovbyybvryoryovvvrbbbbrbrryooryryobvbvvvybbbbrrrrbbooobrbyobybbboyoryrvobryboyvbryorrbryoyrrvoyyvbvoyvbvyoyvrbooorvbryoooorvrobobbbrybyvyovvoyyyvoboybyorrooyyvvvobyoybovvborrvyvvbbyvybryooobyvyobbyrbv";
            // Previous Waypoint (problem starts at a 'Red' waypoint)
            char prevWp = 'r';
            int totalDistance = 0;

            foreach (char currentWp in input)
            {
                // The current waypoint is the same colour as the previous waypoint
                if (prevWp.CompareTo(currentWp) == 0)
                {
                    totalDistance += 6;
                    continue;
                }

                // The distance between two waypoints
                int currentDistance = wpValues.GetValueOrDefault(currentWp) - wpValues.GetValueOrDefault(prevWp);
                if (currentDistance < 0)
                    currentDistance += 6;

                totalDistance += currentDistance;

                // Setup the previous recorded waypoint for the next loop iteration
                prevWp = currentWp;
            }

            Console.WriteLine($"Answer: {totalDistance}");
        }
    }
}