using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibMyBikes.bus
{
    [Serializable]
    public class RoadBike : Bike
    {
        private EnumSuspension suspension;
        private double heightFromGround;

        public EnumSuspension Suspension
        {
            get { return this.suspension; }
            set { this.suspension = value; }
        }

        public double HeightFromGround
        {
            get { return this.heightFromGround; }
            set
            {
                if (!Validator.IsNullOrEmpty(Convert.ToString(value)) && Validator.IsDigit(Convert.ToString(value)))
                {
                    this.heightFromGround = value;
                }
                else
                {
                    NotNullException nnex = new NotNullException(" Validation and Message From the Setter: \n\t Empty field is not accepted");
                    throw (nnex);
                }
            }
        }

        public RoadBike() : base()
        {
            this.suspension = EnumSuspension.Undefined;
            this.heightFromGround = 0.00;
        }

        public RoadBike(long serialNumber, string make, double speed, EnumColor color, EnumBikeType type, EnumSuspension suspension, double heightFromGround) : base(serialNumber, make, speed, color, type)
        {
            this.suspension = suspension;
            this.heightFromGround = heightFromGround;
        }

        public RoadBike(long serialNumber, string make, double speed, EnumColor color, Date date, EnumBikeType type, EnumSuspension suspension, double heightFromGround) : base(serialNumber, make, speed, color, date, type)
        {
            this.suspension = suspension;
            this.heightFromGround = heightFromGround;
        }

        public override string ToString()
        {
            string state;
            state = base.ToString()
                + " | " + this.suspension + " | " + this.heightFromGround;
            return state;
        }

        public override double GetMaxSpeed()
        {
            double maxSpeed = 40;
            if ((base.Speed + maxSpeed) <= maxSpeed)
                return base.Speed;
            else
                return maxSpeed;
        }

        public override void SpeedUp(double newSpeed)
        {
            Speed = GetMaxSpeed();
        }
        //{
        //    if (newSpeed < 20.00)
        //    {
        //        base.GetMaxSpeed() += newSpeed;

        //    }
        //}

        //public override string GetStringFormat()
        //{
        //    string state;
        //    state = "class type: " + this.GetType() + "\n \t \t" + base.GetStringFormat()
        //        + " | " + this.suspension;
        //    return state;
        //}

    }
}
