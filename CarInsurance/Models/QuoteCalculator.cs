using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CarInsurance.Models
{
    public  static class QuoteCalculator
    {
        public static decimal Calculate(Insuree insuree)
        {
            decimal quote = 50m; //Base Quote
            // Calculate age
            int age = DateTime.Now.Year - insuree.DateOfBirth.Year;
            if (insuree.DateOfBirth > DateTime.Now.AddYears(-age)) age--;
            // Age-based adjustments
            if (age < 18)
            {
                quote += 100m;
            }
            else if (age <= 25)
            {
                quote += 50m;
            }
            else
            {
                quote += 25m;
            }
            // Car year adjustments
            if (insuree.CarYear < 2000)
            {
                quote += 25m;
            }
            else if (insuree.CarYear > 2015)
            {
                quote += 25m;
            }
            // Car make and model adjustments
            if (insuree.CarMake.ToLower() == "porsche")
            {
                quote += 25m;
                if (insuree.CarModel.ToLower() == "911 carrera")
                {
                    quote += 25m;
                }
            }
            // Speeding tickets adjustment
            quote += insuree.SpeedingTickets * 10m;

            // DUI adjustment
            if (insuree.DUI)
            {
                quote *= 1.25m; // Increase by 25%
            }
            // Coverage type adjustment
            if (insuree.CoverageType)// Full coverage
            {
                quote *= 1.5m; // Increase by 50%
            }
            return quote;
        }     
    }
}