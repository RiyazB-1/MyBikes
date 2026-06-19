using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibMyBikes.bus
{
    [Serializable]
    public class MountainBike : Bike
    {
        private double seatHeight;

        public double SeatHeight
        {
            get { return this.seatHeight; }
            set
            {
                if (!Validator.IsNullOrEmpty(Convert.ToString(value)) && Validator.IsDigit(Convert.ToString(value)))
                {
                    this.seatHeight = value;
                }
                else
                {
                    NotNullException nnex = new NotNullException(" Validation and Message From the Setter: \n\t Empty field is not accepted");
                    throw (nnex);
                }
            }
        }

        public MountainBike() : base()
        {
            this.seatHeight = 0.00;
        }

        public MountainBike(long serialNumber, string make, double speed, EnumColor color, EnumBikeType type, double seatHeight) : base(serialNumber, make, speed, color, type)
        {
            this.seatHeight = seatHeight;
        }

        public MountainBike(long serialNumber, string make, double speed, EnumColor color, Date date, EnumBikeType type, double seatHeight) : base(serialNumber, make, speed, color, date, type)
        {
            this.seatHeight = seatHeight;
        }

        public override string ToString()
        {
            string state;
            state = base.ToString()
                + " | " + this.seatHeight;
            return state;
        }

        public override string GetStringFormat()
        {
            string state;
            state = "class type: " + this.GetType() + "\n \t \t" + base.GetStringFormat()
                + " | " + this.seatHeight;
            return state;
        }

        public override double GetMaxSpeed()
        {
            double maxSpeed = 20;
            if ((base.Speed + maxSpeed) <= maxSpeed)
                return base.Speed;
            else
                return maxSpeed;
        }

        public override void SpeedUp(double newSpeed)
        {
            Speed = GetMaxSpeed();
        }

    }
}
