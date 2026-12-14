

namespace AssimentOOP2
{
    internal class Driver
    {
        public int DriverdId{  get; set; }
        public string FullName { get; set; } = default!;
        public int PhoneNumber { get; set; }

        public Driver(int drriverId,string fullName,int phoneNumber)
        {
            DriverdId = drriverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

    }
}
