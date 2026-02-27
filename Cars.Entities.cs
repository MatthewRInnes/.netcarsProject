using System;

namespace CarsEntities
{
    // This class describes one car row in the Cars table
    // The properties below must match the columns in your SQL table (CarID, Make, Model, Year)
    public class Car
    {
        public Int32 CarID { get; set; }  // Primary key - matches CarID column in Cars table
        public String Make { get; set; } = string.Empty;  // Matches Make column
        public String Model { get; set; } = string.Empty;  // Matches Model column
        public Int32 Year { get; set; }  // Matches Year column
    }
}
