using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentLibrary
{
    public class Building : IEnumerable<Apartment>
    {
        private string Address;
        private List<Apartment> Apartments;

        public Building(string address, List<Apartment> apartments)
        {
            Address = address;
            Apartments = apartments;
        }

        public IEnumerator<Apartment> GetEnumerator()
        {
            return Apartments.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
