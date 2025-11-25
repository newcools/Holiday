using System;
using System.Collections.Generic;
using System.Linq;

namespace PublicHoliday
{
    /// <summary>
    /// Holidays in Chile
    /// </summary>
    /// <remarks>
    /// Based on Chilean public holiday laws, including:
    /// - Law 19.668: Moving holidays to Monday when falling on Tue-Fri
    /// - Law 20.299: Evangelical Churches Day special rules
    /// - Law 20.215: Fiestas Patrias "sandwich" rules
    /// </remarks>
    public class ChilePublicHoliday : PublicHolidayBase
    {
        #region Individual Holidays

        /// <summary>
        /// New Year's Day (Año Nuevo)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime NewYear(int year)
        {
            return new DateTime(year, 1, 1);
        }

        /// <summary>
        /// Good Friday (Viernes Santo)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime GoodFriday(int year)
        {
            var easter = HolidayCalculator.GetEaster(year);
            return easter.AddDays(-2);
        }

        private static DateTime GoodFriday(DateTime easter)
        {
            return easter.AddDays(-2);
        }

        /// <summary>
        /// Holy Saturday (Sábado Santo)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime HolySaturday(int year)
        {
            var easter = HolidayCalculator.GetEaster(year);
            return easter.AddDays(-1);
        }

        private static DateTime HolySaturday(DateTime easter)
        {
            return easter.AddDays(-1);
        }

        /// <summary>
        /// Labor Day (Día del Trabajo)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime LabourDay(int year)
        {
            return new DateTime(year, 5, 1);
        }

        /// <summary>
        /// Navy Day (Día de las Glorias Navales)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime NavyDay(int year)
        {
            return new DateTime(year, 5, 21);
        }

        /// <summary>
        /// Indigenous Peoples Day (Día Nacional de los Pueblos Indígenas)
        /// Approximate - theoretically varies with Solstice, but typically June 21
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime IndigenousPeoplesDay(int year)
        {
            return new DateTime(year, 6, 21);
        }

        /// <summary>
        /// St. Peter & St. Paul (San Pedro y San Pablo)
        /// Moves to nearest Monday if it falls on Tue-Fri (Law 19.668)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime StPeterAndStPaul(int year)
        {
            return GetMovingHoliday(year, 6, 29);
        }

        /// <summary>
        /// Virgin of Carmen (Virgen del Carmen)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime VirginOfCarmen(int year)
        {
            return new DateTime(year, 7, 16);
        }

        /// <summary>
        /// Assumption of Mary (Asunción de la Virgen)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime Assumption(int year)
        {
            return new DateTime(year, 8, 15);
        }

        /// <summary>
        /// Independence Day (Día de la Independencia) - September 18
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime IndependenceDay(int year)
        {
            return new DateTime(year, 9, 18);
        }

        /// <summary>
        /// Army Day (Día del Ejército) - September 19
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime ArmyDay(int year)
        {
            return new DateTime(year, 9, 19);
        }

        /// <summary>
        /// Fiestas Patrias Bridge Day - September 17 (if Sept 18 is Tuesday)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year, or null if not applicable.</returns>
        public static DateTime? FiestasPatriasBridgeDay17(int year)
        {
            var independenceDay = IndependenceDay(year);
            if (independenceDay.DayOfWeek == DayOfWeek.Tuesday)
            {
                return new DateTime(year, 9, 17);
            }
            return null;
        }

        /// <summary>
        /// Fiestas Patrias Bridge Day - September 20 (if Sept 18 is Wednesday, per Law 20.215)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year, or null if not applicable.</returns>
        public static DateTime? FiestasPatriasBridgeDay20(int year)
        {
            var independenceDay = IndependenceDay(year);
            if (independenceDay.DayOfWeek == DayOfWeek.Wednesday)
            {
                return new DateTime(year, 9, 20);
            }
            return null;
        }

        /// <summary>
        /// Columbus Day / Encounter of Two Worlds (Día del Encuentro de Dos Mundos)
        /// Moves to nearest Monday if it falls on Tue-Fri (Law 19.668)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime ColumbusDay(int year)
        {
            return GetMovingHoliday(year, 10, 12);
        }

        /// <summary>
        /// Evangelical Churches Day (Día Nacional de las Iglesias Evangélicas y Protestantes)
        /// Special moving rule: If Tuesday -> Friday 27th, If Wednesday -> Friday 2nd (Law 20.299)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime EvangelicalChurchesDay(int year)
        {
            return GetEvangelicalHoliday(year);
        }

        /// <summary>
        /// All Saints (Día de Todos los Santos)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime AllSaints(int year)
        {
            return new DateTime(year, 11, 1);
        }

        /// <summary>
        /// Immaculate Conception (Inmaculada Concepción)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime ImmaculateConception(int year)
        {
            return new DateTime(year, 12, 8);
        }

        /// <summary>
        /// Christmas (Navidad)
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Date of in the given year.</returns>
        public static DateTime Christmas(int year)
        {
            return new DateTime(year, 12, 25);
        }

        #endregion Individual Holidays

        #region Helper Methods

        /// <summary>
        /// Handles the "Move to Monday" rule (Law 19.668)
        /// If Tue, Wed, Thu -> Move to Monday of that week
        /// If Friday -> Move to following Monday
        /// </summary>
        /// <param name="year">The year.</param>
        /// <param name="month">The month.</param>
        /// <param name="day">The day.</param>
        /// <returns>Adjusted date.</returns>
        private static DateTime GetMovingHoliday(int year, int month, int day)
        {
            DateTime date = new DateTime(year, month, day);
            DayOfWeek dow = date.DayOfWeek;

            if (dow == DayOfWeek.Friday)
            {
                return date.AddDays(3); // Move to following Monday
            }
            if (dow >= DayOfWeek.Tuesday && dow <= DayOfWeek.Thursday)
            {
                // Move to Monday of the current week
                return date.AddDays(-((int)dow - (int)DayOfWeek.Monday));
            }
            return date; // Saturday, Sunday, or Monday - no change
        }

        /// <summary>
        /// Evangelical Holiday Rule (Law 20.299)
        /// If Tuesday -> Move to Friday 27th
        /// If Wednesday -> Move to Friday 2nd
        /// Otherwise -> No change
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Adjusted date.</returns>
        private static DateTime GetEvangelicalHoliday(int year)
        {
            DateTime date = new DateTime(year, 10, 31);
            if (date.DayOfWeek == DayOfWeek.Tuesday)
            {
                return date.AddDays(-4); // Move to Friday 27th
            }
            if (date.DayOfWeek == DayOfWeek.Wednesday)
            {
                return date.AddDays(2); // Move to Friday 2nd
            }
            return date;
        }

        #endregion Helper Methods

        /// <summary>
        /// Get a list of dates for all holidays in a year.
        /// </summary>
        /// <param name="year">The year</param>
        /// <returns>List of public holidays</returns>
        public override IList<DateTime> PublicHolidays(int year)
        {
            return PublicHolidayNames(year).Select(x => x.Key).OrderBy(x => x).ToList();
        }

        /// <summary>
        /// Public holiday names in English.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>Dictionary of public holidays</returns>
        public override IDictionary<DateTime, string> PublicHolidayNames(int year)
        {
            //sorted dictionary as these may not be in order...
            var bHols = new SortedDictionary<DateTime, string>
            {
                { NewYear(year), "New Year" },
                { LabourDay(year), "Labour Day" },
                { NavyDay(year), "Navy Day" },
                { IndigenousPeoplesDay(year), "Indigenous Peoples Day" },
                { VirginOfCarmen(year), "Virgin of Carmen" },
                { Assumption(year), "Assumption of Mary" },
                { IndependenceDay(year), "Independence Day" },
                { ArmyDay(year), "Army Day" },
                { AllSaints(year), "All Saints" },
                { ImmaculateConception(year), "Immaculate Conception" },
                { Christmas(year), "Christmas" }
            };

            var easter = HolidayCalculator.GetEaster(year);
            bHols.Add(GoodFriday(easter), "Good Friday");
            bHols.Add(HolySaturday(easter), "Holy Saturday");

            var stPeterPaul = StPeterAndStPaul(year);
            if (bHols.ContainsKey(stPeterPaul)) stPeterPaul = stPeterPaul.AddSeconds(1);
            bHols.Add(stPeterPaul, "St. Peter & St. Paul");

            var columbusDay = ColumbusDay(year);
            if (bHols.ContainsKey(columbusDay)) columbusDay = columbusDay.AddSeconds(1);
            bHols.Add(columbusDay, "Columbus Day");

            var evangelicalDay = EvangelicalChurchesDay(year);
            if (bHols.ContainsKey(evangelicalDay)) evangelicalDay = evangelicalDay.AddSeconds(1);
            bHols.Add(evangelicalDay, "Evangelical Churches Day");

            // Fiestas Patrias bridge days
            var bridge17 = FiestasPatriasBridgeDay17(year);
            if (bridge17.HasValue)
            {
                if (bHols.ContainsKey(bridge17.Value)) bridge17 = bridge17.Value.AddSeconds(1);
                bHols.Add(bridge17.Value, "Fiestas Patrias Bridge Day");
            }

            var bridge20 = FiestasPatriasBridgeDay20(year);
            if (bridge20.HasValue)
            {
                if (bHols.ContainsKey(bridge20.Value)) bridge20 = bridge20.Value.AddSeconds(1);
                bHols.Add(bridge20.Value, "Fiestas Patrias Bridge Day");
            }

            return bHols;
        }

        /// <summary>
        /// Check if a specific date is a public holiday.
        /// Obviously the PublicHoliday list is more efficient for repeated checks
        /// Note holidays can fall on weekends and there is no fixed moving of such dates.
        /// </summary>
        /// <param name="dt">The date you wish to check</param>
        /// <returns>True if date is a public holiday</returns>
        public override bool IsPublicHoliday(DateTime dt)
        {
            var year = dt.Year;
            var date = dt.Date;

            switch (dt.Month)
            {
                case 1:
                    if (NewYear(year) == date)
                        return true;
                    break;

                case 3:
                case 4:
                    if (GoodFriday(year) == date)
                        return true;
                    if (HolySaturday(year) == date)
                        return true;
                    break;

                case 5:
                    if (LabourDay(year) == date)
                        return true;
                    if (NavyDay(year) == date)
                        return true;
                    break;

                case 6:
                    if (IndigenousPeoplesDay(year) == date)
                        return true;
                    if (StPeterAndStPaul(year) == date)
                        return true;
                    break;

                case 7:
                    if (VirginOfCarmen(year) == date)
                        return true;
                    break;

                case 8:
                    if (Assumption(year) == date)
                        return true;
                    break;

                case 9:
                    if (IndependenceDay(year) == date)
                        return true;
                    if (ArmyDay(year) == date)
                        return true;
                    var bridge17 = FiestasPatriasBridgeDay17(year);
                    if (bridge17.HasValue && bridge17.Value == date)
                        return true;
                    var bridge20 = FiestasPatriasBridgeDay20(year);
                    if (bridge20.HasValue && bridge20.Value == date)
                        return true;
                    break;

                case 10:
                    if (ColumbusDay(year) == date)
                        return true;
                    if (EvangelicalChurchesDay(year) == date)
                        return true;
                    break;

                case 11:
                    if (AllSaints(year) == date)
                        return true;
                    break;

                case 12:
                    if (ImmaculateConception(year) == date)
                        return true;
                    if (Christmas(year) == date)
                        return true;
                    break;
            }

            return false;
        }
    }
}

