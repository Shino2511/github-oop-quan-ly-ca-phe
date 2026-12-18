using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1
{
    internal class Program
    {
        public abstract class Person
        {
            protected string _id;
            public string Id { get; private set; }
            public string FullName { get; set; }
            private string _phoneNumber;
            public string PhoneNumber
            {
                get { return this._phoneNumber; }
                set
                {
                //No space, start w '0', 10 digits
                    if (string.IsNullOrWhiteSpace(value) || !System.Text.RegularExpressions.Regex.IsMatch(value, @"^0\d{9}$"))
                        throw new ArgumentOutOfRangeException(
                            $"{nameof(value)} must be a valid phone number.");

                    this._phoneNumber = value;
                }
            }
            public Person()
            {
            }
            public Person(string id, string fullName, string phoneNumber)
            {
                _id = id;
                Id = id;
                FullName = fullName;
                PhoneNumber = phoneNumber;
            }
            ~Person()
            {
            }
            public virtual void Nhap()
            {
                throw new NotImplementedException();
            }
            public abstract string GetRoleDescription();
            public virtual void DisplayInfo()
            {
                throw new NotImplementedException();
            }
        }
        public class Staff : Person
        {
            public string Position { get; set; }
            public double HourlyRate { get; set; }
            public double HoursWorked { get; set; }
            public Staff() : base()
            {
            }
            public Staff(string id, string fullName, string phoneNumber, string position, double hourlyRate, double hoursWorked)
                : base(id, fullName, phoneNumber)
            {
                Position = position;
                HourlyRate = hourlyRate;
                HoursWorked = hoursWorked;
            }
            ~Staff()
            {
            }
            public override void Nhap()
            {
                throw new NotImplementedException();
            }
            public override string GetRoleDescription()
            {
                throw new NotImplementedException();
            }
            public override void DisplayInfo()
            {
                throw new NotImplementedException();
            }
            public void LogShift(double hours)
            {
                throw new NotImplementedException();
            }
            public double CalculateSalary()
            {
                throw new NotImplementedException();
            }
        }
        public class Customer : Person
        {
            private int _loyaltyPoints;
            private string _membershipTier;
            public int LoyaltyPoints
            {
                get { return _loyaltyPoints; }
                private set { _loyaltyPoints = value; }
            }
            public string MembershipTier
            {
                get { return _membershipTier; }
                private set { _membershipTier = value; }
            }
            public Customer() : base()
            {
            }
            public Customer(string id, string fullName, string phoneNumber, int loyaltyPoints, string membershipTier)
                : base(id, fullName, phoneNumber)
            {
                LoyaltyPoints = loyaltyPoints;
                MembershipTier = membershipTier;
            }
            ~Customer()
            {
            }
            public override void Nhap()
            {
                throw new NotImplementedException();
            }
            public override string GetRoleDescription()
            {
                throw new NotImplementedException();
            }
            public override void DisplayInfo()
            {
                throw new NotImplementedException();
            }
            public void AddPoints(double orderTotal)
            {
                throw new NotImplementedException();
            }
            public bool RedeemPoints(int points)
            {
                throw new NotImplementedException();
            }
            public static Customer operator +(Customer customer, int bonusPoints)
            {
                throw new NotImplementedException();
            }
        }

        public class OrderItem
        {
            private MenuItem _item;
            private int _quantity;
            private string _note;
            public MenuItem Item
            {
                get { return this._item; }
                set { this._item = value; }
            }
            public int Quantity
            {
                get { return this._quantity; }
                set
                {
                    if (value <= 0)
                        throw new ArgumentOutOfRangeException(
                            $"{nameof(value)} must be greater than 0.");
                    this._quantity = value;
                }
            }
            public string Note
            {
                get { return this._note; }
                set { this._note = value; }
            }
            public OrderItem()
            {
            }
            public OrderItem(MenuItem item, int quantity, string note)
            {
                Item = item;
                Quantity = quantity;
                Note = note;
            }
            ~OrderItem()
            {
            }
            public void Nhap()
            {
                throw new NotImplementedException();
            }
            public void DisplayInfo()
            {
                throw new NotImplementedException();
            }
            public double GetSubTotal()
            {
                throw new NotImplementedException();
            }
            public string GetSummary()
            {
                throw new NotImplementedException();
            }
            public static OrderItem operator ++(OrderItem orderItem)
            {
                throw new NotImplementedException();
            }
            public static bool operator ==(OrderItem a, OrderItem b)
            {
                throw new NotImplementedException();
            }
            public static bool operator !=(OrderItem a, OrderItem b)
            {
                throw new NotImplementedException();
            }
            public override bool Equals(object obj)
            {
                throw new NotImplementedException();
            }
            public override int GetHashCode()
            {
                throw new NotImplementedException();
            }
        }
        static void Main(string[] args)
        {

        }
    }
}
