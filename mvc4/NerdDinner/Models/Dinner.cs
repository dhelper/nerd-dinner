using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NetTopologySuite.Geometries;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.Data.Entity.Spatial;


namespace NerdDinner.Models
{
    public class Dinner
    {
        [HiddenInput(DisplayValue = false)]
        public int DinnerID { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(50, ErrorMessage = "Title may not be longer than 50 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Event Date is required")]
        [Display(Name = "Event Date")]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(256, ErrorMessage = "Description may not be longer than 256 characters")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [StringLength(20, ErrorMessage = "Hosted By name may not be longer than 20 characters")]
        [Display(Name = "Host's Name")]
        public string HostedBy { get; set; }

        [Required(ErrorMessage = "Contact info is required")]
        [StringLength(20, ErrorMessage = "Contact info may not be longer than 20 characters")]
        [Display(Name = "Contact Info")]
        public string ContactPhone { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(50, ErrorMessage = "Address may not be longer than 50 characters")]
        [Display(Name = "Address, City, State, ZIP")]
        public string Address { get; set; }

        [UIHint("CountryDropDown")]
        public string Country { get; set; }

        [Display(Name = "Location")]
        public Point Location { get; set; }

        public virtual ICollection<RSVP> RSVPs { get; set; }

        public bool IsHostedBy(string userName)
        {
            return String.Equals(HostedBy, userName, StringComparison.Ordinal);
        }

        public bool IsUserRegistered(string userName)
        {
            return RSVPs.Any(r => r.AttendeeName == userName);
        }

        [UIHint("LocationDetail")]
        [NotMapped]
        public LocationDetail LocationDetail
        {
            get
            {
                return new LocationDetail() { Location = this.Location, Id = this.DinnerID, Title = this.Title, Address = this.Address };
            }
            set
            {
                this.Location = value.Location;
                this.DinnerID = value.Id;
                this.Title = value.Title;
                this.Address = value.Address;
            }
        }
    }
    public class LocationDetail
    {
        public Point Location;
        public int Id;
        public string Title;
        public string Address;
    }

    // Extension methods to provide compatibility with DbGeography properties
    public static class GeometryExtensions
    {
        public static double Latitude(this Point point)
        {
            return point?.Y ?? 0;
        }

        public static double Longitude(this Point point)
        {
            return point?.X ?? 0;
        }

        // Helper method for converting from DbGeography to Point
        public static Point ToPoint(double latitude, double longitude)
        {
            return new Point(longitude, latitude) { SRID = 4326 };
        }

        // Helper method for converting from DbGeography to Point
        public static Point ToPoint(DbGeography dbGeography)
        {
            if (dbGeography == null)
                return null;
            return new Point(dbGeography.Longitude.Value, dbGeography.Latitude.Value) { SRID = 4326 };
        }
    }
}
