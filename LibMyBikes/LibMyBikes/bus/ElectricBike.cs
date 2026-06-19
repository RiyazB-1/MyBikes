using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibMyBikes.bus
{
    [Serializable]
    public class ElectricBike : Bike
    {
        private EnumTransmission transmission;
        private EnumTheftAlarm theftAlarm;

        public EnumTransmission Transmission
        {
            get { return this.transmission; }
            set { this.transmission = value; }
        }

        public EnumTheftAlarm TheftAlarm
        {
            get { return this.theftAlarm; }
            set { this.theftAlarm = value; }
        }

        public ElectricBike() : base()
        {
            this.transmission = EnumTransmission.Undefined;
            this.theftAlarm = EnumTheftAlarm.Undefined;
        }

        public ElectricBike(long serialNumber, string make, double speed, EnumColor color, EnumBikeType type, EnumTransmission transmission, EnumTheftAlarm theftAlarm) : base(serialNumber, make, speed, color, type)
        {
            this.transmission = transmission;
            this.theftAlarm = theftAlarm;
        }

        public ElectricBike(long serialNumber, string make, double speed, EnumColor color, Date date, EnumBikeType type, EnumTransmission transmission, EnumTheftAlarm theftAlarm) : base(serialNumber, make, speed, color, date, type)
        {
            this.transmission = transmission;
            this.theftAlarm = theftAlarm;
        }

        public override string ToString()
        {
            string state;
            state = base.ToString()
                + " | " + this.transmission + " | " + this.theftAlarm;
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
    }
}
